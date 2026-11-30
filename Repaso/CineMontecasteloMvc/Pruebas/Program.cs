using System.ComponentModel.DataAnnotations;
using System.Reflection;
using CineMontecasteloMvc.Controllers;
using CineMontecasteloMvc.Data;
using CineMontecasteloMvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

static void Check(bool ok, string name) { if (!ok) throw new Exception("FALLO: " + name); Console.WriteLine("OK: " + name); }
var user = new Usuario { NombreUsuario = "prueba", Rol = "Usuario" };
var hasher = new PasswordHasher<Usuario>();
user.PasswordHash = hasher.HashPassword(user, "clave-demo");
Check(hasher.VerifyHashedPassword(user, user.PasswordHash, "clave-demo") != PasswordVerificationResult.Failed, "hasher acepta clave correcta");
Check(hasher.VerifyHashedPassword(user, user.PasswordHash, "incorrecta") == PasswordVerificationResult.Failed, "hasher rechaza clave errónea");
Check(new EntradaGeneral { PrecioBase = 12m }.CalcularPrecio() == 12m && new EntradaReducida { PrecioBase = 12m }.CalcularPrecio() == 9m, "cálculo polimórfico");
var invalid = new Pelicula { Titulo = "", Anio = 2020, Duracion = 90, Genero = "Drama", Precio = 8m };
Check(Validator.TryValidateObject(invalid, new ValidationContext(invalid), new List<ValidationResult>(), true) == false, "DataAnnotations requerido");
var options = new DbContextOptionsBuilder<CineContext>().UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=CineMontecastelo_2026_2027;Trusted_Connection=True;TrustServerCertificate=True").Options;
using var db = new CineContext(options);
var entrada = db.Model.FindEntityType(typeof(Entrada))!;
Check(entrada.FindProperty("TipoEntrada") != null && entrada.GetDerivedTypes().Count() == 2, "modelo EF TPH y dos subtipos");
Check(db.Model.FindEntityType(typeof(Reserva))!.GetForeignKeys().Any(f => f.PrincipalEntityType.ClrType == typeof(Usuario)), "FK Reserva-Usuario");
Check(db.Model.FindEntityType(typeof(DetalleReserva))!.GetForeignKeys().Any(f => f.PrincipalEntityType.ClrType == typeof(Reserva)), "FK Detalle-Reserva");
Check(db.Model.FindEntityType(typeof(DetalleReserva))!.GetForeignKeys().Any(f => f.PrincipalEntityType.ClrType == typeof(Entrada)), "FK Detalle-Entrada");
foreach (var action in typeof(PeliculasController).GetMethods().Where(m => m.DeclaringType == typeof(PeliculasController) && m.Name is "Index" or "Create" or "Edit" or "Delete"))
    Check(action.GetCustomAttribute<AuthorizeAttribute>()?.Roles == "Admin", $"{action.Name} protege con Admin");
Check(typeof(CestaController).GetMethod("Confirmar")!.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>() != null, "confirmación requiere antiforgery");
Check(typeof(CestaController).GetMethod("MisReservas")!.GetCustomAttribute<AuthorizeAttribute>() != null, "historial requiere autenticación");
var migration = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Migrations", "20261118101930_Inicial2026.cs"));
foreach (var table in new[] { "Entradas", "Reservas", "DetallesReserva" }) Check(migration.Contains($"name: \"{table}\""), $"migración crea {table}");
Console.WriteLine("Todas las comprobaciones finalizaron.");
