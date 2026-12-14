using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Securite;
using UniversiteEFDataProvider.Identity;

namespace UniversiteRestApi.Controllers;

public record LoginDto(string Email, string Password);
public record JwtSettings(SymmetricSecurityKey Key, string Issuer, string Audience);

[ApiController]
[Route("api/[controller]")]
public class AccountController(
    UserManager<UniversiteUser> users, SignInManager<UniversiteUser> signIn,
    IRepositoryFactory repositories, JwtSettings jwt) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginDto input)
    {
        if (string.IsNullOrWhiteSpace(input.Email) || string.IsNullOrEmpty(input.Password))
            return Unauthorized();
        var user = await users.FindByEmailAsync(input.Email);
        if (user is null || !(await signIn.CheckPasswordSignInAsync(user, input.Password, lockoutOnFailure: true)).Succeeded)
            return Unauthorized();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var roles = await repositories.UniversiteUserRepository().RolesAsync(user);
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        var expires = DateTime.UtcNow.AddMinutes(30);
        var token = new JwtSecurityToken(jwt.Issuer, jwt.Audience, claims,
            expires: expires, signingCredentials: new SigningCredentials(jwt.Key, SecurityAlgorithms.HmacSha256));
        return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token), expiresUtc = expires });
    }
}
