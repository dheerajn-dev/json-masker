# 🔒 JSON Masker

> Upload or paste a JSON file. Pick which fields to mask. Download the sanitised result. No installs, no cloud, no nonsense.

Every developer has had to share a JSON payload for debugging but couldn't because it contained emails, tokens, or PII. **JSON Masker** skips the manual find-and-replace — one window, select fields, one click.

---

### 🔒 100% Local. Always.

JSON Masker runs entirely on your machine — no network requests, no telemetry, no data stored anywhere. No account, no installer, no background service. Everything stays in memory and is gone the moment you close the app.

**What's on your machine stays on your machine.**

---

## Features (v1.0)

- Load JSON from **file** or **paste from clipboard**
- Automatically extracts **all field paths** including nested objects and arrays
- **Multi-select** fields to mask from the list
- **One-click masking** — replaces values with `***MASKED***`
- **Copy** result to clipboard or **Save As** a new `.json` file
- Dark theme, keyboard-friendly

## Requirements

**Running a release binary** — nothing. Just Windows 10/11. The `.exe` is self-contained.

**Building from source** — Windows 10/11 + [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

## Running from Source

```bash
git clone https://github.com/YOUR_USERNAME/JsonMasker.git
cd JsonMasker
dotnet run --project JsonMasker/JsonMasker.csproj
```

## Building a Release Binary

```bash
dotnet publish JsonMasker/JsonMasker.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ./publish
```

This produces a single `JsonMasker.exe` that runs on any Windows 10/11 machine with no dependencies.

## Roadmap

PRs and issues welcome!

## License

MIT
