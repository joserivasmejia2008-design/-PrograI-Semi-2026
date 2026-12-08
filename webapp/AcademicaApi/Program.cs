using AcademicaApi;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AcademicaDb>(o=>o.UseSqlServer(builder.Configuration.GetConnectionString("Academica") ?? throw new InvalidOperationException("Falta la conexión Academica")));
var app = builder.Build();
using(var scope=app.Services.CreateScope()) { await scope.ServiceProvider.GetRequiredService<AcademicaDb>().Database.EnsureCreatedAsync(); }
app.MapGet("/",()=>new { nombre="API Académica", modulos=new[]{"alumnos","docentes","materias","periodos","matriculas"} });
Crud<Alumno>("alumnos"); Crud<Docente>("docentes"); Crud<Materia>("materias"); Crud<Periodo>("periodos"); Crud<Matricula>("matriculas");
app.Run();
void Crud<T>(string nombre) where T:class,IRegistro
{
 var g=app.MapGroup("/api/"+nombre);
 g.MapGet("/",async (AcademicaDb db,int? pagina,int? cantidad)=>await db.Set<T>().AsNoTracking().OrderBy(x=>x.Id).Skip((Math.Clamp(pagina??1,1,100000)-1)*Math.Clamp(cantidad??50,1,100)).Take(Math.Clamp(cantidad??50,1,100)).ToListAsync());
 g.MapGet("/{id:int}",async (int id,AcademicaDb db)=> { var x=await db.Set<T>().FindAsync(id); return x is null?Results.NotFound():Results.Ok(x); });
 g.MapPost("/",async (T x,AcademicaDb db)=> { var error=Validar(x); if(error!=null)return error; x.Id=0; db.Add(x); try{await db.SaveChangesAsync();return Results.Created("/api/"+nombre+"/"+x.Id,x);}catch(DbUpdateException){return Results.Conflict("Verifique códigos y relaciones.");} });
 g.MapPut("/{id:int}",async (int id,T x,AcademicaDb db)=> { var error=Validar(x);if(error!=null)return error;var actual=await db.Set<T>().FindAsync(id);if(actual is null)return Results.NotFound();x.Id=id;db.Entry(actual).CurrentValues.SetValues(x);try{await db.SaveChangesAsync();return Results.NoContent();}catch(DbUpdateException){return Results.Conflict("Verifique códigos y relaciones.");} });
 g.MapDelete("/{id:int}",async (int id,AcademicaDb db)=> {var x=await db.Set<T>().FindAsync(id);if(x is null)return Results.NotFound();db.Remove(x);try{await db.SaveChangesAsync();return Results.NoContent();}catch(DbUpdateException){return Results.Conflict("El registro tiene relaciones activas.");} });
}
static IResult? Validar<T>(T x) where T:class { var errores=new List<ValidationResult>();return Validator.TryValidateObject(x,new ValidationContext(x),errores,true)?null:Results.BadRequest(errores.Select(e=>e.ErrorMessage)); }
