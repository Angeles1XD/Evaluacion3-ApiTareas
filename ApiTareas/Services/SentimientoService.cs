using Microsoft.ML;
using ApiTareas.Ml;

namespace ApiTareas.Services;

public class SentimientoService
{
    private readonly MLContext _mlContext;
    private readonly ITransformer _model;

    public SentimientoService()
    {
        _mlContext = new MLContext(seed: 1);
        _model = TrainModel();
    }

    public SentimientoPrediction Predict(string comentario)
    {
        var predictionEngine = _mlContext.Model.CreatePredictionEngine<SentimientoData, SentimientoPrediction>(_model);
        return predictionEngine.Predict(new SentimientoData { Comentario = comentario });
    }

    private ITransformer TrainModel()
    {
        var samples = new[]
        {
            new SentimientoData { Comentario = "Excelente trabajo realizado", Label = true },
            new SentimientoData { Comentario = "El sistema funciona correctamente", Label = true },
            new SentimientoData { Comentario = "La tarea fue completada exitosamente", Label = true },
            new SentimientoData { Comentario = "Muy buen resultado", Label = true },
            new SentimientoData { Comentario = "El sistema presenta errores graves", Label = false },
            new SentimientoData { Comentario = "La aplicación falla constantemente", Label = false },
            new SentimientoData { Comentario = "El resultado fue incorrecto", Label = false },
            new SentimientoData { Comentario = "La tarea no funciona", Label = false }
        };

        var data = _mlContext.Data.LoadFromEnumerable(samples);

        var pipeline = _mlContext.Transforms.Text.FeaturizeText(
                outputColumnName: "Features",
                inputColumnName: nameof(SentimientoData.Comentario))
            .Append(_mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(
                labelColumnName: nameof(SentimientoData.Label),
                featureColumnName: "Features"));

        return pipeline.Fit(data);
    }
}
