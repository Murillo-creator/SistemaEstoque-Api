using Estoque.Api.Interfaces;
using Estoque.Api.Modelos;
using Estoque.Api.Modelos.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Estoque.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaServico _categoriaServico;

        public CategoriaController(ICategoriaServico categoriaServico)
        {
            _categoriaServico = categoriaServico;
        }

        // Consultas (GET) são públicas; escrita (POST, PUT, DELETE) exige token JWT

        [HttpGet]
        public async Task<ActionResult<List<Categoria>>> Listar()
        {
            return Ok(await _categoriaServico.ListarAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Categoria>> BuscarPorId(int id)
        {
            var categoria = await _categoriaServico.BuscarPorIdAsync(id);

            if (categoria is null)
                return NotFound(new List<string> { "Categoria não encontrada" });

            return Ok(categoria);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Categoria>> Cadastrar(Categoria categoria)
        {
            var (cadastrada, erros) = await _categoriaServico.CadastrarAsync(categoria);

            if (erros.Count > 0)
                return BadRequest(erros);

            return CreatedAtAction(nameof(BuscarPorId), new { id = cadastrada!.Id }, cadastrada);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<Categoria>> Atualizar(int id, Categoria categoria)
        {
            var (atualizada, encontrado, erros) = await _categoriaServico.AtualizarAsync(id, categoria);

            if (erros.Count > 0)
                return BadRequest(erros);

            if (!encontrado)
                return NotFound(new List<string> { "Categoria não encontrada" });

            return Ok(atualizada);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Remover(int id)
        {
            var resultado = await _categoriaServico.RemoverAsync(id);

            return resultado switch
            {
                ResultadoRemocao.NaoEncontrado => NotFound(new List<string> { "Categoria não encontrada" }),
                ResultadoRemocao.PossuiProdutos => BadRequest(new List<string> { "Categoria possui produtos vinculados e não pode ser excluída" }),
                _ => NoContent()
            };
        }
    }
}
