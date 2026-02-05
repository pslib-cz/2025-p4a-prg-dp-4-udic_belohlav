using Dp4CompositeMenu;
using Xunit;

namespace Dp4CompositeMenu.Tests;

public sealed class MenuRenderTests
{
    [Fact]
    public void Zobraz_Renders_Root_And_Child_With_Indentation()
    {
        var root = new MenuGroup("Root");
        root.Add(new ActionMenuItem("Child", () => { }));

        using var capture = new ConsoleCapture();
        root.Zobraz();

        var expected = string.Join(Environment.NewLine,
            "- Root",
            "  - Child",
            "");

        Assert.Equal(expected, capture.Output);
    }

    [Fact]
    public void Zobraz_Renders_Deep_Nesting_With_Increasing_Indent()
    {
        var root = new MenuGroup("Root");
        var level1 = new MenuGroup("Level 1");
        var level2 = new MenuGroup("Level 2");
        level2.Add(new ActionMenuItem("Leaf", () => { }));
        level1.Add(level2);
        root.Add(level1);

        using var capture = new ConsoleCapture();
        root.Zobraz();

        var lines = capture.Output.TrimEnd().Split(Environment.NewLine);
        Assert.StartsWith("- Root", lines[0]);
        Assert.StartsWith("  - Level 1", lines[1]);
        Assert.StartsWith("    - Level 2", lines[2]);
        Assert.StartsWith("      - Leaf", lines[3]);
    }

    [Fact]
    public void Add_Throws_When_Item_Is_Null()
    {
        var root = new MenuGroup("Root");

        Assert.Throws<ArgumentNullException>(() => root.Add(null!));
    }

    private sealed class ConsoleCapture : IDisposable
    {
        private readonly TextWriter _originalOut;
        private readonly StringWriter _writer;

        public ConsoleCapture()
        {
            _originalOut = Console.Out;
            _writer = new StringWriter();
            Console.SetOut(_writer);
        }

        public string Output => _writer.ToString();

        public void Dispose()
        {
            Console.SetOut(_originalOut);
            _writer.Dispose();
        }
    }
}
