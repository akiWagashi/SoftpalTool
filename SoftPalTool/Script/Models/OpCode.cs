namespace SoftPalTool.Script.Models;

public enum OpCode
{
    Mov         = 0x10001,
    Add         = 0x10002,
    Mul         = 0x10004,
    Xor         = 0x10008,
    If          = 0x1000A,
    JmpBack     = 0x1000B,
    NotEqual    = 0x1000D,
    CallBuiltin = 0x10017,
    Pop         = 0x1001E,
    Push        = 0x1001F,
}
