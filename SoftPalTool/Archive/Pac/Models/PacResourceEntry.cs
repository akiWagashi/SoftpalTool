namespace SoftPalTool.Archive.Pac.Models;

public unsafe struct PacResourceEntry
{
    public fixed byte Name[PacConstants.ResourceEntryNameSize];

    public uint Size;

    public uint Offset;
}

public static class ResourceEntryExtensions
{
    public static unsafe string GetResourceName(in this PacResourceEntry entry)
    {
        fixed(byte* namePtr = entry.Name) 
        {
            Span<byte> nameSpan = new Span<byte>(namePtr, PacConstants.ResourceEntryNameSize);
            int length = nameSpan.IndexOf((byte)0);
            if(length < 0) 
            {
                length = nameSpan.Length;
            }
            return System.Text.Encoding.ASCII.GetString(nameSpan.Slice(0, length));
        }
    }

    public static unsafe void SetResourceName(ref this PacResourceEntry entry, Span<byte> source) 
    {
        fixed(byte* namePtr = entry.Name) 
        {
            Span<byte> nameSpan = new Span<byte>(namePtr, (int)PacConstants.ResourceEntryNameSize);
            source.Slice(0, Math.Min(PacConstants.ResourceEntryNameSize, source.Length)).CopyTo(nameSpan);
        }
    }
}