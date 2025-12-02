using Microsoft.ML.Data;

namespace buddyTech.api.Models
{
    public class LeadData
    {
        [LoadColumn(0)]
        public float RespostaEmail { get; set; }

        [LoadColumn(1)]
        public float ReuniaoMarcada { get; set; }

        [LoadColumn(2)]
        public float CrmAtualizado { get; set; }

        [LoadColumn(3)]
        public float HistoricoCompras { get; set; }

        [LoadColumn(4), ColumnName("Label")]   // 🔑 variável alvo
        public bool FechouContrato { get; set; }
    }
}
