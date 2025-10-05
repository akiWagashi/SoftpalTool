using SoftPalTool.Archive.Pac;
using SoftPalTool.Archive.Pac.Components;
using SoftPalTool.Script;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace SoftPalTool;
internal class Program
{
    internal static void Main(string[] args)
    {

        if (args.Length < 2)
        {
            PrintUsage();
            return;
        }

        try
        {

            Stopwatch stopwatch = Stopwatch.StartNew();

            if (Run(args)) 
            {
                stopwatch.Stop();

                Console.WriteLine($"SUCCESS : complete the task in {stopwatch.ElapsedMilliseconds} ms");
            } 

        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERROR : {ex.Message}");
        }

    }

    internal static void PrintUsage()
    {
        Console.WriteLine("Usage:");
        Console.WriteLine("ToolName -ea <target path> [output directory] [regex filter]");
        Console.WriteLine("ToolName -wa <source directory> <archive path>");
        Console.WriteLine("ToolName -es <script directory> [output directory]");
        Console.WriteLine("ToolName -ws <script directory> <scene text directory>");
    }

    internal static bool Run(ReadOnlySpan<string> args) 
    {
        string command = args[0].ToLower();

        switch (command)
        {
            case "-ea":
            {
                string targetFile = args[1];
                string extractDirectory = args.Length >= 3 ? args[2] : Path.Combine(Path.GetDirectoryName(targetFile) ?? string.Empty, Path.GetFileNameWithoutExtension(targetFile));
                string filterPattern = args.Length >= 4 ? args[3] : ".*";
                Regex filter = new Regex(filterPattern, RegexOptions.IgnoreCase);

                PacExtractHelper.ExtractAllResources(targetFile, extractDirectory, filter);
                break;
            }
            case "-wa":
            {
                if(args.Length < 3)
                {
                    Console.WriteLine("missing argument(s) for write archive command");
                    return false;
                }

                string sourceDirectory = args[1];
                string archivePath = args[2];
                PacWriteHelper.WriteAllResourcesToArchive(sourceDirectory, archivePath);
                break;
            }
            case "-es": 
            {
                string outputDirectory = args.Length >= 3 ? args[2] : Path.Combine(args[1], "text");

                SceneHelper.ExtractAllTexts(args[1], outputDirectory);
                break;
            }
            case "-ws": 
            {
                if(args.Length < 3) 
                {
                    Console.WriteLine("missing argument(s) for write scene command");
                    return false;
                }
                
                string scriptDirectory = args[1];
                string sceneTextDirectory = args[2];

                SceneHelper.UpdateAllTexts(scriptDirectory, sceneTextDirectory);
                break;
            }
            default:
            {
                Console.WriteLine($"ERROR : unsupport command {command}");
                break;
            }
        }

        return true;
    }
}

