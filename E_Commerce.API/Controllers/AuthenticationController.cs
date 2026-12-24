using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

public class AuthenticationController : ApiBaseController
{
    private readonly IAutenticationServices _authenticationService;

    public AuthenticationController(IAutenticationServices authenticationService)
    {
        _authenticationService = authenticationService;
    }
    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
    {
        return ToActionResult(await _authenticationService.LoginAsync(loginDto));
    }
    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
    {
        return ToActionResult(await _authenticationService.RegistrAsync(registerDto));
    }
}
