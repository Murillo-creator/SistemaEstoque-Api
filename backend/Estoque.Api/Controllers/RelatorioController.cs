using Estoque.Api.Interfaces;
using Estoque.Api.Modelos.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Estoque.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RelatorioController : ControllerBase
    {
        private readonly IRelatorioServico _relatorioServico;

        public RelatorioController(IRelatorioServico relatorioServico)
        {
            _relatorioServico = relatorioServico;
        }

        // Consulta pública, como os demais GET
        [HttpGet("estoque")]
        public async Task<ActionResult<RelatorioEstoqueDto>> Estoque()
        {
            return Ok(await _relatorioServico.GerarRelatorioEstoqueAsync());
        }
    }
}
