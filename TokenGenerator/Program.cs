// ─── فایل موقت: TokenGenerator/Program.cs ───────────────
// این را در یک پروژه console جداگانه بسازید:
// dotnet new console -n TokenGenerator
// dotnet add TokenGenerator package System.IdentityModel.Tokens.Jwt
// ────────────────────────────────────────────────────────

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

const string Key = "YarpDemoSuperSecretKey2024!@#$%^&*()";
const string Issuer   = "YarpDemo";
const string Audience = "YarpDemoClients";

string MakeToken(string userId, string role)
{
    var claims = new[]
    {
        new Claim("sub",  userId),
        new Claim("name", "Ahmad"),
        new Claim("role", role)
    };

    var secKey  = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key)) { KeyId = "yarp-key-1" };
    var creds   = new SigningCredentials(secKey, SecurityAlgorithms.HmacSha256);

    var token   = new JwtSecurityToken(
        issuer:   Issuer,
        audience: Audience,
        claims:   claims,
        expires:  DateTime.UtcNow.AddHours(1),
        signingCredentials: creds);

    return new JwtSecurityTokenHandler().WriteToken(token);
}

Console.WriteLine("=== USER TOKEN ===");
Console.WriteLine(MakeToken("user-123", "user"));
Console.WriteLine();
Console.WriteLine("=== ADMIN TOKEN ===");
Console.WriteLine(MakeToken("admin-001", "admin"));