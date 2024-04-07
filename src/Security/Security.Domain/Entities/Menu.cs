namespace Security.Domain.Entities;
public class Menu
{
    public AppModule Module { get; private set; }
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string MenuText { get; private set; }
    public string ToolTip { get; private set; }
    public int OrderNo { get; private set; }
    public string? Url { get; private set; }
    public Menu? Parent { get; private set; }
    public string? Icon { get; private set; }
    public string? Color { get; private set; }
    public bool Active { get; private set; }
    public List<Menu>? Children { get; private set; }

    public Menu(
        AppModule module,
        string menuText,
        string toolTip,
        int orderNo,
        string? url,
        Menu? parent,
        string? icon,
        string? color,
        bool active = true
)
    {
        Module = module;
        MenuText = menuText;
        ToolTip = toolTip;
        OrderNo = orderNo;
        Url = url;
        Parent = parent;
        Icon = icon;
        Color = color;
        Active = active;
    }

#pragma warning disable CS8618
    private Menu() { }
}
