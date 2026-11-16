using Estoque.Api.Interfaces;
using Estoque.Api.Modelos.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Estoque.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAutenticacaoServico _autenticacaoServico;
        private readonly IJwtServico _jwtServico;

        public AuthController(IAutenticacaoServico autenticacaoServico, IJwtServico jwtServico)
        {
            _autenticacaoServico = autenticacaoServico;
            _jwtServico = jwtServico;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequisicao credenciais)
        {
            if (!_autenticacaoServico.ValidarCredenciais(credenciais))
                return Unauthorized(new { mensagem = "Usuário ou senha inválido" });

            var token = _jwtServico.GerarToken(credenciais.Login);
            return Ok(new { token });
        }
    }
}
