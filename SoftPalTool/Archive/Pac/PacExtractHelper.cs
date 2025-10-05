using SoftPalTool.Archive.Pac.Components;
using SoftPalTool.Archive.Pac.Models;
using System.Collections.Immutable;
using System.Text.RegularExpressions;

namespace SoftPalTool.Archive.Pac;

internal static class PacExtractHelper
{
    internal static void ExtractAllResources(string sourceFile, string extractDirectory, Regex filter)
    {
        if (!PacExtractor.TryCheckFormat(sourceFile, out string reason))
        {
            Console.WriteLine($"ERROR : failed to extract resources, because {reason}");
            return;
        }

        using FileStream fileStream = File.OpenRead(sourceFile);
        using BinaryReader sourceReader = new BinaryReader(fileStream);

        ImmutableArray<PacResourceEntry> resourceEntries = PacExtractor.GetResourcesCatalog(sourceReader, filter);

        if (!string.IsNullOrEmpty(extractDirectory) && !Directory.Exists(extractDirectory))
        {
            Directory.CreateDirectory(extractDirectory);
        }

        int extractCount = PacExtractor.ExtractResourcesByList(sourceReader, resourceEntries, extractDirectory, Console.WriteLine);

        Console.WriteLine($"INFO : extracted {extractCount}/{resourceEntries.Length} from {Path.GetFileName(sourceFile)}");
    }
}
