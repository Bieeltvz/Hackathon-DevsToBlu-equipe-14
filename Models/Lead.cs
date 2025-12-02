namespace buddyTech.api.Models
{
    public class Lead
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool RespostaEmail { get; set; }
        public bool ReuniaoMarcada { get; set; }
        public bool CrmAtualizado { get; set; }
        public bool HistoricoCompras { get; set; }
    }
}
