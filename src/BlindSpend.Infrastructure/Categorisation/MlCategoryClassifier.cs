using BlindSpend.Application.Categorisation;
using BlindSpend.Domain.Transactions;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace BlindSpend.Infrastructure.Categorisation;

// Multiclass text classifier (ML.NET), trained in-process on the user's own categorised transactions.
// Registered as a singleton: one model shared by all requests, guarded by a lock because
// PredictionEngine is not thread-safe.
public sealed class MlCategoryClassifier : ICategoryClassifier
{
    public const int MinExamples = 10;

    private readonly MLContext _ml = new(seed: 42); // fixed seed: same data, same model
    private readonly Lock _lock = new();
    private PredictionEngine<Row, Output>? _engine;

    public void Train(IReadOnlyList<TrainingExample> examples)
    {
        ArgumentNullException.ThrowIfNull(examples);

        // Too little to learn from, or nothing to choose between: stay untrained rather than guess.
        if (examples.Count < MinExamples || examples.Select(e => e.CategoryId).Distinct().Count() < 2)
        {
            lock (_lock)
            {
                _engine = null;
            }

            return;
        }

        var rows = examples.Select(e => new Row { Text = Text(e.RawLabel, e.Merchant, e.Mcc), Label = e.CategoryId.ToString() });
        var data = _ml.Data.LoadFromEnumerable(rows);

        var pipeline = _ml.Transforms.Conversion.MapValueToKey(nameof(Row.Label))
            .Append(_ml.Transforms.Text.FeaturizeText("Features", nameof(Row.Text)))
            .Append(_ml.MulticlassClassification.Trainers.SdcaMaximumEntropy())
            .Append(_ml.Transforms.Conversion.MapKeyToValue(nameof(Output.PredictedLabel)));

        var model = pipeline.Fit(data);
        var engine = _ml.Model.CreatePredictionEngine<Row, Output>(model);

        lock (_lock)
        {
            _engine = engine;
        }
    }

    public CategoryPrediction? Predict(Transaction transaction)
    {
        ArgumentNullException.ThrowIfNull(transaction);

        Output output;
        lock (_lock)
        {
            if (_engine is null)
            {
                return null;
            }

            output = _engine.Predict(new Row { Text = Text(transaction.RawLabel, transaction.Merchant, transaction.Mcc) });
        }

        // Scores are the probabilities of each category: the best one is the confidence.
        return Guid.TryParse(output.PredictedLabel, out var categoryId) && output.Score is { Length: > 0 }
            ? new CategoryPrediction(categoryId, output.Score.Max())
            : null;
    }

    // Same normalisation as the rule patterns (no "CB" prefix, no date), plus the MCC as a token.
    private static string Text(string rawLabel, string? merchant, string? mcc)
    {
        var text = RulePattern.From(rawLabel, merchant) ?? rawLabel;
        return mcc is null ? text : $"{text} MCC{mcc}";
    }

    private sealed class Row
    {
        public string Text { get; set; } = "";
        public string Label { get; set; } = "";
    }

    private sealed class Output
    {
        public string PredictedLabel { get; set; } = "";

        [ColumnName("Score")]
        public float[] Score { get; set; } = [];
    }
}
