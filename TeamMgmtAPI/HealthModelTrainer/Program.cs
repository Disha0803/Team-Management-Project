// HealthModelTrainer/Program.cs
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace HealthModelTrainer
{
    // Input schema
    public class HealthModelInput
    {
        public float Age { get; set; }
        public float HeightCm { get; set; }
        public float WeightKg { get; set; }
        public float AttendanceLast30Days { get; set; }
        public float FatigueLevel { get; set; }
        public string DietQuality { get; set; } // categorical
        public bool ReportsDizziness { get; set; }
        public bool ReportsPaleness { get; set; }

        // Label: 0=Healthy,1=Malnutrition,2=Overweight,3=AtRisk
        // Keep as numeric here; we'll map it to a key in the pipeline.
        [ColumnName("Label")]
        public uint Label { get; set; }
    }

    // Prediction schema
    public class HealthModelPrediction
    {
        [ColumnName("PredictedLabel")]
        public uint PredictedLabel { get; set; }

        [ColumnName("Score")]
        public float[] Score { get; set; }
    }

    class Program
    {
        static string ModelPath = Path.Combine("..", "TeamMgmtAPI", "Models", "health_model.zip");

        static void Main()
        {
            var mlContext = new MLContext(seed: 0);

            Console.WriteLine("Generating synthetic dataset...");
            var data = GenerateSyntheticData(2000);

            // Load synthetic data directly
            IDataView trainingData = mlContext.Data.LoadFromEnumerable(data);

            // Build pipeline:
            // 1) One-hot encode DietQuality
            // 2) Convert bools -> Single
            // 3) Map numeric Label -> Key (required by multiclass trainers)
            // 4) Concatenate Features
            // 5) Train multiclass classifier
            // 6) Map predicted key back to value
            var pipeline = mlContext.Transforms.Categorical.OneHotEncoding(
                                outputColumnName: "DietQualityEncoded",
                                inputColumnName: nameof(HealthModelInput.DietQuality))
                // convert bools to float so they can be concatenated
                .Append(mlContext.Transforms.Conversion.ConvertType(
                                outputColumnName: nameof(HealthModelInput.ReportsDizziness),
                                inputColumnName: nameof(HealthModelInput.ReportsDizziness),
                                outputKind: DataKind.Single))
                .Append(mlContext.Transforms.Conversion.ConvertType(
                                outputColumnName: nameof(HealthModelInput.ReportsPaleness),
                                inputColumnName: nameof(HealthModelInput.ReportsPaleness),
                                outputKind: DataKind.Single))
                // Map the numeric label column to a Key (categorical) required by multiclass trainers
                .Append(mlContext.Transforms.Conversion.MapValueToKey(
                                outputColumnName: "LabelKey", inputColumnName: "Label"))
                // Concatenate features (use the encoded diet column and numeric bool columns)
                .Append(mlContext.Transforms.Concatenate("Features",
                    nameof(HealthModelInput.Age),
                    nameof(HealthModelInput.HeightCm),
                    nameof(HealthModelInput.WeightKg),
                    nameof(HealthModelInput.AttendanceLast30Days),
                    nameof(HealthModelInput.FatigueLevel),
                    "DietQualityEncoded",
                    nameof(HealthModelInput.ReportsDizziness),
                    nameof(HealthModelInput.ReportsPaleness)))
                // Use the Key label column for training
                .Append(mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy(
                    labelColumnName: "LabelKey", featureColumnName: "Features"))
                // Convert predicted key back to original numeric/string label
                .Append(mlContext.Transforms.Conversion.MapKeyToValue(
                    outputColumnName: "PredictedLabel", inputColumnName: "PredictedLabel"));

            Console.WriteLine("Training model...");
            var model = pipeline.Fit(trainingData);

            Console.WriteLine($"Saving model to {ModelPath} ...");
            Directory.CreateDirectory(Path.GetDirectoryName(ModelPath)!);
            mlContext.Model.Save(model, trainingData.Schema, ModelPath);

            Console.WriteLine("Model training + save complete.");

            // Test sample prediction
            var predEngine = mlContext.Model.CreatePredictionEngine<HealthModelInput, HealthModelPrediction>(model);

            var sample = new HealthModelInput
            {
                Age = 12,
                HeightCm = 140,
                WeightKg = 32,
                AttendanceLast30Days = 12,
                FatigueLevel = 1,
                DietQuality = "moderate",
                ReportsDizziness = false,
                ReportsPaleness = false
            };

            var p = predEngine.Predict(sample);
            Console.WriteLine($"Sample prediction -> PredictedLabel: {p.PredictedLabel}, Scores: [{(p.Score != null ? string.Join(",", p.Score) : "")}]");

            Console.WriteLine("Trainer finished. Press any key to exit.");
            Console.ReadKey();
        }

        // Generate synthetic dataset
        static List<HealthModelInput> GenerateSyntheticData(int n)
        {
            var rnd = new Random(0);
            var list = new List<HealthModelInput>();
            string[] diets = new[] { "good", "moderate", "poor" };

            for (int i = 0; i < n; i++)
            {
                var age = rnd.Next(5, 18);
                var height = rnd.Next(100, 175);
                double baseWeight = (height - 100) * 0.9 + 10;
                var weight = Math.Max(10, baseWeight + rnd.NextDouble() * 10 - 4);

                var attendance = rnd.Next(0, 30);
                var fatigue = rnd.Next(0, 6);
                var diet = diets[rnd.Next(diets.Length)];
                var dizzy = rnd.NextDouble() < 0.05;
                var pale = rnd.NextDouble() < 0.05;

                // Label assignment
                uint label = 0;
                double bmi = weight / Math.Pow(height / 100.0, 2);

                if (bmi < 14.5 || (diet == "poor" && attendance < 8) || pale)
                    label = 1; // Malnutrition
                else if (bmi >= 25)
                    label = 2; // Overweight
                else if (attendance < 5 || fatigue >= 4)
                    label = 3; // AtRisk
                else
                    label = 0; // Healthy

                list.Add(new HealthModelInput
                {
                    Age = age,
                    HeightCm = height,
                    WeightKg = (float)Math.Round(weight, 1),
                    AttendanceLast30Days = attendance,
                    FatigueLevel = fatigue,
                    DietQuality = diet,
                    ReportsDizziness = dizzy,
                    ReportsPaleness = pale,
                    Label = label
                });
            }

            return list;
        }
    }
}
