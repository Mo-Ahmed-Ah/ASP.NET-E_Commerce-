using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Services;

internal class AutenticationServices : IAutenticationServices
{
    private readonly IIdentityServices _identityServices;

    public AutenticationServices(IIdentityServices identityServices)
    {
        _identityServices = identityServices;
    }

    public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto)
    {
        var userResult = await _identityServices.FinedUserByEmail(loginDto.Email);
        if (!userResult.IsSuccess)
            return Result<UserDto>.Fail(userResult.Errors);
        var passwordResult = await _identityServices.CheckPasswordAsync(loginDto.Email, loginDto.Password);
        if (!passwordResult.IsSuccess)
            return Result<UserDto>.Fail(passwordResult.Errors);
        if (!passwordResult.data)
            return Result<UserDto>.Fail(Error.Authorization("Invalid Email Or Password"));
        return Result<UserDto>.Ok(new()
        {
            Email = loginDto.Email,
            DisplayName = userResult.data.DisplayName,
            Token = "Token"
        });
    }

    public async Task<Result<UserDto>> RegistrAsync(RegisterDto registrDto)
    {
        var userResult = await _identityServices.CreateUserAsync(registrDto);
        if (!userResult.IsSuccess)
            return Result<UserDto>.Fail(userResult.Errors);
        return Result<UserDto>.Ok(new()
        {
            DisplayName = userResult.data.DisplayName,
            Email = userResult.data.Email,
            Token = "Token"
        });
    }
}
