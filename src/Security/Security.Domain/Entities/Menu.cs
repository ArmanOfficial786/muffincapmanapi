namespace Security.Domain.Entities;
public class Menu
{
    public Menu(
        Module module,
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
        Id = Guid.NewGuid();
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

    public Module Module { get; set; }
    public Guid Id { get; set; }
    public string MenuText { get; set; }
    public string ToolTip { get; set; }
    public int OrderNo { get; set; }
    public string? Url { get; set; }
    public Menu? Parent { get; set; }
    public string? Icon { get; set; }
    public string? Color { get; set; }
    public bool Active { get; set; } = true;
    public List<Menu>? Children { get; set; }
}
