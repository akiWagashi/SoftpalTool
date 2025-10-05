using SoftPalTool.Archive.Pac.Models;
using System.Collections.Immutable;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace SoftPalTool.Archive.Pac.Components;

public static class PacExtractor
{

    public static ImmutableArray<PacResourceEntry> GetResourcesCatalog(BinaryReader sourceReader, Regex filter)
    {
        sourceReader.BaseStream.Seek(8, SeekOrigin.Begin);

        uint resourceCount = sourceReader.ReadUInt32();

        sourceReader.BaseStream.Seek(PacConstants.ResourceEntrySectionOffset, SeekOrigin.Begin);

        PacResourceEntry[] resourceEntries = new PacResourceEntry[resourceCount];

        sourceReader.Read(MemoryMarshal.AsBytes(resourceEntries.AsSpan()));

        var builder = ImmutableArray.CreateBuilder<PacResourceEntry>((int)resourceCount);

        foreach (ref var entry in resourceEntries.AsSpan())
        {

            string resourceName = entry.GetResourceName();

            if (filter.IsMatch(resourceName))
            {
                builder.Add(entry);
            }

        }

        return builder.MoveToImmutable();
    }

    public static void ExtractResources(BinaryReader reader, PacResourceEntry pacResourceEntry, string resourceName, string extractDirectory)
    {

        byte[] dataBuffer = new byte[pacResourceEntry.Size];

        lock (reader)
        {
            reader.BaseStream.Seek(pacResourceEntry.Offset, SeekOrigin.Begin);
            reader.Read(dataBuffer, 0, (int)pacResourceEntry.Size);
        }

        string outputFile = Path.Combine(extractDirectory, resourceName);

        File.WriteAllBytes(outputFile, dataBuffer);

    }

    public static int ExtractResourcesByList
        (BinaryReader reader, 
        ImmutableArray<PacResourceEntry> resourceEntries, 
        string extractorDirectory, 
        Action<string> messageAction)
    {
        int extractCount = 0;

        Parallel.ForEach(resourceEntries, pacResourceEntry =>
        {
            string resourceName = pacResourceEntry.GetResourceName();

            try
            {
            
                ExtractResources(reader, pacResourceEntry, resourceName, extractorDirectory);
                Interlocked.Increment(ref extractCount);

                messageAction($"SUCCESS : extracted resource {pacResourceEntry.GetResourceName()}");
            }
            catch (Exception ex)
            {
                messageAction($"ERROR : failed to extract resource {resourceName}, because {ex.Message}");
            }
        });

        return extractCount;
    }

    /// <summary>
    /// Tries to check whether a PAC file has the correct format.
    /// Note: This method involves some extra I/O overhead, but it is not significant.
    /// </summary>
    public static bool TryCheckFormat(string sourceFile, out string reason)
    {
        reason = string.Empty;

        if (!File.Exists(sourceFile))
        {
            reason = "the file does not exist";
            return false;
        }

        using FileStream fileStream = File.OpenRead(sourceFile);

        if (fileStream.Length <= PacConstants.ArchiveMinSize)
        {
            reason = "the file size is too small";
            return false;
        }

        using BinaryReader binaryReader = new BinaryReader(fileStream);

        return TryCheckFormat(binaryReader, out reason);

    }

    private static bool TryCheckFormat(BinaryReader sourceReader, out string reason)
    {
        reason = string.Empty;

        byte[] headerSignature = sourceReader.ReadBytes(PacConstants.HeaderSignature.Length);

        if (!headerSignature.SequenceEqual(PacConstants.HeaderSignature))
        {
            reason = "the file Header signature mismatch";
            return false;
        }

        sourceReader.BaseStream.Seek(-PacConstants.FooterSignature.Length, SeekOrigin.End);

        byte[] footerSignature = sourceReader.ReadBytes(PacConstants.FooterSignature.Length);

        if (!footerSignature.SequenceEqual(PacConstants.FooterSignature))
        {
            reason = "the file Footer signature mismatch";
            return false;
        }

        sourceReader.BaseStream.Seek(8, SeekOrigin.Begin); //Header Signature(4) + Zero(4)

        uint fileEntryCount = sourceReader.ReadUInt32();

        if (fileEntryCount == 0)
        {
            reason = "the file has 0 resource entries";
            return false;
        }

        return true;
    }
}