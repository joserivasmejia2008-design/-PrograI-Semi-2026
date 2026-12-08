using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace AcademicaApi;
public interface IRegistro { int Id { get; set; } }
public class Alumno : IRegistro { public int Id {get;set;} [Required,MaxLength(25)] public string Codigo {get;set;}=""; [Required,MaxLength(100)] public string Nombre {get;set;}=""; public string? Direccion {get;set;} public string? Telefono {get;set;} [EmailAddress] public string? Email {get;set;} }
public class Docente : IRegistro { public int Id {get;set;} [Required,MaxLength(25)] public string Codigo {get;set;}=""; [Required,MaxLength(100)] public string Nombre {get;set;}=""; public string? Direccion {get;set;} public string? Telefono {get;set;} [EmailAddress] public string? Email {get;set;} public string? Escalafon {get;set;} }
public class Materia : IRegistro { public int Id {get;set;} [Range(1,int.MaxValue)] public int Codigo {get;set;} [Required,MaxLength(100)] public string Nombre {get;set;}=""; [Range(1,30)] public int Uv {get;set;} }
public class Periodo : IRegistro { public int Id {get;set;} [Required,MaxLength(40)] public string Nombre {get;set;}=""; public DateTime Fecha {get;set;} }
public class Matricula : IRegistro { public int Id {get;set;} [Range(1,int.MaxValue)] public int AlumnoId {get;set;} [Range(1,int.MaxValue)] public int PeriodoId {get;set;} public DateTime Fecha {get;set;} }
public class AcademicaDb(DbContextOptions<AcademicaDb> options) : DbContext(options)
{
 public DbSet<Alumno> Alumnos => Set<Alumno>(); public DbSet<Docente> Docentes => Set<Docente>(); public DbSet<Materia> Materias => Set<Materia>(); public DbSet<Periodo> Periodos => Set<Periodo>(); public DbSet<Matricula> Matriculas => Set<Matricula>();
 protected override void OnModelCreating(ModelBuilder m)
 {
  m.Entity<Alumno>().HasIndex(x=>x.Codigo).IsUnique();
  m.Entity<Docente>().HasIndex(x=>x.Codigo).IsUnique();
  m.Entity<Materia>().HasIndex(x=>x.Codigo).IsUnique();
  m.Entity<Matricula>().HasIndex(x=>new {x.AlumnoId,x.PeriodoId}).IsUnique();
  m.Entity<Matricula>().HasOne<Alumno>().WithMany().HasForeignKey(x=>x.AlumnoId).OnDelete(DeleteBehavior.Restrict);
  m.Entity<Matricula>().HasOne<Periodo>().WithMany().HasForeignKey(x=>x.PeriodoId).OnDelete(DeleteBehavior.Restrict);
 }
}