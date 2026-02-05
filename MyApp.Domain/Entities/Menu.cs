using MyApp.Domain.ValueObjects;

namespace MyApp.Domain.Entities;

public class Menu
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Url { get; set; }
    public MenuPermission Permission { get; set; } = new("menu.view");
    public int SortOrder { get; set; }
    public bool IsEnabled { get; set; } = true;
}
