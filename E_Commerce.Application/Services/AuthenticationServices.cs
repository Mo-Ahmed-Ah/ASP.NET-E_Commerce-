using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Services;

internal class AuthenticationServices : IAuthenticationServices
{
    private readonly IIdentityServices _identityServices;
    private readonly ITokenServices _tokenServices;

    public AuthenticationServices(IIdentityServices identityServices, ITokenServices tokenServices)
    {
        _identityServices = identityServices;
        _tokenServices = tokenServices;
    }

    public async Task<Result<bool>> CheckEmailExistsAsync(string email)
        => await _identityServices.EmailExistsAsync(email);

    public async Task<Result<UserDto>> GetCurrentUser(string email)
    {
        var userResult = await _identityServices.FinedUserByEmail(email);
        var user = userResult.data;
        var roles = await _identityServices.GetUserRolesAsync(email);
        var token = _tokenServices.CreateToken(user.Id, user.Email, user.UserName, roles.data);
        return Result<UserDto>.Ok(new()
        {
            DisplayName = user.DisplayName,
            Email = user.Email,
            Token = token
        });
    }

    public async Task<Result<AddressDto>> GetUserAddressAsync(string email)
        => await _identityServices.GetUserAddressByEmailAsync(email);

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
        var user = userResult.data;
        var roles = await _identityServices.GetUserRolesAsync(user.Email);
        var token = _tokenServices.CreateToken(user.Id, user.Email, user.UserName, roles.data);
        return Result<UserDto>.Ok(new()
        {
            Email = loginDto.Email,
            DisplayName = userResult.data.DisplayName,
            Token = token
        });
    }

    public async Task<Result<UserDto>> RegistrAsync(RegisterDto registrDto)
    {
        var userResult = await _identityServices.CreateUserAsync(registrDto);
        if (!userResult.IsSuccess)
            return Result<UserDto>.Fail(userResult.Errors);

        var user = userResult.data;
        var roles = await _identityServices.GetUserRolesAsync(user.Email);
        var token = _tokenServices.CreateToken(user.Id, user.Email, user.UserName, roles.data);

        return Result<UserDto>.Ok(new()
        {
            DisplayName = userResult.data.DisplayName,
            Email = userResult.data.Email,
            Token = token
        });
    }

    public async Task<Result<AddressDto>> UpSertUserAddressAsync(string email, AddressDto addressDto)
        => await _identityServices.UpdateOrInsertUserAddressAsync(email, addressDto);
}
