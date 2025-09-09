// TeamMgmtAPI/ML/HealthModelSchemas.cs
using Microsoft.ML.Data;

namespace TeamMgmtAPI.ML
{
    // Input class for ML model
    public class HealthModelInput
    {
        public float Age { get; set; }
        public float HeightCm { get; set; }
        public float WeightKg { get; set; }
        public float AttendanceLast30Days { get; set; }
        public float FatigueLevel { get; set; }
        public string DietQuality { get; set; }
        public bool ReportsDizziness { get; set; }
        public bool ReportsPaleness { get; set; }
    }

    // Output class for ML model
    public class HealthModelPrediction
    {
        [ColumnName("PredictedLabel")]
        public uint PredictedLabel { get; set; }

        [ColumnName("Score")]
        public float[] Score { get; set; }
    }
}
