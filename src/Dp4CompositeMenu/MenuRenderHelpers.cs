namespace Dp4CompositeMenu;

public static class MenuRenderHelpers
{
    public const int IndentSize = 2;

    public static void WriteIndentedLine(int indentLevel, string text)
    {
        var indent = new string(' ', indentLevel * IndentSize);
        Console.WriteLine($"{indent}- {text}");
    }
}
