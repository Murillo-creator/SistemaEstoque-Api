using Estoque.Api.Interfaces;
using Estoque.Api.Modelos.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Estoque.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoServico _produtoServico;

        public ProdutoController(IProdutoServico produtoServico)
        {
            _produtoServico = produtoServico;
        }

        // Consultas (GET) são públicas; escrita (POST, PUT, DELETE) exige token JWT

        // GET /api/produto  ou  GET /api/produto?categoriaId=1
        [HttpGet]
        public async Task<ActionResult<List<ProdutoRespostaDto>>> Listar([FromQuery] int? categoriaId)
        {
            return Ok(await _produtoServico.ListarAsync(categoriaId));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProdutoRespostaDto>> BuscarPorId(int id)
        {
            var produto = await _produtoServico.BuscarPorIdAsync(id);

            if (produto is null)
                return NotFound(new List<string> { "Produto não encontrado" });

            return Ok(produto);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ProdutoRespostaDto>> Cadastrar(ProdutoEntradaDto produto)
        {
            var (cadastrado, erros) = await _produtoServico.CadastrarAsync(produto);

            if (erros.Count > 0)
                return BadRequest(erros);

            return CreatedAtAction(nameof(BuscarPorId), new { id = cadastrado!.Id }, cadastrado);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<ProdutoRespostaDto>> Atualizar(int id, ProdutoEntradaDto produto)
        {
            var (atualizado, encontrado, erros) = await _produtoServico.AtualizarAsync(id, produto);

            if (erros.Count > 0)
                return BadRequest(erros);

            if (!encontrado)
                return NotFound(new List<string> { "Produto não encontrado" });

            return Ok(atualizado);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Remover(int id)
        {
            var removido = await _produtoServico.RemoverAsync(id);

            if (!removido)
                return NotFound(new List<string> { "Produto não encontrado" });

            return NoContent();
        }
    }
}
