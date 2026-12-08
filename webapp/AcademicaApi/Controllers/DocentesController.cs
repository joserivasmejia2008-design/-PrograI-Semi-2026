using Microsoft.AspNetCore.Mvc;
namespace AcademicaApi.Controllers;
[Route("api/docentes")]
public class DocentesController(AcademicaDb db):RegistroController<Docente>(db) { }
