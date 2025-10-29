using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notes.Application;
using Notes.Application.Mapping;
using Notes.Domain.Abstractions;
using Notes.Domain.Services;
using Notes.Infrastructure.Persistence;
using Notes.Infrastructure.Repositories;
using Notes.Infrastructure.Resilience;
using Notes.Web.Components;
using Notes.Web.Mapping;
using Polly;
using Polly.Registry;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(ApplicationAssemblyMarker).Assembly)
);

//var registry = new PolicyRegistry
//{
//    { "Retry", PollyPolicyRegistry.RetryPolicyAsync },
//    { "Timeout", PollyPolicyRegistry.TimeoutPolicyAsync },
//    { "CircuitBreaker", PollyPolicyRegistry.CircuitBreakerPolicyAsync },
//    { "Fallback", PollyPolicyRegistry.FallbackPolicyAsync }
//};

// Register the registry
builder.Services.AddSingleton<IReadOnlyPolicyRegistry<string>>(polly => new PolicyRegistry
{
    { "Retry", PollyPolicyRegistry.RetryPolicyAsync },
    { "Timeout", PollyPolicyRegistry.TimeoutPolicyAsync },
    { "CircuitBreaker", PollyPolicyRegistry.CircuitBreakerPolicyAsync },
    { "Fallback", PollyPolicyRegistry.FallbackPolicyAsync }
});

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddAutoMapper(cfg => { }, typeof(NoteMappingProfile), typeof(NoteApplicationMappingProfile));

builder.Services.AddDbContext<NotesDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sql => sql.MigrationsAssembly("Notes.Infrastructure")
    )
);
builder.Services.AddScoped<INoteRepository, NoteRepository>();
builder.Services.AddScoped<INotesService, NoteService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
