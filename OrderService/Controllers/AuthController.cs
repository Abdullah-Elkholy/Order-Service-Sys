using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Models.DTOs;
using OrderService.Services;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto request)
    {
        var token = await authService.LoginAsync(request);
        if (token == null)
        {
            return BadRequest("Invalid name or password");
        }
        return Ok(token);
        //var user = await _dbContext.Users
        //    .FirstOrDefaultAsync(u => u.Username == request.Username);
        //if (request == null)
        //    return BadRequest("Invalid login request.");
        //if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
        //    return BadRequest("Username and password are required.");
        //if (user.Username != request.Username)
        //    return BadRequest("User not found.");
        //if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash!, request.Password)
        //    == PasswordVerificationResult.Failed)
        //    return BadRequest("Wrong password.");

        //var token = CreateToken(user);
        //return Ok(token);
    }
    //private bool VerifyHashedPassword(string password, string passwordHash)
    //{
    //    return BCrypt.Net.BCrypt.Verify(password, passwordHash);
    //}
    [HttpPost("register")]
    public async Task<ActionResult> Register([FromBody] RegisterDto request)
    {
        var token = await authService.RegisterAsync(request);
        if (token is null)
            return BadRequest("User already exists.");
        return Ok(token);
    }
    [Authorize]
    [HttpGet]
    public ActionResult AuthenticationEndpoint(string auth)
    {
        return Ok("AuthController is working!");
    }
}
