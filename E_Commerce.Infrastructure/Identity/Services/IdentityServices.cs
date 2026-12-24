using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace E_Commerce.Infrastructure.Identity.Services;

internal class IdentityServices : IIdentityServices
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityServices(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result<bool>> CheckPasswordAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return Result<bool>.Fail(Error.Failure("User Not Found", $"User With Email : {email} Is Not Found"));
        else
        {
            var checkPassword = await _userManager.CheckPasswordAsync(user, password);
            if (checkPassword)
                return Result<bool>.Ok(true);
            else
                return Result<bool>.Fail(Error.Failure("InternalServer.Failure", "Internal Server Error"));
        }
    }

    public async Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registrDto)
    {
        var user = new ApplicationUser()
        {
            Email = registrDto.Email,
            UserName = registrDto.UserName,
            DisplayName = registrDto.DisplayName,
            PhoneNumber = registrDto.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, registrDto.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => new Error(e.Code, e.Description, Errortype.Conflict)).ToList();
            return Result<IdentityUserResult>.Fail(errors);
        }
        return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id, user.DisplayName, user.Email, user.UserName));
    }

    public async Task<Result<IdentityUserResult>> FinedUserByEmail(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return Result<IdentityUserResult>.Fail(Error.Failure("User Not Found", $"User With Email : {email} Is Not Found"));
        return Result<IdentityUserResult>.Ok(new(user.Id, user.DisplayName, user.Email, user.UserName));
    }
}
