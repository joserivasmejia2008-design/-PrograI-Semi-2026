using AcademicaApi;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AcademicaDb>(o=>o.UseSqlServer(builder.Configuration.GetConnectionString("Academica") ?? throw new InvalidOperationException("Falta la conexión Academica")));
builder.Services.AddControllers();
var app = builder.Build();
using(var scope=app.Services.CreateScope()) { await scope.ServiceProvider.GetRequiredService<AcademicaDb>().Database.EnsureCreatedAsync(); }
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapGet("/api",()=>new { nombre="API Académica", modulos=new[]{"alumnos","docentes","materias","periodos","matriculas"} });
app.MapControllers();
app.Run();
