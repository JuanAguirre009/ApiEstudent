using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Security.Cryptography;
using apiestudiante.Models;

namespace apiestudiante.Custom
{
    public class Utilidades
    {
        private readonly IConfiguration _configuration;

        public Utilidades(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string encriptarSHA256(string texto)
        {
            using (SHA256 sha256hASH = SHA256.Create())
            {
                byte[] bytes = sha256hASH.ComputeHash(Encoding.UTF8.GetBytes(texto));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }

        }

       public string GenerarJWT(Usuario modelo)
{
    var UserClaims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, modelo.IdUsuario.ToString()),
        new Claim(ClaimTypes.Email, modelo.Correo!),
    };

    var SecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]!));
    var Credentials = new SigningCredentials(SecurityKey, SecurityAlgorithms.HmacSha256Signature);

    var jwtConfig = new JwtSecurityToken(
        claims: UserClaims,
        expires: DateTime.Now.AddMinutes(15),
        signingCredentials: Credentials
    );

    return new JwtSecurityTokenHandler().WriteToken(jwtConfig);
}
        
        }
        
    }
