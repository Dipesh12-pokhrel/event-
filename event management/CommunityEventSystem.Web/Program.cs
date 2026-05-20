using CommunityEventSystem.Application.Interfaces;
using CommunityEventSystem.Application.Services;
using CommunityEventSystem.Infrastructure.Identity;
using CommunityEventSystem.Infrastructure.Persistence;
using CommunityEventSystem.Infrastructure.Repositories;
using CommunityEventSystem.Web.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = MudBlazor.Defaults.Classes.Position.BottomRight;
    config.SnackbarConfiguration.HideTransitionDuration = 100;
    config.SnackbarConfiguration.ShowTransitionDuration = 100;
    config.SnackbarConfiguration.VisibleStateDuration = 4000;
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString, sql =>
    {
        sql.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null);
        sql.CommandTimeout(60);
    }));

builder.Services.AddSingleton<DatabaseHealthState>();
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ApplicationDbContext>("database");

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 8;
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();

builder.Services.AddAuthorizationCore();

builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IVenueService, VenueService>();
builder.Services.AddScoped<IActivityService, ActivityService>();
builder.Services.AddScoped<IParticipantService, ParticipantService>();
builder.Services.AddScoped<IRegistrationService, RegistrationService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddScoped<CommunityEventSystem.Domain.Repositories.IEventRepository, EventRepository>();
builder.Services.AddScoped<CommunityEventSystem.Domain.Repositories.IVenueRepository, VenueRepository>();
builder.Services.AddScoped<CommunityEventSystem.Domain.Repositories.IActivityRepository, ActivityRepository>();
builder.Services.AddScoped<CommunityEventSystem.Domain.Repositories.IParticipantRepository, ParticipantRepository>();
builder.Services.AddScoped<CommunityEventSystem.Domain.Repositories.IRegistrationRepository, RegistrationRepository>();
builder.Services.AddScoped<CommunityEventSystem.Domain.Repositories.IDashboardRepository, DashboardRepository>();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IdentityAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<IdentityAuthenticationStateProvider>());

var app = builder.Build();

await DatabaseBootstrap.InitializeAsync(app);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapGet("/api/db-status", (DatabaseHealthState health) => Results.Json(new { health.IsReady, health.Message }));

app.MapRazorComponents<CommunityEventSystem.Web.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();
