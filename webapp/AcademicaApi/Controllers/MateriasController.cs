using Microsoft.AspNetCore.Mvc;
namespace AcademicaApi.Controllers;
[Route("api/materias")]
public class MateriasController(AcademicaDb db):RegistroController<Materia>(db) { }
