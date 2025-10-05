using System.Collections.Immutable;
using System.Text;

namespace SoftPalTool.Archive.Pac.Models;

public static class PacConstants
{
    public static readonly ImmutableArray<byte> HeaderSignature = [0x50, 0x41, 0x43, 0x20]; //PAC\x20

    public static readonly ImmutableArray<byte> FooterSignature = [0x45, 0x4F, 0x46, 0x20]; //EOF\x20

    public static readonly Encoding EntryNameEncoding = Encoding.UTF8;

    public const int IndexEntrySize = 8; //size of PacIndexEntry struct, i don't want to use Marshal

    public const int HeaderSectionSize = 0xC;  // Signature(4) + Zero(4) + IndexEntryCount(4)

    public const int FooterSectionSize = 0x8;  // Checksum(4) + Signature(4)

    public const int IndexEntryCount = 0xFF;

    public const int ResourceEntrySize = 0x28; // Name(0x20) + Size(4) + Offset(4), i don't want to use Marshal

    public const int ResourceEntryNameSize = 0x20;

    public const int ArchiveMinSize = IndexEntrySize * IndexEntryCount;

    public const int ResourceEntrySectionOffset =  HeaderSectionSize + (IndexEntrySize * IndexEntryCount);

};