namespace Dp4CompositeMenu;

public sealed class ActionMenuItem : IMenuItem
{
    private readonly Action _action;

    public ActionMenuItem(string title, Action action)
    {
        Title = string.IsNullOrWhiteSpace(title) ? "(untitled)" : title.Trim();
        _action = action ?? throw new ArgumentNullException(nameof(action));
    }

    public string Title { get; }

    public void Execute()
    {
        _action();
    }

    public void Zobraz(int indentLevel)
    {
        MenuRenderHelpers.WriteIndentedLine(indentLevel, Title);
    }
}
