namespace MyApp.Presentation.Models;

public class UserEditViewModel
{
    public string Id { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool EmailConfirmed { get; set; }
    public string Password { get; set; } = string.Empty;
    public List<string> AvailableRoles { get; set; } = new();
    public List<string> AssignedRoles { get; set; } = new();
}
