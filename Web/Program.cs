using Web.Components;
using Web.Authentication;
using MudBlazor.Services;
using Infrastructure.DependencyInjection;

using Core.Application.Services;
using Core.Application.Abstractions;
using Infrastructure;
using Infrastructure.Identity;
using Application.Interfaces;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Data;
using Core.Domain.Entities;
using Core.Application;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
       .AddInteractiveServerComponents();
    builder.Services.AddMudServices();

    // 1. Required because UserContext uses IHttpContextAccessor in its constructor
builder.Services.AddHttpContextAccessor(); 

// 2. Register your UserContext service
builder.Services.AddScoped<IUserContext, UserContext>();

    // ===== Infrastructure Layer =====

// Add Entity Framework Core with SQL Server - using the same instance for both Identity and general use
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PAccountantMSSQLConnection")));

// Add Identity
builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
    
    // User settings
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Add Blazor authentication state provider
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

// Configure cookie settings
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.LogoutPath = "/logout";
    options.AccessDeniedPath = "/access-denied";
});

// Register in-memory store (singleton for application lifetime)
builder.Services.AddSingleton<IStore, InMemoryStore>();

    // Register Unit of Work pattern
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

   // Register application services
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IFinancialReportService, FinancialReportService>();
builder.Services.AddScoped<IBudgetService, BudgetService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IAssetService, AssetService>();
builder.Services.AddScoped<ILiabilityService, LiabilityService>();
builder.Services.AddScoped<ILoanService, LoanService>();
builder.Services.AddScoped<IUserService, UserService>();

    // Register all infrastructure services
builder.Services.AddInfrastructureServices(builder.Configuration);

// Keep legacy service for backward compatibility during migration
builder.Services.AddSingleton<LedgerService>();

// Add HttpClient for API calls
builder.Services.AddHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

// Add Identity middleware
app.UseAuthentication();
app.UseAuthorization();

// Add minimal API for login (to avoid "Headers are read-only" error in Blazor)
app.MapPost("/api/login", async (
    [FromBody] LoginRequest request,
    SignInManager<User> signInManager) =>
{
    if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
    {
        return Results.BadRequest(new { message = "Email and password are required" });
    }

    var result = await signInManager.PasswordSignInAsync(
        request.Email, 
        request.Password, 
        request.RememberMe, 
        lockoutOnFailure: false);

    if (result.Succeeded)
    {
        return Results.Ok(new { message = "Login successful" });
    }
    else if (result.IsLockedOut)
    {
        return Results.BadRequest(new { message = "User account is locked out" });
    }
    else if (result.IsNotAllowed)
    {
        return Results.BadRequest(new { message = "Login is not allowed. Please confirm your email." });
    }
    else
    {
        return Results.BadRequest(new { message = "Invalid login attempt" });
    }
});

// Add minimal API for logout
app.MapPost("/api/logout", async (
    SignInManager<User> signInManager,
    HttpContext context) =>
{
    await signInManager.SignOutAsync();
    return Results.Ok(new { message = "Logout successful" });
});

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

public record LoginRequest(string Email, string Password, bool RememberMe);
