using System.ComponentModel;
using ModelContextProtocol.Server;
using ValueSequencer;

namespace Yijing.Hexagram;

[McpServerToolType]
public sealed class HexagramTools
{
    static HexagramTools() => Sequences.Initialise();

    [McpServerTool(Name = "auto_cast", ReadOnly = true, OpenWorld = false)]
    [Description("Creates a fresh Yijing cast and returns its description, including the moving lines and resulting hexagram when present.")]
    public static string AutoCast()
    {
        var hexagram = new CHexagramValueSequencer(0);
		new CHexagramSequences().AutoCast(ref hexagram); //, Random.Shared);
        return hexagram.DescribeCast();
    }
}
