using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ApiTareas.Models;

namespace ApiTareas.Dtos;

public class TareaUpdateDto
{
    [Required]
    public string Titulo { get; set; } = null!;

    public string? Descripcion { get; set; }

    [Required]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Estado Estado { get; set; }

    [Required]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Prioridad Prioridad { get; set; }

    [Required]
    public DateTime FechaVencimiento { get; set; }
}
