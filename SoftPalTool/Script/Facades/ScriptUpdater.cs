using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Runtime.InteropServices;
using SoftPalTool.Script.Components;
using SoftPalTool.Script.Models;

namespace SoftPalTool.Script.Facades;

public sealed class ScriptUpdater
{
    public byte[] ScriptBuffer => MemoryMarshal.AsBytes<int>(_scriptProcessor.Context.Buffer).ToArray();
    public byte[] TextBuffer => _textProcessor.Buffer.ToArray();
        
    private readonly ScriptProcessor _scriptProcessor = null!;

    private readonly TextProcessor _textProcessor = null!;

    private FrozenDictionary<string, Queue<int>> _sceneToOffsetQueueMap = null!;

    private Queue<int>? _currentOffsetQueue = null;

    public ScriptUpdater(ReadOnlySpan<byte> scriptBuffer, ReadOnlySpan<byte> textBuffer, bool textIsEncrypt)
    {
        BuiltInFuncProcessor builtInFuncProcessor = new BuiltInFuncProcessor
        {
            PlayDialogueAction = UpdatePlayDialogue,
            AddChoiceAction = UpdateAddChoice,
            StartSceneAction = UpdateStartScene
        };

        _scriptProcessor = new ScriptProcessor(scriptBuffer, builtInFuncProcessor);

        _textProcessor = new TextProcessor(textBuffer, textIsEncrypt);
    }

    public void UpdateScript(FrozenDictionary<string, ImmutableArray<string>> sceneToTextsMap)
    {
        _sceneToOffsetQueueMap = _textProcessor.AppendSceneText(sceneToTextsMap);

        _scriptProcessor.Process();
    }

    private void UpdatePlayDialogue(ScriptContext scriptContext) 
    {
        if (_currentOffsetQueue is null)
        {
            return;
        }

        scriptContext.Position -= 6; //move to dialogueText parameter(this an offset into TEXT.DAT)
        scriptContext.Buffer[scriptContext.Position] = _currentOffsetQueue.Dequeue();

        scriptContext.Position += 2; //move to charName parameter(this an offset into TEXT.DAT)
        int charNameOffset = scriptContext.Buffer[scriptContext.Position];

        if (charNameOffset != ScriptConstants.Null)
        {
            scriptContext.Buffer[scriptContext.Position] = _currentOffsetQueue.Dequeue();
        }

        scriptContext.Position += 4;
    }

    private void UpdateAddChoice(ScriptContext scriptContext) 
    {
        if (_currentOffsetQueue is null)
        {
            return;
        }

        scriptContext.Position -= 2; //move to choiceText parameter(this an offset into TEXT.DAT)
        scriptContext.Buffer[scriptContext.Position] = _currentOffsetQueue.Dequeue();

        scriptContext.Position += 2;
    }

    private void UpdateStartScene(ScriptContext scriptContext) 
    {
        scriptContext.Position -= 2;

        string scene = _textProcessor.GetTextByOffset(scriptContext.Buffer[scriptContext.Position]);

        _currentOffsetQueue = _sceneToOffsetQueueMap[scene];
    }

}
