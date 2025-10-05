using System.Runtime.InteropServices;

namespace SoftPalTool.Script.Components;

public static class Cryptor
{
    private const uint FirstKey = 0x84DF873;

    private const uint SecondKey = 0xFF987DEE;

    public static void Decrypt(Span<byte> data) => Decrypt(MemoryMarshal.Cast<byte, uint>(data));

    public static void Encrypt(Span<byte> data) => Encrypt(MemoryMarshal.Cast<byte, uint>(data));

    public static void Decrypt(Span<uint> data)
    {
        byte shift = 4;
        Span<byte> dataByteSpan = MemoryMarshal.AsBytes(data);
        
        for(int i = 0; i < data.Length; i++)
        {
            dataByteSpan[i * 4] = dataByteSpan[i * 4].RotateLeft(shift);
            shift++;

            data[i] ^= FirstKey;
            data[i] ^= SecondKey;
        }

    }

    public static void Encrypt(Span<uint> data)
    {
        byte shift = 4;
        Span<byte> dataByteSpan = MemoryMarshal.AsBytes(data);

        for(int i = 0; i < data.Length; i++)
        {
            data[i] ^= SecondKey;
            data[i] ^= FirstKey;

            dataByteSpan[i * 4] = dataByteSpan[i * 4].RotateRight(shift);
            shift++;
        }
    }

    private static byte RotateLeft(this byte value, int shift) 
    {
        shift %= 8;
        return (byte)((value << shift) | (value >> (8 - shift)));
    }

    private static byte RotateRight(this byte value, int shift) 
    {
        shift %= 8;
        return (byte)((value >> shift) | (value << (8 - shift)));
    }

}