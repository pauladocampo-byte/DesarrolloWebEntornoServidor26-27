using CineMontecasteloMvc.Data;
using CineMontecasteloMvc.Managers;
using CineMontecasteloMvc.Managers.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using CineMontecasteloMvc.Models;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// DbContext
builder.Services.AddDbContext<CineContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Managers
builder.Services.AddScoped<IPeliculaManager, PeliculaManager>();
builder.Services.AddScoped<IUsuarioManager, UsuarioManager>();
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

// Auth cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
    });

// Session (para cesta)
builder.Services.AddSession();

var app = builder.Build();

// Al arrancar, preparamos la BD y las cuentas de prueba.
// CreateScope nos permite usar el contexto fuera de una petición web.
// Al terminar el using, se liberan el contexto y los demás servicios del scope.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CineContext>();

    // Aplica las migraciones pendientes; si la BD no existe, intenta crearla.
    // No genera migraciones: esas las creamos antes con dotnet ef migrations add.
    db.Database.Migrate();

    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();

    // Cada tupla lleva el nombre, la contraseña y el rol. Son cuentas solo para clase.
    foreach (var (name, password, role) in new[] { ("admin", "admin123", "Admin"), ("usuario", "usuario123", "Usuario") })
    {
        var user = db.Usuarios.SingleOrDefault(u => u.NombreUsuario == name);

        // Si ya existe, la dejamos como está: no cambiamos su contraseña ni su rol.
        if (user == null)
        {
            user = new Usuario { NombreUsuario = name, Rol = role };

            // Guardamos el hash, nunca la contraseña en texto plano.
            user.PasswordHash = hasher.HashPassword(user, password);

            db.Usuarios.Add(user);
        }
    }

    // Add prepara las altas; SaveChanges las guarda en la BD.
    db.SaveChanges();
}

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
