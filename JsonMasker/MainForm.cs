using Newtonsoft.Json.Linq;

namespace JsonMasker;

public partial class MainForm : Form
{
    private JToken? _parsedJson;
    private JToken? _maskedJson;

    public MainForm()
    {
        InitializeComponent();
        _inputBox.TextChanged += OnInputTextChanged;
        _loadFileBtn.Click    += LoadFile_Click;
        _pasteBtn.Click       += Paste_Click;
        _clearBtn.Click       += Clear_Click;
        _maskBtn.Click        += MaskBtn_Click;
        _selectAllBtn.Click   += (_, _) => SetAllChecked(true);
        _deselectAllBtn.Click += (_, _) => SetAllChecked(false);
        _copyBtn.Click        += Copy_Click;
        _saveBtn.Click        += Save_Click;
        SetButtonStates(false);
    }

    // ── Event handlers ────────────────────────────────────────────────────────

    private void OnInputTextChanged(object? sender, EventArgs e)
    {
        var text = _inputBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(text))
        {
            _parsedJson = null;
            _fieldList.Items.Clear();
            _outputBox.Clear();
            SetStatus("Ready  —  load or paste JSON to begin");
            SetButtonStates(false);
            return;
        }

        if (JsonMaskingService.TryParseJson(text, out _parsedJson, out var error))
        {
            PopulateFieldList();
            SetStatus($"✔  JSON parsed  —  {_fieldList.Items.Count} fields found");
            SetButtonStates(true);
        }
        else
        {
            _fieldList.Items.Clear();
            SetStatus($"✖  Invalid JSON: {error}", isError: true);
            SetButtonStates(false);
        }
    }

    private void LoadFile_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title  = "Open JSON File",
            Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*"
        };
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            try
            {
                _inputBox.Text = File.ReadAllText(dlg.FileName);
                SetStatus($"Loaded: {dlg.FileName}");
            }
            catch (Exception ex)
            {
                SetStatus($"✖  Could not read file: {ex.Message}", isError: true);
            }
        }
    }

    private void Paste_Click(object? sender, EventArgs e)
    {
        var text = Clipboard.GetText();
        if (!string.IsNullOrWhiteSpace(text))
            _inputBox.Text = text;
    }

    private void Clear_Click(object? sender, EventArgs e)
    {
        _inputBox.Clear();
        _outputBox.Clear();
        _fieldList.Items.Clear();
        _parsedJson = null;
        _maskedJson = null;
        SetStatus("Cleared");
        SetButtonStates(false);
    }

    private void MaskBtn_Click(object? sender, EventArgs e)
    {
        if (_parsedJson == null) return;

        var selected = _fieldList.CheckedItems.Cast<string>().ToList();
        if (selected.Count == 0)
        {
            SetStatus("⚠  Select at least one field to mask", isError: true);
            return;
        }

        var maskWith = string.IsNullOrWhiteSpace(_maskValueBox.Text)
            ? "***MASKED***"
            : _maskValueBox.Text.Trim();
        _maskedJson = JsonMaskingService.MaskFields(_parsedJson, selected, maskWith);
        
        _outputBox.Text = JsonMaskingService.FormatJson(_maskedJson);
        SetStatus($"✔  Masked {selected.Count} field(s)  —  output ready");
        _outputLabel.Text      = $"MASKED OUTPUT  ({selected.Count} fields masked)";
        _outputLabel.ForeColor = ColorOrange;
        _copyBtn.Enabled       = true;
        _saveBtn.Enabled       = true;
    }

    private void Copy_Click(object? sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(_outputBox.Text))
        {
            Clipboard.SetText(_outputBox.Text);
            SetStatus("✔  Output copied to clipboard");
        }
    }

    private void Save_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_outputBox.Text)) return;

        using var dlg = new SaveFileDialog
        {
            Title      = "Save Masked JSON",
            Filter     = "JSON files (*.json)|*.json|All files (*.*)|*.*",
            FileName   = "masked_output.json",
            DefaultExt = "json"
        };
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            try
            {
                File.WriteAllText(dlg.FileName, _outputBox.Text);
                SetStatus($"✔  Saved: {dlg.FileName}");
            }
            catch (Exception ex)
            {
                SetStatus($"✖  Save failed: {ex.Message}", isError: true);
            }
        }
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private void SetAllChecked(bool check)
    {
        for (int i = 0; i < _fieldList.Items.Count; i++)
            _fieldList.SetItemChecked(i, check);
    }

    private void PopulateFieldList()
    {
        _fieldList.Items.Clear();
        if (_parsedJson == null) return;

        var paths = JsonMaskingService.ExtractFieldPaths(_parsedJson);
        foreach (var p in paths.Distinct().OrderBy(x => x))
            _fieldList.Items.Add(p);
        
        UpdateFieldListScrollWidth();
    }
    
    private void UpdateFieldListScrollWidth()
    {
        using var g = _fieldList.CreateGraphics();
        int maxWidth = _fieldList.Items
            .Cast<string>()
            .Select(item => (int)g.MeasureString(item, _fieldList.Font).Width + 10)
            .DefaultIfEmpty(0)
            .Max();
        _fieldList.HorizontalExtent = maxWidth;
    }

    private void SetStatus(string msg, bool isError = false)
    {
        _statusLabel.Text      = "  " + msg;
        _statusLabel.ForeColor = isError ? ColorRed : ColorSubText;
    }

    private void SetButtonStates(bool hasJson)
    {
        _maskBtn.Enabled      = hasJson;
        _selectAllBtn.Enabled = hasJson;
        _deselectAllBtn.Enabled = hasJson;
        _copyBtn.Enabled      = false;
        _saveBtn.Enabled      = false;
    }
}
