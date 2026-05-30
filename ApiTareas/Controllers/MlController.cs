using Microsoft.AspNetCore.Mvc;
using ApiTareas.Dtos;
using ApiTareas.Services;

namespace ApiTareas.Controllers;

[ApiController]
[Route("api/ml")]
public class MlController : ControllerBase
{
    private readonly SentimientoService _sentimientoService;

    public MlController(SentimientoService sentimientoService)
    {
        _sentimientoService = sentimientoService;
    }

    [HttpPost("sentimiento")]
    public ActionResult<SentimientoResponseDto> ClasificarSentimiento([FromBody] SentimientoRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var prediction = _sentimientoService.Predict(request.Comentario);
        var sentimiento = prediction.PredictedLabel ? "Positivo" : "Negativo";

        return Ok(new SentimientoResponseDto
        {
            Comentario = request.Comentario,
            Sentimiento = sentimiento
        });
    }
}
