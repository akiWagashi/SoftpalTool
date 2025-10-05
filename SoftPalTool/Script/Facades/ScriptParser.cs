using System.Collections.Immutable;
using System.Collections.Frozen;
using SoftPalTool.Script.Models;
using SoftPalTool.Script.Components;

namespace SoftPalTool.Script.Facades;

public sealed class ScriptParser
{
    public FrozenDictionary<string, ImmutableArray<string>> SceneToTextsMap => _sceneToTextsMap
        .Select(kv => KeyValuePair.Create(kv.Key, kv.Value.ToImmutableArray()))
        .ToFrozenDictionary();

    private readonly ScriptProcessor _scriptProcessor = null!;

    private readonly TextProcessor _textProcessor = null!;

    private string? _currentScene = null;

    private Dictionary<string, List<string>> _sceneToTextsMap = null!;

    public ScriptParser(ReadOnlySpan<byte> scriptBuffer, ReadOnlySpan<byte> textBuffer, bool textIsEncrypt)
    {

        BuiltInFuncProcessor builtInFuncProcessor = new BuiltInFuncProcessor
        {
            PlayDialogueAction = ParsePlayDialogue,
            AddChoiceAction = ParseAddChoice,
            StartSceneAction = ParseStartScene
        };

        _scriptProcessor = new ScriptProcessor(scriptBuffer, builtInFuncProcessor);

        _textProcessor = new TextProcessor(textBuffer, textIsEncrypt);
    }

    public void ParseScript()
    {
        _sceneToTextsMap = new Dictionary<string, List<string>>();

        _scriptProcessor.Process();
    }

    private void ParsePlayDialogue(ScriptContext scriptContext)
    {
        if (string.IsNullOrEmpty(_currentScene))
        {
            return;
        }

        scriptContext.Position -= 6; //move to dialogueText parameter(this an offset into TEXT.DAT)

        string dialogueText = _textProcessor.GetTextByOffset(scriptContext.Buffer[scriptContext.Position]);

        _sceneToTextsMap[_currentScene].Add(dialogueText);

        scriptContext.Position += 2; //move to charName parameter(this an offset into TEXT.DAT)

        int charNameOffset = scriptContext.Buffer[scriptContext.Position];

        if (charNameOffset != ScriptConstants.Null)
        {
            _sceneToTextsMap[_currentScene].Add(_textProcessor.GetTextByOffset(charNameOffset));
        }

        scriptContext.Position += 4; //return to functionCode
    }

    private void ParseAddChoice(ScriptContext scriptContext)
    {
        if (string.IsNullOrEmpty(_currentScene))
        {
            return;
        }

        scriptContext.Position -= 2; //move to choiceText parameter(this an offset into TEXT.DAT)

        string choiceText = _textProcessor.GetTextByOffset(scriptContext.Buffer[scriptContext.Position]);

        _sceneToTextsMap[_currentScene].Add(choiceText);

        scriptContext.Position += 2;
    }

    private void ParseStartScene(ScriptContext scriptContext)
    {
        scriptContext.Position -= 2; //move to sceneName parameter(this an offset into TEXT.DAT)
        _currentScene = _textProcessor.GetTextByOffset(scriptContext.Buffer[scriptContext.Position]);

        _sceneToTextsMap.Add(_currentScene, new List<string>(200));

        scriptContext.Position += 2;
    }

}
