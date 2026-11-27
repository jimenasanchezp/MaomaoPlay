using System.Globalization;
using System.Threading.RateLimiting;
using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

// Compatibilidad total de DateTime UTC con TIMESTAMP(0) en PostgreSQL 16+
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<DatabaseProviderState>();
builder.Services.AddSingleton<ServicioCriptografico>();
builder.Services.AddScoped<InterceptorAuditoria>();

// Configuración Multi-SGBD (Hot Swap en vivo entre SQL Server y PostgreSQL)
builder.Services.AddDbContext<MaomaoDbContext>((serviceProvider, options) =>
{
    var providerState = serviceProvider.GetRequiredService<DatabaseProviderState>();
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var auditInterceptor = serviceProvider.GetRequiredService<InterceptorAuditoria>();

    if (providerState.IsPostgres)
    {
        var pgConn = configuration.GetConnectionString("PostgreSQL");
        options.UseNpgsql(pgConn);
    }
    else
    {
        var sqlConn = configuration.GetConnectionString("SqlServer");
        options.UseSqlServer(sqlConn);
    }

    options.AddInterceptors(auditInterceptor);
});

// Duración máxima absoluta de una sesión (un turno). Pasado este tiempo hay que volver a iniciar sesión.
const int HorasMaximasSesion = 12;

// Autenticación con cookie: 15 min de inactividad (con aviso previo en pantalla) + tope absoluto de 12 h
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "MaomaoPlay.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        // En HTTPS la cookie viaja solo cifrada; en desarrollo local por HTTP sigue funcionando.
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/login";
        options.LogoutPath = "/logout";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(15);
        options.SlidingExpiration = true;

        options.Events.OnValidatePrincipal = async context =>
        {
            var iatClaim = context.Principal?.FindFirst("iat_utc")?.Value;
            if (long.TryParse(iatClaim, NumberStyles.Integer, CultureInfo.InvariantCulture, out var iatSegundos))
            {
                var emitida = DateTimeOffset.FromUnixTimeSeconds(iatSegundos);
                if (DateTimeOffset.UtcNow - emitida > TimeSpan.FromHours(HorasMaximasSesion))
                {
                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                }
            }
        };
    });

builder.Services.AddAuthorization();

// Límite de intentos por IP en el login (frena fuerza bruta distribuida entre varios usuarios)
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
        await context.HttpContext.Response.WriteAsync(
            "Demasiados intentos de acceso. Espera un minuto e inténtalo de nuevo.", token);
    };
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Operacion/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

// Cabeceras de seguridad y sin caché para páginas con datos de la sesión
app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers["X-Content-Type-Options"] = "nosniff";
    headers["X-Frame-Options"] = "DENY";
    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";

    context.Response.OnStarting(() =>
    {
        var contentType = context.Response.ContentType ?? string.Empty;
        if (contentType.StartsWith("text/html", StringComparison.OrdinalIgnoreCase))
        {
            context.Response.Headers["Cache-Control"] = "no-store";
        }
        return Task.CompletedTask;
    });

    await next();
});

app.UseStaticFiles();
app.UseRouting();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<MiddlewareRBAC>();

app.MapControllerRoute(
    name: "root",
    pattern: "",
    defaults: new { controller = "Operacion", action = "MapaEstaciones" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Operacion}/{action=Index}/{id?}");

app.Run();
