using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
namespace API.Controllers;
public sealed record LoginRequest(string Username, string Password);
public sealed record TokenResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt);
[ApiController, Route("api/v{version:apiVersion}/auth"), Asp.Versioning.ApiVersion("1.0")]
public sealed class AuthController(IConfiguration configuration) : ControllerBase
{
 private static readonly ConcurrentDictionary<string,string> RefreshTokens = new();
 [AllowAnonymous, HttpPost("token")]
 public ActionResult<TokenResponse> Token(LoginRequest request)
 {
  if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password)) return Unauthorized();
  var expires = DateTime.UtcNow.AddMinutes(15); var claims = new[] { new Claim(ClaimTypes.Name, request.Username) };
  var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
  var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
  var jwt = new JwtSecurityToken(configuration["Jwt:Issuer"], configuration["Jwt:Audience"], claims, expires: expires, signingCredentials: credentials);
  var refresh = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)); RefreshTokens[refresh] = request.Username;
  return Ok(new TokenResponse(new JwtSecurityTokenHandler().WriteToken(jwt), refresh, expires));
 }
 [AllowAnonymous, HttpPost("refresh")]
 public ActionResult<TokenResponse> Refresh([FromBody] string refreshToken)
 {
  if (!RefreshTokens.TryRemove(refreshToken, out var username)) return Unauthorized();
  return Token(new LoginRequest(username, "rotated"));
 }
}
