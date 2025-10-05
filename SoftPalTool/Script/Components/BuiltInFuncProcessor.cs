using SoftPalTool.Script.Models;

namespace SoftPalTool.Script.Components;
public class BuiltInFuncProcessor
{
    public required Action<ScriptContext> PlayDialogueAction { get; init; }
    public required Action<ScriptContext> AddChoiceAction { get; init; }
    public required Action<ScriptContext> StartSceneAction { get; init; }

    public void Process(ScriptContext scriptContext, BuiltInFuncCode builtInFunctionCode) 
    {
        switch (builtInFunctionCode)
        {
            case BuiltInFuncCode.PlayDialogue:
            case BuiltInFuncCode.PlayDialogueAsync:
            {
                PlayDialogueAction(scriptContext);
                break;
            }
            case BuiltInFuncCode.AddChoice:
            {
                AddChoiceAction(scriptContext);
                break;
            }
            case BuiltInFuncCode.StartScene:
            {
                StartSceneAction(scriptContext);
                break;
            }
            default:
            {
                
                break;
            }
        }

        scriptContext.Position += 2; //skip return value of the call
    }

}

