
using System.Runtime.CompilerServices;
using System.Text;

namespace SoftPalTool.Script.Models;

public static class ScriptConstants
{
    [ModuleInitializer]
    public static void Initializer()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    public const int Null = 0x0FFFFFFF;

    public static readonly string ScriptSrcFile = "SCRIPT.SRC";

    public static readonly string TextDatFile = "TEXT.DAT";

    public static readonly Encoding SourceTextEncoding = Encoding.GetEncoding("shift_jis");

    public static readonly Encoding TargetTextEncoding = Encoding.GetEncoding("gb18030");

}