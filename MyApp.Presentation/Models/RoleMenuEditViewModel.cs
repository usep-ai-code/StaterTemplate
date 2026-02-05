using MyApp.Application.DTOs;

namespace MyApp.Presentation.Models;

public class RoleMenuEditViewModel
{
    public string RoleId { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public List<MenuAssignmentDto> Assignments { get; set; } = new();
}
