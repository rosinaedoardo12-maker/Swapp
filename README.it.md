[English](README.md) · **Italiano**

# Swapp

![Piattaforma](https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-1B5583?style=flat-square)
[![Licenza](https://img.shields.io/badge/licenza-GPL--3.0--only-3F8CCB?style=flat-square)](LICENSE)

**Trascina, premi un tasto, scegli il formato.** Swapp converte i file sul tuo PC Windows. Trascina uno o più file da Esplora file o dal Desktop, premi **Freccia giù** (o il tasto che hai configurato) e rilasciali su un formato nella ruota. La copia convertita compare accanto all'originale.

![Ruota di conversione di Swapp](docs/assets/wheel.png)

[Registro delle modifiche](CHANGELOG.md) · [Guida Windows](docs/WINDOWS-INSTALL.md) · [Privacy](PRIVACY.md) · [Architettura](ARCHITECTURE.md)

> Swapp è una versione modificata di [FLIP](https://github.com/thetinyfoundry/FLIP) 1.0.3 di The Tiny Foundry / Raffaele Acanfora, distribuita con la stessa licenza GPL-3.0. Vedi [Licenza](#licenza).

## Installa

1. Su GitHub premi **Code → Download ZIP** ed estrai tutto l'archivio.
2. Fai doppio clic su **`Installa-Swapp.cmd`** nella cartella estratta.

L'installer compila Swapp e lo installa per il tuo utente, con collegamenti sul Desktop e nel Menu Start e avvio con Windows. Serve il [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), gratuito: se manca, l'installer propone di installarlo con `winget`. Non servono i permessi di amministratore. Richiede Windows 10 o 11 x64.

## Cosa puoi fare

- **Ruota e aura.** La ruota segue il cursore tra i monitor e un'aura blu illumina i bordi dello schermo mentre è attiva. Premi **Tab** o usa la rotellina per passare dai formati agli strumenti; se la ruota è stata aperta con la pressione prolungata, usa la rotellina o clicca la pillola al centro. Una selezione mista si può suddividere per tipo di file.
- **Anteprima rapida.** Premi **Spazio** durante il trascinamento. Esplora i modelli 3D con vista orbitale e tavola a quattro viste, consulta la palette delle immagini e visualizza testo e forme d'onda.
- **Apertura con pressione prolungata.** Attiva l'opzione in *Attivazione & Input* e tieni premuto il click su un file selezionato in Esplora File o sul Desktop (default 3 secondi, regolabile) per aprire la ruota senza premere alcun tasto. Per uscire premi il tasto destro del mouse o Esc.
- **Strumenti rapidi.** Ritaglia, ruota, ridimensiona, sfoca aree sensibili, unisci PDF, rimuovi sfondi, estrai testo con OCR e raccogli i risultati in ZIP o, se WinRAR è installato, in RAR. Le cartelle diventano archivi accanto alla cartella originale.
- **PDF per l'archiviazione e trascrizione senza connessione.** Converti i file compatibili in PDF/A-2b. **Unisci PDF** conserva dimensione e orientamento di ogni pagina; con **A** scegli Originale, A4 o A3. Con il motore facoltativo Whisper puoi trascrivere audio e video in TXT o SRT sul tuo PC.
- **Cartelle automatiche, preset e accessibilità.** Conversioni automatiche con preset, modello del nome (per esempio `{nome}_{data}`), cartella dei risultati e scelta sull'originale (lasciarlo, spostarlo in `Originali` o nel Cestino), più ricette, Hub delle impostazioni e selezione con lo sguardo per i dispositivi Tobii.

## Formati e motori

| Categoria | Esempi | Motore |
| --- | --- | --- |
| Immagini | PNG, JPEG, WebP, BMP, TIFF, GIF, ICO | Integrato |
| PDF e documenti | PDF/A-2b, pagine PDF come immagini, estrazione testo, DOCX, ODT, Markdown | Integrato, Pandoc o LibreOffice secondo la conversione |
| Dati strutturati | JSON, JSONL, YAML, TOML, XML, CSV, TSV, INI | Integrato |
| Fogli di calcolo | XLSX, XLSM, XLTX, XLS, ODS in PDF, CSV, JSON e altri | Integrato (LibreOffice preferito per il PDF se installato) |
| 3D e vettoriale | OBJ, FBX, STL, PLY, GLB, GLTF, 3MF, DAE, SVG, DXF | Integrato |
| Archivi | ZIP, TAR, GZ, TGZ, CBZ, 7Z | Integrato |
| Audio e video | MP3, WAV, FLAC, MP4, MKV, WebM, trascrizioni TXT e SRT | FFmpeg o Whisper (motori facoltativi) |

I formati di uscita dipendono dai file selezionati e dai motori installati. La conversione avviene sul tuo PC. Swapp elabora i file in una cartella temporanea e salva i risultati nella destinazione configurata.

## Compilazione da sorgente

Installa il [.NET 10 SDK x64](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
dotnet build src/Swapp/Swapp.csproj -c Release -warnaserror
dotnet run --project src/Swapp/Swapp.csproj -c Release --no-build -- --test-input
dotnet run --project src/Swapp/Swapp.csproj -c Release --no-build -- --test-conversions
```

[Architettura](ARCHITECTURE.md) · [Come contribuire](CONTRIBUTING.md)

## Licenza

Swapp è distribuito con licenza [GNU GPLv3](LICENSE) (`GPL-3.0-only`).

- Codice e risorse originali di FLIP: Copyright © 2026 The Tiny Foundry / Raffaele Acanfora.
- Modifiche di Swapp (rebrand, nuova interfaccia e automazioni): Copyright © 2026 gli autori di Swapp.

I [componenti di terze parti](THIRD_PARTY_NOTICES.md) conservano le rispettive licenze.
