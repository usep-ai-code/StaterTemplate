namespace MyApp.Domain.Entities;

public class RoleMenu
{
    public Guid Id { get; set; }
    public string RoleId { get; set; } = string.Empty;
    public Guid MenuId { get; set; }
}
