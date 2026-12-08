using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace AcademicaApi.Controllers;
[ApiController]
public abstract class RegistroController<T>(AcademicaDb db):ControllerBase where T:class,IRegistro
{
 [HttpGet] public async Task<ActionResult<List<T>>> Listar(int pagina=1,int cantidad=50) => await db.Set<T>().AsNoTracking().OrderBy(x=>x.Id).Skip((Math.Clamp(pagina,1,100000)-1)*Math.Clamp(cantidad,1,100)).Take(Math.Clamp(cantidad,1,100)).ToListAsync();
 [HttpGet("{id:int}")] public async Task<ActionResult<T>> Consultar(int id){var x=await db.Set<T>().FindAsync(id);if(x is null)return NotFound();return x;}
 [HttpPost] public async Task<IActionResult> Crear(T x){x.Id=0;db.Add(x);try{await db.SaveChangesAsync();return Created(Request.Path.ToString().TrimEnd('/')+"/"+x.Id,x);}catch(DbUpdateException){return Conflict("Verifique códigos y relaciones.");}}
 [HttpPut("{id:int}")] public async Task<IActionResult> Modificar(int id,T x){var a=await db.Set<T>().FindAsync(id);if(a is null)return NotFound();x.Id=id;db.Entry(a).CurrentValues.SetValues(x);try{await db.SaveChangesAsync();return NoContent();}catch(DbUpdateException){return Conflict("Verifique códigos y relaciones.");}}
 [HttpDelete("{id:int}")] public async Task<IActionResult> Eliminar(int id){var x=await db.Set<T>().FindAsync(id);if(x is null)return NotFound();db.Remove(x);try{await db.SaveChangesAsync();return NoContent();}catch(DbUpdateException){return Conflict("El registro tiene relaciones activas.");}}
}
