using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using MyApp.Presentation.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new AuthorizeFilter(policy));
}).AddRazorRuntimeCompilation();

builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, MenuAuthorizationPolicyProvider>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var infrastructureAssembly = Assembly.Load("MyApp.Infrastructure");
var registrationType = infrastructureAssembly.GetType("MyApp.Infrastructure.DependencyInjection");
var registrationMethod = registrationType?.GetMethod("AddInfrastructure", new[] { typeof(IServiceCollection), typeof(IConfiguration) });
registrationMethod?.Invoke(null, new object[] { builder.Services, builder.Configuration });

var app = builder.Build();

var seederType = infrastructureAssembly.GetType("MyApp.Infrastructure.Seed.DbSeeder");
var seedMethod = seederType?.GetMethod("SeedAsync");
if (seedMethod is not null)
{
    await (Task)seedMethod.Invoke(null, new object[] { app.Services })!;
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
