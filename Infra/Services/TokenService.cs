using Application.Interfaces;
using Domain.Entities;
using Microsoft.Extensions.Configuration;

using System.Text;

using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace Infra.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration config)
        {
            _configuration = config;
        } 

        public string GerarToken(UsuarioEntity usuario)
        {
          
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"] ?? string.Empty));

            //informações contidas no token
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Role, usuario.Cargo.ToString())

            };


            //Pega o valor do tempo de expiração passado no appsettings
            var tempoExpiracaoEmMinutos = double.Parse(_configuration["JwtSettings:ExpirationTimeInMinutes"]!);


            // Montando o token
            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"], //quem emite
                audience: _configuration["JwtSettings:Audience"], // quem consume
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(tempoExpiracaoEmMinutos),
                signingCredentials: new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256)

                );


            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
