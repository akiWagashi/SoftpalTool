using SoftPalTool.Archive.Pac.Components;

namespace SoftPalTool.Archive.Pac;

internal class PacWriteHelper
{
    internal static void WriteAllResourcesToArchive(string sourceDirectory, string archivePath) 
    {
        if(!PacWriter.TryCheckDirectory(sourceDirectory, out string reason)) 
        {
            Console.WriteLine($"Error : {reason}");
            return;
        }

       int writeCount = PacWriter.WriteArchive(sourceDirectory, archivePath, Console.WriteLine);

       Console.WriteLine($"INFO : write {writeCount}/{Directory.EnumerateFiles(sourceDirectory).Count()} files to {Path.GetFileName(archivePath)}");
    } 

}

