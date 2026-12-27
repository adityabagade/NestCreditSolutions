using Microsoft.EntityFrameworkCore;
using NestCreditSolutions.Application.Common.DependencyInjection;
using NestCreditSolutions.Infrastructure.DependencyInjection;
using NestCreditSolutions.Infrastructure.Persistence.Context;
using NestCreditSolutions.Infrastructure.Persistence.Seed;
using NestCreditSolutions.Web.Components;
using NestCreditSolutions.Web.Middleware;
using System.Security.Cryptography;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register the DbContext with the connection string from appsettings.json.
builder.Services.AddDbContext<NestCreditSolutionsDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Register application and infrastructure services.
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices();

// Required for accessing the current HttpContext from Razor components.
builder.Services.AddHttpContextAccessor();
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});
var app = builder.Build();
app.UseForwardedHeaders();
// Add custom middleware for logging requests and responses,
// and handling application exceptions.
app.UseMiddleware<RequestResponseLoggingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Security headers.
app.Use(async (context, next) =>
{
    // Generate a unique cryptographic nonce for this HTTP request.
    var nonceBytes = RandomNumberGenerator.GetBytes(32);
    var nonce = Convert.ToBase64String(nonceBytes);

    // Make the nonce available to Razor components.
    context.Items["CspNonce"] = nonce;

    // Prevent MIME-type sniffing.
    context.Response.Headers["X-Content-Type-Options"] =
        "nosniff";

    // Prevent the application from being framed by other origins.
    context.Response.Headers["X-Frame-Options"] =
        "SAMEORIGIN";

    // Control how much referrer information is sent.
    context.Response.Headers["Referrer-Policy"] =
        "strict-origin-when-cross-origin";

    // Disable browser access to unnecessary device capabilities.
    context.Response.Headers["Permissions-Policy"] =
        "camera=(), microphone=(), geolocation=()";

    // Content Security Policy.
    context.Response.Headers["Content-Security-Policy"] =
        "default-src 'self'; " +
        "base-uri 'self'; " +
        "form-action 'self'; " +
        "frame-ancestors 'self'; " +
        "object-src 'none'; " +
        $"script-src 'self' 'nonce-{nonce}'; " +
        "style-src 'self'; " +
        "img-src 'self' data:; " +
        "font-src 'self'; " +
        "connect-src 'self' ws: wss:";

    await next();
});

// Seed the database with initial data.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<NestCreditSolutionsDbContext>();

    await DatabaseSeeder.SeedAsync(dbContext);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);

    // The default HSTS value is 30 days.
    // This should be reviewed before production deployment.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();