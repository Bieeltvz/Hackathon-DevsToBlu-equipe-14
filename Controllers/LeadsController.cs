using Microsoft.AspNetCore.Mvc;       // Controllers e IActionResult
using buddyTech.api.Models;           // Lead, LeadData, LeadSummaryDto
using buddyTech.api.Services;         // LeadPredictionService
using System.Text.Json;               // Serialização JSON
using System.Linq;                    // LINQ (Select, etc.)
using System.Collections.Generic;     // List<T>

namespace buddyTech.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeadsController : ControllerBase
    {
        private readonly LeadPredictionService _predictionService;
        private readonly string _dataPath = "Data/leads.json"; // 🔑 caminho do arquivo de leads

        public LeadsController()
        {
            _predictionService = new LeadPredictionService("Data/modelo.zip");
        }

        // GET: api/leads
        [HttpGet]
        public IActionResult GetLeads()
        {
            // Lê o arquivo JSON e garante que nunca seja nulo
            var leads = JsonSerializer.Deserialize<List<Lead>>(
                System.IO.File.ReadAllText(_dataPath)
            ) ?? new List<Lead>();

            // Aplica previsão de IA em cada lead
            var resultado = leads.Select(lead =>
            {
                var predicao = _predictionService.Prever(new LeadData
                {
                    RespostaEmail = lead.RespostaEmail ? 1f : 0f,
                    ReuniaoMarcada = lead.ReuniaoMarcada ? 1f : 0f,
                    CrmAtualizado = lead.CrmAtualizado ? 1f : 0f,
                    HistoricoCompras = lead.HistoricoCompras ? 1f : 0f
                });

                return new LeadSummaryDto
                {
                    Id = lead.Id,
                    Nome = lead.Nome,
                    Email = lead.Email,
                    Score = (int)(predicao.Probabilidade * 100),
                    Sugestao = predicao.Predicao ? "Enviar proposta" : "Agendar reunião"
                };
            });

            return Ok(resultado);
        }
        // POST: api/leads
        [HttpPost]
        public IActionResult AddLead([FromBody] Lead novoLead)
        {
            var leads = JsonSerializer.Deserialize<List<Lead>>(
                System.IO.File.ReadAllText(_dataPath)
            ) ?? new List<Lead>();

            // Gera ID automático
            novoLead.Id = leads.Any() ? leads.Max(l => l.Id) + 1 : 1;

            leads.Add(novoLead);

            // Salva no arquivo JSON
            System.IO.File.WriteAllText(_dataPath,
                JsonSerializer.Serialize(leads, new JsonSerializerOptions { WriteIndented = true })
            );

            return CreatedAtAction(nameof(GetLeads), new { id = novoLead.Id }, novoLead);
        }
    }
}
