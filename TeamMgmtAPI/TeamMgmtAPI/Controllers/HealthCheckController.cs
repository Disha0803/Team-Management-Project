// Controllers/HealthCheckController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.ML;
using TeamMgmtAPI.ML;
using System.Text.Json;

namespace TeamMgmtAPI.Controllers
{
    [ApiController]
    [Route("api/ai/health")]
    public class HealthCheckController : ControllerBase
    {
        private readonly PredictionEnginePool<HealthModelInput, HealthModelPrediction>? _predictionPool;
        private readonly ILogger<HealthCheckController> _logger;

        public HealthCheckController(ILogger<HealthCheckController> logger,
            PredictionEnginePool<HealthModelInput, HealthModelPrediction>? predictionPool = null)
        {
            _logger = logger;
            _predictionPool = predictionPool;
        }

        public class HealthCheckRequest
        {
            public int PlayerId { get; set; } = 0;
            public string Name { get; set; } = "";
            public int Age { get; set; } = 10;
            public double HeightCm { get; set; } = 140.0;
            public double WeightKg { get; set; } = 35.0;
            public int AttendanceLast30Days { get; set; } = 8;
            public int FatigueLevel { get; set; } = 0; // 0..5
            public string DietQuality { get; set; } = "moderate";
            public bool ReportsDizziness { get; set; } = false;
            public bool ReportsPaleness { get; set; } = false;
            public string Notes { get; set; } = "";
        }

        public class HealthCheckResult
        {
            public int PlayerId { get; set; }
            public string Name { get; set; } = "";
            public double Bmi { get; set; }
            public string BmiCategory { get; set; } = "";
            public double RiskScore { get; set; }
            public string Status { get; set; } = "";
            public List<string> FoodRecommendations { get; set; } = new();
            public List<string> MealTips { get; set; } = new();
            public string RecommendedGameType { get; set; } = "";
            public List<string> ActionableRecommendations { get; set; } = new();
            // ML fields
            public uint? PredictedLabel { get; set; }
            public float[]? Scores { get; set; }
        }

        private static string MapLabel(uint label) => label switch
        {
            0 => "Healthy",
            1 => "Malnutrition",
            2 => "Overweight",
            3 => "AtRisk",
            _ => "Unknown"
        };

        private HealthCheckResult BuildResultFromRequest(HealthCheckRequest req, uint? predictedLabel = null, float[]? scores = null)
        {
            var res = new HealthCheckResult { PlayerId = req.PlayerId, Name = req.Name };

            double h = Math.Max(0.01, req.HeightCm / 100.0);
            res.Bmi = Math.Round(req.WeightKg / (h * h), 1);

            if (res.Bmi < 14.5) res.BmiCategory = "Underweight";
            else if (res.Bmi < 18.5) res.BmiCategory = "Normal";
            else if (res.Bmi < 25) res.BmiCategory = "Overweight";
            else res.BmiCategory = "Obese";

            // risk heuristics (keeps earlier approach)
            double risk = 0.0;
            if (res.BmiCategory == "Underweight") risk += 0.45;
            if (res.BmiCategory == "Overweight") risk += 0.3;
            if (res.BmiCategory == "Obese") risk += 0.6;
            if (req.ReportsPaleness || req.ReportsDizziness) risk += 0.25;
            if (req.AttendanceLast30Days <= 4) risk += 0.18;
            else if (req.AttendanceLast30Days <= 10) risk += 0.08;
            risk += Math.Min(0.25, req.FatigueLevel * 0.05);
            if (string.Equals(req.DietQuality, "poor", StringComparison.OrdinalIgnoreCase)) risk += 0.25;
            else if (string.Equals(req.DietQuality, "moderate", StringComparison.OrdinalIgnoreCase)) risk += 0.08;
            res.RiskScore = Math.Round(Math.Min(1.0, risk), 2);

            if (predictedLabel.HasValue)
            {
                res.PredictedLabel = predictedLabel.Value;
                res.Scores = scores;
                var mapped = MapLabel(predictedLabel.Value);
                if (mapped == "Malnutrition") res.Status = "Malnutrition / Under-nourished";
                else if (mapped == "Overweight") res.Status = "Overweight / At risk";
                else if (mapped == "AtRisk") res.Status = "At Risk - needs follow-up";
                else res.Status = "Healthy";
            }
            else
            {
                if (res.BmiCategory == "Underweight" && (req.ReportsPaleness || req.DietQuality == "poor" || res.RiskScore >= 0.5))
                    res.Status = "Malnutrition / Under-nourished";
                else if (res.BmiCategory == "Obese" || (res.BmiCategory == "Overweight" && res.RiskScore >= 0.45))
                    res.Status = "Overweight / At risk";
                else if (res.RiskScore >= 0.6)
                    res.Status = "At Risk - needs follow-up";
                else
                    res.Status = "Healthy";
            }

            // recommendations (short)
            if (res.Status.Contains("Malnutrition") || res.BmiCategory == "Underweight")
            {
                res.FoodRecommendations.AddRange(new[] { "Eggs", "Lentils / dal", "Milk / yoghurt", "Peanut/seed snacks (if no allergy)" });
                res.MealTips.Add("Add a protein-rich item to main meal and a milk/milk-based drink in evening.");
                res.RecommendedGameType = "Strength + Skill-play";
                res.ActionableRecommendations.Add("Short bodyweight strength circuits 2-3x/week; encourage caregiver for nutritious meals.");
            }
            else if (res.Status.Contains("Overweight") || res.BmiCategory == "Overweight" || res.BmiCategory == "Obese")
            {
                res.FoodRecommendations.AddRange(new[] { "Vegetables & whole grains", "Avoid sugary drinks & fried snacks", "Fruits instead of sweets" });
                res.MealTips.Add("Replace fried snacks with roasted options; encourage water between meals.");
                res.RecommendedGameType = "Cardio & Interval Play";
                res.ActionableRecommendations.Add("Start with 20–30 mins moderate activity, increase gradually.");
            }
            else if (req.FatigueLevel >= 4 || res.RiskScore >= 0.6)
            {
                res.RecommendedGameType = "Rest / Light Flexibility & Recovery";
                res.ActionableRecommendations.Add("Reduce training intensity for 3–5 days; re-evaluate sleep and energy.");
            }
            else
            {
                res.RecommendedGameType = "Mixed activities (skill drills + moderate cardio)";
                res.ActionableRecommendations.Add("Continue regular practice and follow balanced diet suggestions.");
            }

            if (res.Status != "Healthy")
                res.ActionableRecommendations.Add("If symptoms persist, refer to local health worker/clinic.");

            return res;
        }

        [HttpPost("check")]
        public IActionResult Check([FromBody] HealthCheckRequest req)
        {
            if (req == null) return BadRequest("Invalid input");

            // Try ML prediction when pool is registered
            if (_predictionPool != null)
            {
                try
                {
                    var mlInput = new HealthModelInput
                    {
                        Age = req.Age,
                        HeightCm = (float)req.HeightCm,
                        WeightKg = (float)req.WeightKg,
                        AttendanceLast30Days = req.AttendanceLast30Days,
                        FatigueLevel = req.FatigueLevel,
                        DietQuality = req.DietQuality ?? "moderate",
                        ReportsDizziness = req.ReportsDizziness,
                        ReportsPaleness = req.ReportsPaleness
                    };

                    var pred = _predictionPool.Predict(modelName: "HealthModel", example: mlInput);
                    uint mappedLabel = pred.PredictedLabel;
                    var result = BuildResultFromRequest(req, predictedLabel: mappedLabel, scores: pred.Score);
                    return Ok(result);
                }
                catch (Exception ex)
                {
                    // log and fallback
                    _logger.LogWarning(ex, "ML prediction failed; falling back to rule-based logic.");
                    var fallback = BuildResultFromRequest(req, predictedLabel: null, scores: null);
                    return Ok(fallback);
                }
            }

            // No model available -> fallback
            var res2 = BuildResultFromRequest(req, predictedLabel: null, scores: null);
            return Ok(res2);
        }

        // simple team summary endpoint for convenience
        [HttpGet("summary")]
        public IActionResult Summary()
        {
            // Implement a DB-backed summary later. For now return empty placeholder.
            return Ok(new { total = 0, highRisk = 0, mediumRisk = 0, lowRisk = 0 });
        }
    }
}
