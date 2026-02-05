namespace MyApp.Domain.ValueObjects;

public sealed record MenuPermission(string Value)
{
    public override string ToString() => Value;
}
