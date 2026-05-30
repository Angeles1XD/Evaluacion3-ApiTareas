using System.ComponentModel.DataAnnotations;

namespace ApiTareas.Dtos;

public class SentimientoRequestDto
{
    [Required]
    public string Comentario { get; set; } = null!;
}
