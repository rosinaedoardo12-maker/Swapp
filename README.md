**English** · [Italiano](README.it.md)

# Swapp

![Platform](https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-1B5583?style=flat-square)
[![License](https://img.shields.io/badge/license-GPL--3.0--only-3F8CCB?style=flat-square)](LICENSE)

**Drag, press a key, pick a format.** Swapp converts files on your Windows PC. Drag one or more files from File Explorer or the desktop, press **Down Arrow** (or your configured key), and drop them on a format in the wheel. The converted copy appears beside the original.

![Swapp conversion wheel](docs/assets/wheel.png)

[Changelog](CHANGELOG.md) · [Windows guide](docs/WINDOWS-INSTALL.md) · [Privacy](PRIVACY.md) · [Architecture](ARCHITECTURE.md)

> Swapp is a modified version of [FLIP](https://github.com/thetinyfoundry/FLIP) 1.0.3 by The Tiny Foundry / Raffaele Acanfora, released under the same GPL-3.0 license. See [License](#license).

## Install

1. On GitHub press **Code → Download ZIP** and extract the whole archive.
2. Double-click **`Installa-Swapp.cmd`** in the extracted folder.

The installer builds Swapp and installs it for your user, with Desktop and Start Menu shortcuts and startup with Windows. It needs the free [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and offers to install it for you with `winget` if it is missing. No administrator rights are needed. Requires Windows 10 or 11 x64.

## What you can do

- **Wheel and aura.** The wheel follows the cursor across displays, and a blue aura lights the screen edges while it is active. Press **Tab** or scroll to switch between formats and tools; when the wheel was opened by holding the mouse button, scroll or click the pill in the center. Mixed selections can be grouped by file type.
- **QuickLook.** Press **Space** while dragging to preview a file. Explore 3D models with Orbit and a four-view blueprint, inspect images and their color palettes, or preview text and audio waveforms.
- **Hold-to-open.** Enable it under *Activation & Input* and hold the mouse button on a selected file in File Explorer or on the Desktop (3 seconds by default, adjustable) to open the wheel without pressing any key. Press the right mouse button or Esc to close the wheel.
- **Quick tools.** Crop, rotate, resize, blur sensitive regions, merge PDFs, remove image backgrounds, extract text with OCR, and bundle outputs in ZIP or, when WinRAR is installed, RAR. Folders are archived next to the original folder.
- **Archival PDF and offline transcription.** Convert supported files to PDF/A-2b. **Merge PDF** preserves each source page's size and orientation; press **A** to choose Original, A4 or A3. With the optional Whisper engine, transcribe audio or video to TXT or SRT locally.
- **Watch folders, presets and accessibility.** Automatic conversions with a preset, a name template (for example `{nome}_{data}`), a results folder and a choice for the original (keep it, move it to `Originali` or send it to the Recycle Bin), plus recipes, the Settings Hub and Tobii gaze selection.

## Formats and engines

| Category | Examples | Engine |
| --- | --- | --- |
| Images | PNG, JPEG, WebP, BMP, TIFF, GIF, ICO | Built in |
| PDF and documents | PDF/A-2b, PDF page images, text extraction, DOCX, ODT, Markdown | Built in, Pandoc or LibreOffice depending on the route |
| Structured data | JSON, JSONL, YAML, TOML, XML, CSV, TSV, INI | Built in |
| Spreadsheets | XLSX, XLSM, XLTX, XLS, ODS to PDF, CSV, JSON and more | Built in (LibreOffice preferred for PDF when installed) |
| 3D and vector | OBJ, FBX, STL, PLY, GLB, GLTF, 3MF, DAE, SVG, DXF | Built in |
| Archives | ZIP, TAR, GZ, TGZ, CBZ, 7Z | Built in |
| Audio and video | MP3, WAV, FLAC, MP4, MKV, WebM, offline TXT and SRT | FFmpeg or Whisper (optional engines) |

Available outputs depend on the selected files and installed engines. Conversion runs on your PC. Swapp uses temporary workspace files for processing and saves completed outputs to the configured destination.

## Build from source

Install the [.NET 10 SDK x64](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
dotnet build src/Swapp/Swapp.csproj -c Release -warnaserror
dotnet run --project src/Swapp/Swapp.csproj -c Release --no-build -- --test-input
dotnet run --project src/Swapp/Swapp.csproj -c Release --no-build -- --test-conversions
```

[Architecture](ARCHITECTURE.md) · [Contributing](CONTRIBUTING.md)

## License

Swapp is licensed under [GNU GPLv3](LICENSE) (`GPL-3.0-only`).

- Original FLIP code and assets: Copyright © 2026 The Tiny Foundry / Raffaele Acanfora.
- Swapp modifications (rebrand, new interface and automations): Copyright © 2026 the Swapp authors.

[Third-party components](THIRD_PARTY_NOTICES.md) retain their respective licenses.
