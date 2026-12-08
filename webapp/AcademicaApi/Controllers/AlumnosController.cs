using Microsoft.AspNetCore.Mvc;
namespace AcademicaApi.Controllers;
[Route("api/alumnos")]
public class AlumnosController(AcademicaDb db):RegistroController<Alumno>(db) { }
