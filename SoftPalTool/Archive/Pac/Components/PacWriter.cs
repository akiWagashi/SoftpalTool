using SoftPalTool.Archive.Pac.Models;
using System.Collections.Immutable;
using System.Runtime.InteropServices;

namespace SoftPalTool.Archive.Pac.Components;

public static class PacWriter 
{
	public static int WriteArchive(string sourceDirectory, string archivePath, Action<string> messageAction) 
	{
		using FileStream fileStream = File.Create(archivePath);
		using BinaryWriter archiveWriter = new BinaryWriter(fileStream);

        //MSDN:the order of the returned file names is not guaranteed by GetFiles
        var fileinfos = new DirectoryInfo(sourceDirectory).GetFiles().OrderBy(f => f.Name).ToImmutableArray();

        //wirte archive header
        archiveWriter.Write(PacConstants.HeaderSignature.AsSpan());
        archiveWriter.Write(0); //reserved
        archiveWriter.Write(fileinfos.Length);	//resource count

        //write catalog and resources data
        int writeCount = WriteResourcesByList(archiveWriter, fileinfos.AsSpan(), messageAction);

        //write archive footer
        archiveWriter.Write(PacConstants.FooterSignature.AsSpan());

		archiveWriter.Flush();

        return writeCount;
	}

	public static bool TryCheckDirectory(string sourceDirectory, out string reason) 
	{
		reason = string.Empty;

		if(!Directory.Exists(sourceDirectory)) 
		{
			reason = "the source directory does not exist";
			return false;
		}

		if(Directory.EnumerateDirectories(sourceDirectory).Any()) 
		{
			reason = "the source directory contains subdirectories";
			return false;
		}

		if(!Directory.EnumerateFiles(sourceDirectory).Any()) 
		{
			reason = "the source directory does not contain any files";
			return false;
        }

        return true;
	}

    private static int WriteResourcesByList(BinaryWriter archiveWriter, ReadOnlySpan<FileInfo> fileinfos, Action<string> messageAction)
	{
        PacIndexEntry[] indexEntries = new PacIndexEntry[PacConstants.IndexEntryCount];
        PacResourceEntry[] resourceEntries = new PacResourceEntry[fileinfos.Length];

		Span<byte> indexBytes = MemoryMarshal.AsBytes(indexEntries.AsSpan());
		Span<byte> resourceBytes = MemoryMarshal.AsBytes(resourceEntries.AsSpan());

        archiveWriter.Write(indexBytes);
        archiveWriter.Write(resourceBytes);

        int checksum = BitConverter.GetBytes(fileinfos.Length).Sum(b => b);

        int writtenCount = 0; 
        uint dataOffset = PacConstants.ResourceEntrySectionOffset + (PacConstants.ResourceEntrySize * (uint)fileinfos.Length);

        for (int i = 0; i < fileinfos.Length; i++)
        {
            if(TryWriteResourceData(archiveWriter, fileinfos[i], ref checksum, messageAction)) 
            {
                //write entry info
                byte[] fileNameBytes = PacConstants.EntryNameEncoding.GetBytes(fileinfos[i].Name);

                resourceEntries[i].SetResourceName(fileNameBytes);
                resourceEntries[i].Size = (uint)fileinfos[i].Length;
                resourceEntries[i].Offset = dataOffset;

                dataOffset += (uint)fileinfos[i].Length;

                if (indexEntries[fileNameBytes[0]].ResourceEntryCount == 0) 
                {
                    indexEntries[fileNameBytes[0]].FirstResourceEntryIndex = (uint)i;
                }

                indexEntries[fileNameBytes[0]].ResourceEntryCount++;

                writtenCount++;
            }
        }

        archiveWriter.Seek((int)PacConstants.HeaderSectionSize, SeekOrigin.Begin);
        archiveWriter.Write(indexBytes);
        archiveWriter.Write(resourceBytes);

        checksum += PacConstants.HeaderSignature.Sum(b => b);

        foreach (var b in indexBytes)
        {
            checksum += b;
        }

        foreach (var b in resourceBytes)
        {
            checksum += b;
        }

        archiveWriter.Seek(0, SeekOrigin.End);
        archiveWriter.Write(checksum);

        return writtenCount;
	}

    private static bool TryWriteResourceData(BinaryWriter archiveWriter, FileInfo fileInfo, ref int checksum, Action<string> messageAction) 
    {
        try
        {
            byte[] fileData = File.ReadAllBytes(fileInfo.FullName);
            archiveWriter.Write(fileData);

            checksum += fileData.Sum(b => b);

            messageAction($"INFO : write {fileInfo.Name} to archive");
            return true;
        }
        catch (Exception ex) 
        {
            messageAction($" WARN : failed of write file {fileInfo.Name}, because {ex.Message} ");
            return false;
        }
    }

}