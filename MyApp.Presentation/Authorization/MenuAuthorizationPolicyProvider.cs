using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Application.Interfaces;

namespace MyApp.Presentation.Authorization;

public class MenuAuthorizationPolicyProvider : DefaultAuthorizationPolicyProvider
{
    private readonly IServiceScopeFactory _scopeFactory;

    public MenuAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options, IServiceScopeFactory scopeFactory)
        : base(options)
    {
        _scopeFactory = scopeFactory;
    }

    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        var policy = await base.GetPolicyAsync(policyName);
        if (policy is not null)
        {
            return policy;
        }

        using var scope = _scopeFactory.CreateScope();
        var menuService = scope.ServiceProvider.GetRequiredService<IMenuService>();
        var menus = await menuService.GetAllAsync();
        if (menus.Any(menu => string.Equals(menu.Permission, policyName, StringComparison.OrdinalIgnoreCase)))
        {
            var builder = new AuthorizationPolicyBuilder();
            builder.RequireAuthenticatedUser();
            builder.RequireClaim("Permission", policyName);
            return builder.Build();
        }

        return null;
    }
}
