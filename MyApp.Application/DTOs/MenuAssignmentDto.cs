namespace MyApp.Application.DTOs;

public sealed record MenuAssignmentDto(Guid MenuId, string Name, string Permission, bool Assigned);
