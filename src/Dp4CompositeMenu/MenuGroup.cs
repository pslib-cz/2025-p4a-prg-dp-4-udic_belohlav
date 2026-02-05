namespace Dp4CompositeMenu;

public sealed class MenuGroup : IMenuItem
{
    private readonly List<IMenuItem> _items = new();

    public MenuGroup(string title)
    {
        Title = string.IsNullOrWhiteSpace(title) ? "(untitled)" : title.Trim();
    }

    public string Title { get; }

    public void Add(IMenuItem item)
    {
        if (item is null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        _items.Add(item);
    }

    public void Zobraz()
    {
        Zobraz(0);
    }

    public void Zobraz(int indentLevel)
    {
        MenuRenderHelpers.WriteIndentedLine(indentLevel, Title);

        foreach (var item in _items)
        {
            item.Zobraz(indentLevel + 1);
        }
    }
}
