using Microsoft.ML.Data;

namespace ApiTareas.Ml;

public class SentimientoPrediction
{
    [ColumnName("PredictedLabel")]
    public bool PredictedLabel { get; set; }

    public float Score { get; set; }

    public float Probability { get; set; }
}
