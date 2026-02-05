namespace MyApp.Application.DTOs;

public sealed record MenuDto(
    Guid Id,
    string Name,
    string? Url,
    string Permission,
    int SortOrder,
    bool IsEnabled);
