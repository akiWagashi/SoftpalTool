using System.Collections.Frozen;
using System.Collections.Immutable;
using SoftPalTool.Script.Models;
using SoftPalTool.Script.Components;
using SoftPalTool.Script.Facades;

namespace SoftPalTool.Script;

internal static class SceneHelper 
{

    private const char SourceTextFlag = '★';

    private const char TargetTextFlag = '☆';

    private const int IndexLength = 5;

    private const int PrefixLength = 2 + IndexLength;

    private static readonly string UpdatedPrefix = "UPDATED_";

    internal static void ExtractAllTexts(string scriptDirecotry,string sceneTextDirecotry) 
    {
        string sourceScriptSrc = Path.Combine(scriptDirecotry, ScriptConstants.ScriptSrcFile);
        string sourceTextDat = Path.Combine(scriptDirecotry, ScriptConstants.TextDatFile);

        ScriptParser scriptParser = new ScriptParser(File.ReadAllBytes(sourceScriptSrc), File.ReadAllBytes(sourceTextDat), true);

        scriptParser.ParseScript();

        if (!string.IsNullOrEmpty(sceneTextDirecotry) && !Directory.Exists(sceneTextDirecotry))
        {
            Directory.CreateDirectory(sceneTextDirecotry);
        }

        foreach (var item in scriptParser.SceneToTextsMap)
        {
            string sceneFile = Path.Combine(sceneTextDirecotry, Path.ChangeExtension(item.Key, "txt"));

            using (FileStream fileStream = File.Create(sceneFile))
            {
                using (StreamWriter writer = new StreamWriter(fileStream, ScriptConstants.TargetTextEncoding))
                {
                    for (int i = 0; i < item.Value.Length; i++)
                    {
                        var text = item.Value[i];
                        writer.WriteLine($"{OriginTextPrefix(i)}{text}");
                        writer.WriteLine($"{TranslatedTextPrefix(i)}{text}");
                        writer.WriteLine();
                    }

                    writer.Flush();
                }
            }
        }
    }

    internal static void UpdateAllTexts(string scriptDirectory, string sceneTextDirectory) 
    {
        string sourceScriptSrc = Path.Combine(scriptDirectory, ScriptConstants.ScriptSrcFile);
        string sourceTextDat = Path.Combine(scriptDirectory, ScriptConstants.TextDatFile);

        FrozenDictionary<string, ImmutableArray<string>> sceneToTextsMap = new DirectoryInfo(sceneTextDirectory).GetFiles()
            .ToFrozenDictionary(
                sceneFile => Path.GetFileNameWithoutExtension(sceneFile.Name),  
                sceneFile => File.ReadLines(sceneFile.FullName, ScriptConstants.TargetTextEncoding)
                    .Where( text => text.StartsWith(TargetTextFlag) )
                    .Select( text => text.Substring(PrefixLength) )
                    .ToImmutableArray()
            );

        ScriptUpdater scriptUpdater = new ScriptUpdater(File.ReadAllBytes(sourceScriptSrc), File.ReadAllBytes(sourceTextDat), true);

        scriptUpdater.UpdateScript(sceneToTextsMap);

        string updatedSscriptSrc = Path.Combine(scriptDirectory, UpdatedPrefix+ScriptConstants.ScriptSrcFile);
        string updatedTextDat = Path.Combine(scriptDirectory, UpdatedPrefix+ScriptConstants.TextDatFile);

        File.WriteAllBytes(updatedSscriptSrc, scriptUpdater.ScriptBuffer);

        byte[] textBuffer = scriptUpdater.TextBuffer;

        Cryptor.Encrypt(textBuffer.AsSpan(0x10));
        File.WriteAllBytes(updatedTextDat, textBuffer);

    }

    private static string OriginTextPrefix(int i) => $"{SourceTextFlag}{i.ToString($"d{IndexLength}")}{SourceTextFlag}";
    private static string TranslatedTextPrefix(int i) => $"{TargetTextFlag}{i.ToString($"d{IndexLength}")}{TargetTextFlag}";
}

