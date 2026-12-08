using Microsoft.AspNetCore.Mvc;
namespace AcademicaApi.Controllers;
[Route("api/periodos")]
public class PeriodosController(AcademicaDb db):RegistroController<Periodo>(db) { }
