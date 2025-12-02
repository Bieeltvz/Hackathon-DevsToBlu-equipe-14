using Microsoft.ML;
using buddyTech.api.Models;

namespace buddyTech.api.Services
{
    public class LeadPredictionService
    {
        private readonly MLContext _mlContext;
        private readonly PredictionEngine<LeadData, LeadPrediction> _predEngine;

        public LeadPredictionService(string caminhoModelo)
        {
            _mlContext = new MLContext();
            var modelo = _mlContext.Model.Load(caminhoModelo, out var schema);
            _predEngine = _mlContext.Model.CreatePredictionEngine<LeadData, LeadPrediction>(modelo);
        }

        public LeadPrediction Prever(LeadData lead)
        {
            return _predEngine.Predict(lead);
        }
    }
}

