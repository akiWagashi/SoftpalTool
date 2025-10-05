
using SoftPalTool.Script.Models;
using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Runtime.InteropServices;

namespace SoftPalTool.Script.Components;

public class TextProcessor
{
    public int TextCount { get; private set; } = 0;
    public byte[] Buffer { get; private set; } = null!;

    private byte[] _originBuffer = null!;

    public TextProcessor(ReadOnlySpan<byte> buffer, bool isEncrypt) 
    {
        ImmutableArray<byte> signature = [0x54, 0x45, 0x58, 0x54, 0x5F, 0x4C, 0x49, 0x53, 0x54, 0x5F, 0x5F]; //TEXT_LIST__

        if (buffer.Length < signature.Length || !buffer.Slice(1, signature.Length).SequenceEqual(signature.AsSpan())) 
        {
            throw new InvalidDataException("The TEXT.DAT has an invalid format");
        }

        TextCount = MemoryMarshal.Read<int>(buffer.Slice(0xC, 4));

        _originBuffer = buffer.ToArray();

        if (isEncrypt) 
        {
            Cryptor.Decrypt(_originBuffer.AsSpan(0x10));
        }

        Buffer = _originBuffer.ToArray();
    }
    public string GetTextByOffset(int offset)
    {
        offset += 4;

        int length = Buffer.AsSpan(offset).IndexOf((byte)0);

        return ScriptConstants.SourceTextEncoding.GetString(Buffer.AsSpan(offset, length));
    }

    public FrozenDictionary<string, Queue<int>> AppendSceneText(FrozenDictionary<string, ImmutableArray<string>> sceneToTextsMap) 
    {
        Dictionary<string, Queue<int>> sceneToOffsetQueueMap = new();

        List<byte> buildBuffer = new(_originBuffer.Length*2);
        buildBuffer.AddRange(_originBuffer);

        int position = _originBuffer.Length;

        foreach(var (sceneName, texts) in sceneToTextsMap) 
        {
            Queue<int> offsetQueue = new(texts.Length);

            foreach (string text in texts) 
            {
                offsetQueue.Enqueue(position);

                buildBuffer.AddRange(BitConverter.GetBytes(position));
                position += 4;

                byte[] textBytes = ScriptConstants.TargetTextEncoding.GetBytes(text + '\0');
                buildBuffer.AddRange(textBytes);
                position += textBytes.Length;

                TextCount++;
            }

            sceneToOffsetQueueMap.Add(sceneName, offsetQueue);
        }

        byte[] textCountBytes = BitConverter.GetBytes(TextCount);
        textCountBytes.CopyTo(CollectionsMarshal.AsSpan(buildBuffer).Slice(0xC));

        Buffer = buildBuffer.ToArray();

        return sceneToOffsetQueueMap.ToFrozenDictionary();
    }
}

