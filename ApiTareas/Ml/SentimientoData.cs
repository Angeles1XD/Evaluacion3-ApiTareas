using Microsoft.ML.Data;

namespace ApiTareas.Ml;

public class SentimientoData
{
    [LoadColumn(0)]
    public string Comentario { get; set; } = null!;

    [LoadColumn(1)]
    public bool Label { get; set; }
}
