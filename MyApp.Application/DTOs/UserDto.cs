namespace MyApp.Application.DTOs;

public sealed record UserDto(string Id, string UserName, string Email, bool EmailConfirmed);
