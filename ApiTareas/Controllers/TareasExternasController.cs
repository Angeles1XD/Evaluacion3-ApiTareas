using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using ApiTareas.Dtos;

namespace ApiTareas.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TareasExternasController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;

    public TareasExternasController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TareaExternaDto>>> Get()
    {
        var client = _httpClientFactory.CreateClient("TodosApi");

        try
        {
            var todos = await client.GetFromJsonAsync<List<JsonPlaceholderTodoDto>>("todos");
            if (todos == null)
                return StatusCode(502, new { Error = "La API externa devolvió una respuesta inválida." });

            var resultado = todos.Select(todo => new TareaExternaDto
            {
                ExternalId = todo.Id,
                Titulo = todo.Title,
                Completado = todo.Completed
            }).ToList();

            return Ok(resultado);
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new { Error = "No se pudo conectar a la API externa." });
        }
        catch (TaskCanceledException)
        {
            return StatusCode(503, new { Error = "La solicitud a la API externa se agotó." });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TareaExternaDto>> Get(int id)
    {
        var client = _httpClientFactory.CreateClient("TodosApi");

        try
        {
            var response = await client.GetAsync($"todos/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return NotFound();

            response.EnsureSuccessStatusCode();

            var todo = await response.Content.ReadFromJsonAsync<JsonPlaceholderTodoDto>();
            if (todo == null)
                return StatusCode(502, new { Error = "La API externa devolvió una respuesta inválida." });

            return Ok(new TareaExternaDto
            {
                ExternalId = todo.Id,
                Titulo = todo.Title,
                Completado = todo.Completed
            });
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new { Error = "No se pudo conectar a la API externa." });
        }
        catch (TaskCanceledException)
        {
            return StatusCode(503, new { Error = "La solicitud a la API externa se agotó." });
        }
    }

    private sealed class JsonPlaceholderTodoDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = null!;
        public bool Completed { get; set; }
    }
}
