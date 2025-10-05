using SoftPalTool.Script.Models;

namespace SoftPalTool.Script.Components;

public class OpcodeProcessor
{
    public required Action<ScriptContext, BuiltInFuncCode> BuiltInFunctionAction { get; init; }
    public void Process(ScriptContext scriptContext, OpCode opCode)
    {
        scriptContext.Position++;

        switch (opCode)
        {
            case OpCode.CallBuiltin:
            {
                BuiltInFunctionAction(scriptContext, (BuiltInFuncCode)scriptContext.Buffer[scriptContext.Position]);
                break;
            }
            case OpCode.Mov:
            case OpCode.Add:
            case OpCode.Mul:
            {
                scriptContext.Position += 2; //skip the two operands 
                break;
            }
            case OpCode.Push:
            case OpCode.Pop:
            {
                scriptContext.Position += 1; //skip the operand
                break;
            }
            default:
            {
                break;
            }
        }
    }
}

