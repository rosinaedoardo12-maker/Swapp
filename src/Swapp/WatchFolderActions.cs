using System;
using System.IO;
using System.Linq;
using Swapp.Core;

namespace Swapp;

/// <summary>
/// Azioni che una cartella automatica esegue dopo la conversione: nome del risultato da un modello,
/// cartella di destinazione e destino dell'originale. Funzioni pure o con effetti solo sui percorsi indicati.
/// </summary>
public static class WatchFolderActions
{
    /// <summary>Nome della sottocartella dove finiscono gli originali spostati.</summary>
    public const string OriginalsFolderName = "Originali";

    /// <summary>
    /// Espande il modello del nome. Segnaposto: {nome} (nome del file senza estensione), {data} (aaaa-MM-gg),
    /// {ora} (HHmmss), {anno}, {mese}, {giorno}. Modello vuoto = nome originale. Il risultato non contiene mai
    /// separatori di percorso né caratteri non validi.
    /// </summary>
    public static string ExpandTemplate(string? template, string sourcePath, DateTime now)
    {
        string name = Path.GetFileNameWithoutExtension(sourcePath);
        if (string.IsNullOrWhiteSpace(template)) return name;

        string expanded = template
            .Replace("{nome}", name, StringComparison.OrdinalIgnoreCase)
            .Replace("{data}", now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase)
            .Replace("{ora}", now.ToString("HHmmss", System.Globalization.CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase)
            .Replace("{anno}", now.ToString("yyyy", System.Globalization.CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase)
            .Replace("{mese}", now.ToString("MM", System.Globalization.CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase)
            .Replace("{giorno}", now.ToString("dd", System.Globalization.CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase);

        char[] invalid = Path.GetInvalidFileNameChars();
        string clean = new string(expanded.Where(c => Array.IndexOf(invalid, c) < 0).ToArray()).Trim().TrimEnd('.', ' ');
        return clean.Length == 0 ? name : clean;
    }

    /// <summary>True se il percorso indicato è una cartella assoluta utilizzabile come destinazione.</summary>
    public static bool IsUsableFolder(string? folder) =>
        !string.IsNullOrWhiteSpace(folder) && Path.IsPathRooted(folder) && !folder.StartsWith(@"\\", StringComparison.Ordinal);

    /// <summary>
    /// Rinomina e/o sposta un risultato di conversione secondo la regola. Non sovrascrive mai un file esistente:
    /// in caso di conflitto aggiunge " (2)", " (3)" e così via. Restituisce il percorso finale.
    /// </summary>
    public static string PlaceOutput(string outputPath, string sourcePath, WatchFolderRule rule, DateTime now)
    {
        bool hasTemplate = !string.IsNullOrWhiteSpace(rule.NameTemplate);
        bool hasFolder = IsUsableFolder(rule.OutputFolder);
        if (!hasTemplate && !hasFolder) return outputPath;

        string sourceBase = Path.GetFileNameWithoutExtension(sourcePath);
        string outBase = Path.GetFileNameWithoutExtension(outputPath);
        string extension = Path.GetExtension(outputPath);

        string newBase = outBase;
        if (hasTemplate)
        {
            string expanded = ExpandTemplate(rule.NameTemplate, sourcePath, now);
            // Conserva i suffissi del motore (per esempio ".page-001" nei PDF convertiti in immagini).
            string suffix = outBase.StartsWith(sourceBase, StringComparison.OrdinalIgnoreCase) ? outBase[sourceBase.Length..] : "";
            newBase = expanded + suffix;
        }

        string targetDir = hasFolder ? Path.GetFullPath(rule.OutputFolder) : Path.GetDirectoryName(outputPath)!;
        Directory.CreateDirectory(targetDir);
        string destination = UniquePath(targetDir, newBase, extension, except: outputPath);
        if (string.Equals(destination, outputPath, StringComparison.OrdinalIgnoreCase)) return outputPath;

        File.Move(outputPath, destination);
        return destination;
    }

    /// <summary>Sposta l'originale nella sottocartella "Originali" accanto a lui. Restituisce il nuovo percorso.</summary>
    public static string MoveToOriginals(string sourcePath)
    {
        string dir = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(sourcePath))!, OriginalsFolderName);
        Directory.CreateDirectory(dir);
        string destination = UniquePath(dir, Path.GetFileNameWithoutExtension(sourcePath), Path.GetExtension(sourcePath), except: null);
        File.Move(sourcePath, destination);
        return destination;
    }

    private static string UniquePath(string dir, string baseName, string extension, string? except)
    {
        string candidate = Path.Combine(dir, baseName + extension);
        for (int i = 2; File.Exists(candidate) || Directory.Exists(candidate); i++)
        {
            if (except != null && string.Equals(candidate, except, StringComparison.OrdinalIgnoreCase)) return candidate;
            candidate = Path.Combine(dir, $"{baseName} ({i}){extension}");
        }
        return candidate;
    }
}
