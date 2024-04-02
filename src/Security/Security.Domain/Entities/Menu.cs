namespace Security.Domain.Entities;
public class Menu(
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
    public AppModule Module { get; set; } = module;
    public Guid Id { get; set; } = Guid.NewGuid();
    public string MenuText { get; set; } = menuText;
    public string ToolTip { get; set; } = toolTip;
    public int OrderNo { get; set; } = orderNo;
    public string? Url { get; set; } = url;
    public Menu? Parent { get; set; } = parent;
    public string? Icon { get; set; } = icon;
    public string? Color { get; set; } = color;
    public bool Active { get; set; } = active;
    public List<Menu>? Children { get; set; }
}
