
using Application.DTOs.AuthDTOs;
using Infrastructure.Identity;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    UserManager<AppUser> user,
    SignInManager<AppUser> manager,
    TokenService tokenService) : ControllerBase
{
    private readonly UserManager<AppUser> user1 = user;
    private readonly SignInManager<AppUser> user2 = manager;
    private readonly TokenService service = tokenService;

    [HttpPost("register")]
    public async Task<IActionResult> Register(AuthRequest request)
    {
        var newUser = new AppUser
        {
            UserName = request.Username,
            Email = request.Email
        };

        var result = await user1.CreateAsync(newUser, request.Password);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        var roleResult = await user1.AddToRoleAsync(newUser, "User");

        if (!roleResult.Succeeded)
        {
            await user1.DeleteAsync(newUser);
            return BadRequest(roleResult.Errors);
        }

        return Ok("Registered successfully!");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthRequest request)
    {
        var appUser = await user1.FindByNameAsync(request.Username);

        if (appUser == null)
        {
            return Unauthorized("Invalid username or password");
        }

        var result = await user2.CheckPasswordSignInAsync(
            appUser,
            request.Password,
            lockoutOnFailure: false);

        if (!result.Succeeded)
        {
            return Unauthorized("Invalid username or password");
        }

        var token = await service.CreateToken(appUser);

        return Ok(new AuthResponse
        {
            Token = token
        });
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok(new
        {
            message = "Logout successful. Remove the token on the client."
        });
    }
}
