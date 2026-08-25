using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TicketSalesSystem.Application;
using TicketSalesSystem.Infrastructure;

namespace TicketSalesSystem.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, ITokenService tokenService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var existing = await userManager.FindByEmailAsync(request.Email);
        if (existing is not null) return BadRequest("Bu e-posta zaten kayıtlı.");

        var user = new AppUser { UserName = request.Email, Email = request.Email, FullName = request.FullName };
        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded) return BadRequest(result.Errors.Select(x => x.Description));

        await userManager.AddToRoleAsync(user, "User");
        var token = tokenService.CreateToken(user.Id, user.Email!, user.FullName, "User");
        return Ok(new AuthResponse(token, user.Email!, "User", user.FullName));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null) return Unauthorized("E-posta veya şifre hatalı.");
        var signIn = await signInManager.CheckPasswordSignInAsync(user, request.Password, false);
        if (!signIn.Succeeded)
            return Unauthorized("E-posta veya şifre hatalı.");

        var roles = await userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "User";
        var token = tokenService.CreateToken(user.Id, user.Email!, user.FullName, role);
        return Ok(new AuthResponse(token, user.Email!, role, user.FullName));
    }
}
