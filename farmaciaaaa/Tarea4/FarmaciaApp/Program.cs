using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDb>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o => o.Events.OnRedirectToLogin = c => { c.Response.StatusCode = 401; return Task.CompletedTask; });
builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDb>().Database.EnsureCreated();

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

string? Validar(MedicamentoDto p)
{
    if (string.IsNullOrWhiteSpace(p.Nombre)) return "El nombre es obligatorio";
    if (p.Nombre.Length > 50) return "El nombre no puede superar 50 caracteres";
    if (p.Precio <= 0 || p.Precio > 999999) return "El precio debe estar entre 0.01 y 999999";
    if (p.Cantidad < 0 || p.Cantidad > 1000) return "La cantidad debe estar entre 0 y 1000";
    return null;
}

app.MapPost("/api/login", async (HttpContext ctx, LoginDto dto) =>
{
    if (dto.Usuario == "admin" && dto.Clave == "Admin123*")
    {
        var id = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, dto.Usuario) },
            CookieAuthenticationDefaults.AuthenticationScheme);
        await ctx.SignInAsync(new ClaimsPrincipal(id));
        return Results.Ok();
    }
    return Results.Text("Usuario o contraseña incorrectos", statusCode: 401);
});

app.MapPost("/api/logout", async (HttpContext ctx) => { await ctx.SignOutAsync(); return Results.Ok(); });

app.MapGet("/api/medicamentos", async (AppDb db) =>
    await db.Medicamentos.AsNoTracking().OrderBy(p => p.Id).ToListAsync()).RequireAuthorization();

app.MapPost("/api/medicamentos", async (MedicamentoDto p, AppDb db) =>
{
    var err = Validar(p);
    if (err != null) return Results.BadRequest(err);
    db.Medicamentos.Add(new Medicamento { Nombre = p.Nombre!.Trim(), Precio = p.Precio, Cantidad = p.Cantidad });
    await db.SaveChangesAsync();
    return Results.Ok();
}).RequireAuthorization();

app.MapPut("/api/medicamentos/{id:int}", async (int id, MedicamentoDto p, AppDb db) =>
{
    var err = Validar(p);
    if (err != null) return Results.BadRequest(err);
    var med = await db.Medicamentos.FindAsync(id);
    if (med == null) return Results.NotFound("No existe");
    med.Nombre = p.Nombre!.Trim(); med.Precio = p.Precio; med.Cantidad = p.Cantidad;
    await db.SaveChangesAsync();
    return Results.Ok();
}).RequireAuthorization();

app.MapDelete("/api/medicamentos/{id:int}", async (int id, AppDb db) =>
{
    var med = await db.Medicamentos.FindAsync(id);
    if (med == null) return Results.NotFound("No existe");
    db.Medicamentos.Remove(med);
    await db.SaveChangesAsync();
    return Results.Ok();
}).RequireAuthorization();

app.Run();

class Medicamento
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    [Precision(18, 2)]
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }
}

class AppDb : DbContext
{
    public AppDb(DbContextOptions<AppDb> o) : base(o) { }
    public DbSet<Medicamento> Medicamentos => Set<Medicamento>();
}

record MedicamentoDto(string? Nombre, decimal Precio, int Cantidad);
record LoginDto(string? Usuario, string? Clave);
