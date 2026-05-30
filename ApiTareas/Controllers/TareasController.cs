using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiTareas.Data;
using ApiTareas.Models;
using ApiTareas.Dtos;

namespace ApiTareas.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TareasController : ControllerBase
{
    private readonly ApiTareasDbContext _db;

    public TareasController(ApiTareasDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Tarea>>> Get([FromQuery] string? estado, [FromQuery] string? prioridad, [FromQuery] DateTime? fechaInicio, [FromQuery] DateTime? fechaFin)
    {
        // Validar rango de fechas
        if (fechaInicio.HasValue && fechaFin.HasValue && fechaInicio.Value.Date > fechaFin.Value.Date)
            return BadRequest(new { Error = "fechaInicio no puede ser mayor que fechaFin." });

        Estado? estadoEnum = null;
        if (!string.IsNullOrWhiteSpace(estado))
        {
            if (!Enum.TryParse<Estado>(estado, true, out var parsedEstado))
                return BadRequest(new { Error = "Estado no válido." });
            estadoEnum = parsedEstado;
        }

        Prioridad? prioridadEnum = null;
        if (!string.IsNullOrWhiteSpace(prioridad))
        {
            if (!Enum.TryParse<Prioridad>(prioridad, true, out var parsedPrioridad))
                return BadRequest(new { Error = "Prioridad no válida." });
            prioridadEnum = parsedPrioridad;
        }

        var query = _db.Tareas.AsNoTracking().AsQueryable();

        if (estadoEnum.HasValue)
            query = query.Where(t => t.Estado == estadoEnum.Value);

        if (prioridadEnum.HasValue)
            query = query.Where(t => t.Prioridad == prioridadEnum.Value);

        if (fechaInicio.HasValue)
            query = query.Where(t => t.FechaVencimiento.Date >= fechaInicio.Value.Date);

        if (fechaFin.HasValue)
            query = query.Where(t => t.FechaVencimiento.Date <= fechaFin.Value.Date);

        var tareas = await query.ToListAsync();
        return Ok(tareas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Tarea>> Get(int id)
    {
        var tarea = await _db.Tareas.FindAsync(id);
        if (tarea == null) return NotFound();
        return Ok(tarea);
    }

    [HttpPost]
    public async Task<ActionResult<Tarea>> Post([FromBody] TareaCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (dto.FechaVencimiento.Date < DateTime.UtcNow.Date)
            return BadRequest(new { Error = "La fecha de vencimiento no puede ser menor a la fecha actual." });

        var tarea = new Tarea
        {
            Titulo = dto.Titulo,
            Descripcion = dto.Descripcion,
            Estado = dto.Estado,
            Prioridad = dto.Prioridad,
            FechaCreacion = DateTime.UtcNow,
            FechaVencimiento = dto.FechaVencimiento
        };

        _db.Tareas.Add(tarea);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = tarea.Id }, tarea);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] TareaUpdateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (dto.FechaVencimiento.Date < DateTime.UtcNow.Date)
            return BadRequest(new { Error = "La fecha de vencimiento no puede ser menor a la fecha actual." });

        var tarea = await _db.Tareas.FindAsync(id);
        if (tarea == null) return NotFound();

        tarea.Titulo = dto.Titulo;
        tarea.Descripcion = dto.Descripcion;
        tarea.Estado = dto.Estado;
        tarea.Prioridad = dto.Prioridad;
        tarea.FechaVencimiento = dto.FechaVencimiento;

        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var tarea = await _db.Tareas.FindAsync(id);
        if (tarea == null) return NotFound();

        _db.Tareas.Remove(tarea);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
