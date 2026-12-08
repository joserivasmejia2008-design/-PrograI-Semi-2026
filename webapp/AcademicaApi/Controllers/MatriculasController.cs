using Microsoft.AspNetCore.Mvc;
namespace AcademicaApi.Controllers;
[Route("api/matriculas")]
public class MatriculasController(AcademicaDb db):RegistroController<Matricula>(db) { }
