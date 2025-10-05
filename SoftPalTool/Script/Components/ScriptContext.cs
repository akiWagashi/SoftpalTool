using System.Collections.Immutable;
using System.Runtime.InteropServices;

namespace SoftPalTool.Script.Components;

public class ScriptContext
{
    public int[] Buffer { get; set; }
    public int Position { get; set; } = 0;

    public ScriptContext(ReadOnlySpan<byte> buffer)
    {

        ImmutableArray<byte> signature = [0x53, 0x76, 0x32, 0x30]; //Sv20

        if (buffer.Length < signature.Length || !buffer.Slice(0, signature.Length).SequenceEqual(signature.AsSpan()))
        {
            throw new InvalidDataException("The SCRIPT.SRC has an invalid format");
        }

        Buffer = MemoryMarshal.Cast<byte, int>(buffer).ToArray();
    }

};