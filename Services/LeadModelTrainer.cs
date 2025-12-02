using Microsoft.ML;
using buddyTech.api.Models;

namespace buddyTech.api.Services
{
    public class LeadModelTrainer
    {
        private readonly MLContext _mlContext;

        public LeadModelTrainer()
        {
            _mlContext = new MLContext();
        }

        public void TreinarModelo(string caminhoCsv, string caminhoModelo)
        {
            // Carregar dados de treino
            var dados = _mlContext.Data.LoadFromTextFile<LeadData>(
                path: caminhoCsv,
                hasHeader: true,
                separatorChar: ',');

            // Definir pipeline
            var pipeline = _mlContext.Transforms.Concatenate("Features",
                    nameof(LeadData.RespostaEmail),
                    nameof(LeadData.ReuniaoMarcada),
                    nameof(LeadData.CrmAtualizado),
                    nameof(LeadData.HistoricoCompras))
                .Append(_mlContext.BinaryClassification.Trainers.SdcaLogisticRegression());

            // Treinar modelo
            var modelo = pipeline.Fit(dados);

            // Salvar modelo
            _mlContext.Model.Save(modelo, dados.Schema, caminhoModelo);
        }
    }
}
