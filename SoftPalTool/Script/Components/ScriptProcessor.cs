
using SoftPalTool.Script.Models;

namespace SoftPalTool.Script.Components;

public class ScriptProcessor
{
    public ScriptContext Context { get; init; } = null!;

    private readonly OpcodeProcessor _opcodeProcessor = null!;

    public ScriptProcessor(ReadOnlySpan<byte> buffer, BuiltInFuncProcessor builtInFuncProcessor) 
    {
        Context = new ScriptContext(buffer);

        _opcodeProcessor = new OpcodeProcessor 
        {
            BuiltInFunctionAction = builtInFuncProcessor.Process
        };
    }

    public void Process() 
    {
        for(Context.Position = 0x3; Context.Position < Context.Buffer.Length; ) 
        {   
            _opcodeProcessor.Process(Context, (OpCode)Context.Buffer[Context.Position]);
        }
    }


}

