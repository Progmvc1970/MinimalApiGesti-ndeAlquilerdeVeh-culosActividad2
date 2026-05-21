using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;

public static class AuthEndpoints
{
    public static RouteGroupBuilder MapAuth(this RouteGroupBuilder group)
    {
        group.MapPost("/login", (UserLogin login, IConfiguration config) =>
        {
            // 🔹 Validación simple de usuario (ejemplo)
            if (login.Username == "admin" && login.Password == "1234")
            {
                //eer configuración JWT desde appsettings.json
                var jwtKey = config["Jwt:Key"]
                             ?? throw new InvalidOperationException("Jwt:Key no está configurado");
                var jwtIssuer = config["Jwt:Issuer"]
                             ?? throw new InvalidOperationException("Jwt:Issuer no está configurado");
                var jwtAudience = config["Jwt:Audience"]
                             ?? throw new InvalidOperationException("Jwt:Audience no está configurado");

                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, login.Username),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: jwtIssuer,
                    audience: jwtAudience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(1),
                    signingCredentials: creds
                );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                return Results.Ok(new { token = tokenString });
            }

            return Results.Unauthorized();
        });

        return group;
    }
}

// DTO para login
public record UserLogin(string Username, string Password);
