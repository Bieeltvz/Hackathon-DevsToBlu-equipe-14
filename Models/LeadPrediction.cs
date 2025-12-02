using Microsoft.ML.Data;

namespace buddyTech.api.Models
{
    public class LeadPrediction
    {
        [ColumnName("PredictedLabel")]   // 🔑 resultado da previsão
        public bool Predicao { get; set; }

        [ColumnName("Probability")]      // 🔑 confiança (0.0 a 1.0)
        public float Probabilidade { get; set; }
    }
}

