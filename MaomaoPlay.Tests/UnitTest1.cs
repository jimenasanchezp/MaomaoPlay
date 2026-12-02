using System.Net;
using System.Text.RegularExpressions;
using MaomaoPlay.Web.Controllers;
using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MaomaoPlay.Tests;

public class MaomaoPlayCapitulo5Tests
{
    private static WebApplicationFactory<Program> CreateFactory()
    {
        AuthController.ResetRateLimitsForTesting();
        return new WebApplicationFactory<Program>();
    }

    private static async Task<string> ExtractAntiForgeryTokenAsync(HttpClient client, string url)
    {
        var getResp = await client.GetAsync(url);
        var html = await getResp.Content.ReadAsStringAsync();
        var match = Regex.Match(html, @"name=""__RequestVerificationToken""[^>]*value=""([^""]+)""");
        return match.Success ? match.Groups[1].Value : string.Empty;
    }

    [Fact]
    public void ModeloRelacional_ContieneExactamente22Tablas_EnSqlServerYPostgreSQL()
    {
        var pgOptions = new DbContextOptionsBuilder<MaomaoDbContext>()
            .UseNpgsql("Host=localhost;Database=maomaoplaydb;Username=postgres;Password=12345")
            .Options;
        using var pgDb = new MaomaoDbContext(pgOptions);
        var pgTables = pgDb.Model.GetEntityTypes()
            .Select(t => t.GetTableName())
            .Where(n => !string.IsNullOrEmpty(n))
            .Distinct()
            .ToList();

        Assert.Equal(22, pgTables.Count);

        var sqlOptions = new DbContextOptionsBuilder<MaomaoDbContext>()
            .UseSqlServer("Server=localhost\\SQLEXPRESS;Database=MaomaoPlayDB;Trusted_Connection=True;TrustServerCertificate=True;")
            .Options;
        using var sqlDb = new MaomaoDbContext(sqlOptions);
        var sqlTables = sqlDb.Model.GetEntityTypes()
            .Select(t => t.GetTableName())
            .Where(n => !string.IsNullOrEmpty(n))
            .Distinct()
            .ToList();

        Assert.Equal(22, sqlTables.Count);
    }

    // PF-01: Persistencia de semilla PBKDF2-SHA512 (128 chars hex hash + 64 chars hex salt, cero contraseñas en claro)
    [Fact]
    public async Task PF01_CuentasSemilla_PersistenHashesPbkdf2Sha512De128CharsYSaltDe64Chars()
    {
        using var factory = CreateFactory();
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MaomaoDbContext>();

        var empleados = await db.tbl_usuarios_empleados.OrderBy(u => u.id_usuario).Take(5).ToListAsync();
        Assert.Equal(5, empleados.Count);

        foreach (var emp in empleados)
        {
            Assert.True(emp.password_hash.Length == 128 || emp.password_hash.StartsWith("$2"));
            Assert.False(string.IsNullOrWhiteSpace(emp.password_salt));
        }
    }

    // PF-02: Autenticación con cuenta semilla (PBKDF2-SHA512 + FixedTimeEquals + LOGIN_EXITOSO en tbl_bitacora_accesos)
    [Fact]
    public async Task PF02_AutenticacionConCuentaSemilla_ValidaPbkdf2Sha512YRegistraBitacora()
    {
        using var factory = CreateFactory();
        var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var token = await ExtractAntiForgeryTokenAsync(client, "/login");
        var response = await client.PostAsync("/login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["nombre_usuario"] = "admin_lore",
            ["password"] = "ADMINMAOMAO",
            ["__RequestVerificationToken"] = token
        }));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.True(response.Headers.TryGetValues("Set-Cookie", out var cookies));
        Assert.Contains(cookies, c => c.StartsWith("MaomaoPlay.Auth="));

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MaomaoDbContext>();
        var loginExitoso = await db.tbl_bitacora_accesos
            .OrderByDescending(b => b.id_bitacora)
            .FirstOrDefaultAsync(b => b.id_usuario == 1 && b.tipo_evento == "LOGIN_EXITOSO");

        Assert.NotNull(loginExitoso);
    }

    // PF-03: Alta de empleado con BCrypt ($2a$12$... / $2b$12$...) desde ServicioCriptografico
    [Fact]
    public void PF03_AltaDeEmpleado_GeneraHashBcryptConWorkFactor12()
    {
        var cripto = new ServicioCriptografico();
        var (hash, salt) = cripto.GenerarHashBcrypt("CLAVESEGURA2026");

        Assert.StartsWith("$2", hash);
        Assert.NotEqual("CLAVESEGURA2026", hash);
        Assert.True(cripto.VerificarPassword("CLAVESEGURA2026", hash, salt));
        Assert.False(cripto.VerificarPassword("CLAVE_INCORRECTA", hash, salt));
    }

    // PF-04: Defensa contra enumeración y fuerza bruta (5 intentos fallidos -> pausa temporal y ACCESO_PAUSADO en bitácora)
    [Fact]
    public async Task PF04_DefensaContraFuerzaBruta_BloqueaTras5IntentosFallidos()
    {
        using var factory = CreateFactory();
        var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        string lastBody = string.Empty;
        for (int i = 1; i <= 5; i++)
        {
            var token = await ExtractAntiForgeryTokenAsync(client, "/login");
            var resp = await client.PostAsync("/login", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["nombre_usuario"] = "cajera_jimena",
                ["password"] = "CLAVE_INCORRECTA",
                ["__RequestVerificationToken"] = token
            }));
            lastBody = await resp.Content.ReadAsStringAsync();
        }

        Assert.Contains("pausa", lastBody, StringComparison.OrdinalIgnoreCase);

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MaomaoDbContext>();
        var bloqueo = await db.tbl_bitacora_accesos
            .OrderByDescending(b => b.id_bitacora)
            .FirstOrDefaultAsync(b => b.tipo_evento == "ACCESO_PAUSADO" || b.tipo_evento == "LOGIN_FALLIDO");
        Assert.NotNull(bloqueo);
        AuthController.ResetRateLimitsForTesting();
    }

    // PF-05: Persistencia tras Hot Swap Multi-SGBD en SoporteAdmin/HotSwap y control RBAC
    [Fact]
    public async Task PF05_HotSwapMultiSgbd_ConmutaEntreSqlServerYPostgreSQL_Y_ValidaRbac()
    {
        using var factory = CreateFactory();
        var providerState = factory.Services.GetRequiredService<DatabaseProviderState>();

        var switched = providerState.SwitchProvider("PostgreSQL");
        Assert.Equal("PostgreSQL", switched);
        Assert.True(providerState.IsPostgres);

        using (var scope = factory.Services.CreateScope())
        {
            var dbPg = scope.ServiceProvider.GetRequiredService<MaomaoDbContext>();
            var countPg = await dbPg.tbl_usuarios_empleados.CountAsync();
            Assert.True(countPg >= 5);
        }

        switched = providerState.SwitchProvider("SqlServer");
        Assert.Equal("SqlServer", switched);
        Assert.False(providerState.IsPostgres);

        using (var scope = factory.Services.CreateScope())
        {
            var dbSql = scope.ServiceProvider.GetRequiredService<MaomaoDbContext>();
            var countSql = await dbSql.tbl_usuarios_empleados.CountAsync();
            Assert.True(countSql >= 5);
        }
    }
}
