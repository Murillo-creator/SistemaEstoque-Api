using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Estoque.Api.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace Estoque.Api.Servicos;

public class JwtServico : IJwtServico
{
    private readonly IConfiguration _configuration;

    public JwtServico(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GerarToken(string usuario)
    {
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:ChaveSecreta"]!));
        var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Emissor"],
            audience: _configuration["Jwt:Audiencia"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Jwt:ExpiracaoMinutos"]!)),
            signingCredentials: credenciais);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
