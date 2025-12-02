namespace buddyTech.api.Models
{
    public class LeadSummaryDto
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public int Score { get; set; }
        public string? Sugestao { get; set; }
    }
}
