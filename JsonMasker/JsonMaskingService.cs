using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace JsonMasker;

public static class JsonMaskingService
{
    private const string MaskValue = "***MASKED***";

    /// <summary>
    /// Extracts all leaf field paths from a JSON token (e.g. "user.email", "items[0].name")
    /// </summary>
    public static List<string> ExtractFieldPaths(JToken token, string prefix = "")
    {
        var paths = new List<string>();

        switch (token.Type)
        {
            case JTokenType.Object:
                foreach (var prop in ((JObject)token).Properties())
                {
                    var childPath = string.IsNullOrEmpty(prefix) ? prop.Name : $"{prefix}.{prop.Name}";
                    var childPaths = ExtractFieldPaths(prop.Value, childPath);
                    if (childPaths.Count == 0)
                        paths.Add(childPath);
                    else
                        paths.AddRange(childPaths);
                }
                break;

            case JTokenType.Array:
                var arr = (JArray)token;
                if (arr.Count == 0)
                {
                    paths.Add(prefix);
                }
                else
                {
                    // Use first element as representative for arrays
                    var childPaths = ExtractFieldPaths(arr[0], $"{prefix}[]");
                    if (childPaths.Count == 0)
                        paths.Add($"{prefix}[]");
                    else
                        paths.AddRange(childPaths);
                }
                break;

            default:
                // Leaf node — caller adds the path
                break;
        }

        return paths;
    }

    /// <summary>
    /// Masks the specified field paths in the JSON, applying to all array elements
    /// </summary>
    public static JToken MaskFields(JToken token, IEnumerable<string> fieldPaths)
    {
        var clone = token.DeepClone();
        foreach (var path in fieldPaths)
            ApplyMask(clone, path);
        return clone;
    }

    private static void ApplyMask(JToken token, string fieldPath)
    {
        // Normalize: replace [] with [*] for easier processing
        var parts = ParsePath(fieldPath);
        MaskRecursive(token, parts, 0);
    }

    private static void MaskRecursive(JToken token, List<string> parts, int index)
    {
        if (index >= parts.Count) return;

        var part = parts[index];
        bool isLast = index == parts.Count - 1;
        bool isArrayWildcard = part == "[]";

        if (isArrayWildcard)
        {
            if (token is JArray arr)
            {
                foreach (var item in arr)
                    MaskRecursive(item, parts, index + 1);
            }
            return;
        }

        if (token is JObject obj && obj.ContainsKey(part))
        {
            if (isLast)
            {
                var val = obj[part];
                if (val != null && val.Type != JTokenType.Object && val.Type != JTokenType.Array)
                    obj[part] = MaskValue;
                else if (val is JArray leafArr)
                    MaskArrayValues(leafArr);
            }
            else
            {
                MaskRecursive(obj[part]!, parts, index + 1);
            }
        }
        else if (token is JArray arrayToken)
        {
            // Apply to each element of the array
            foreach (var item in arrayToken)
                MaskRecursive(item, parts, index);
        }
    }

    private static void MaskArrayValues(JArray arr)
    {
        for (int i = 0; i < arr.Count; i++)
        {
            if (arr[i].Type != JTokenType.Object && arr[i].Type != JTokenType.Array)
                arr[i] = MaskValue;
        }
    }

    private static List<string> ParsePath(string path)
    {
        // Split "user.address.street" → ["user","address","street"]
        // Split "items[].name" → ["items","[]","name"]
        var result = new List<string>();
        var current = path.Replace("[]", ".[].").Split('.', StringSplitOptions.RemoveEmptyEntries);
        foreach (var part in current)
            result.Add(part.Trim());
        return result;
    }

    public static bool TryParseJson(string text, out JToken? token, out string error)
    {
        try
        {
            token = JToken.Parse(text);
            error = string.Empty;
            return true;
        }
        catch (JsonException ex)
        {
            token = null;
            error = ex.Message;
            return false;
        }
    }

    public static string FormatJson(JToken token)
    {
        return token.ToString(Formatting.Indented);
    }
}
