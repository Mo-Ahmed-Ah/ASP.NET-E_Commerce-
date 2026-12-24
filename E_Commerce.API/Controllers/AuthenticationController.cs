using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

public class AuthenticationController : ApiBaseController
{
    private readonly IAuthenticationServices _authenticationService;
    public AuthenticationController(IAuthenticationServices authenticationService)
    {
        _authenticationService = authenticationService;
    }
    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
     => ToActionResult(await _authenticationService.LoginAsync(loginDto));

    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
     => ToActionResult(await _authenticationService.RegistrAsync(registerDto));

    [HttpGet("emailexists")]
    public async Task<ActionResult<bool>> EmailExists([FromQuery] string email)
     => ToActionResult(await _authenticationService.CheckEmailExistsAsync(email));

    [Authorize]
    [HttpGet("currentuser")]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
     => ToActionResult(await _authenticationService.GetCurrentUser(GetEmailFromToken()));

    [Authorize]
    [HttpGet("address")]
    public async Task<ActionResult<AddressDto>> GetUserAddress()
     => ToActionResult(await _authenticationService.GetUserAddressAsync(GetEmailFromToken()));
    [Authorize]
    [HttpPut("address")]
    public async Task<ActionResult<AddressDto>> UpdateUserAddress(AddressDto addressDto)
     => ToActionResult(await _authenticationService.UpSertUserAddressAsync(GetEmailFromToken(), addressDto));
}
