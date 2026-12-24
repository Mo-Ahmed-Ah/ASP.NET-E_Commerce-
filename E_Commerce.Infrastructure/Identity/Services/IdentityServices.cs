using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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
    public async Task<Result<bool>> EmailExistsAsync(string email)
     => await _userManager.FindByEmailAsync(email) is not null
              ? Result<bool>.Ok(true)
              : Result<bool>.Ok(false);
    public async Task<Result<IdentityUserResult>> FinedUserByEmail(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return Result<IdentityUserResult>.Fail(Error.Failure("User Not Found", $"User With Email : {email} Is Not Found"));
        return Result<IdentityUserResult>.Ok(new(user.Id, user.DisplayName, user.Email, user.UserName));
    }

    public async Task<Result<AddressDto>> GetUserAddressByEmailAsync(string email)
    {
        var user = await _userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Email == email);
        if (user?.Address == null)
            return Result<AddressDto>.Fail(Error.Failure("Address Not Found", $"Address For User With Email : {email} Is Not Found"));
        return Result<AddressDto>.Ok(new AddressDto
        {
            City = user.Address.City,
            Country = user.Address.Country,
            Street = user.Address.Street,
            FristName = user.Address.FristName,
            LastName = user.Address.LastName
        });
    }

    public async Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return Result<IReadOnlyList<string>>.Fail(Error.Failure("User Not Found", $"User With Email : {email} Is Not Found"));

        var roles = await _userManager.GetRolesAsync(user);
        return Result<IReadOnlyList<string>>.Ok(roles.ToList());
    }

    public async Task<Result<AddressDto>> UpdateOrInsertUserAddressAsync(string email, AddressDto addressDto)
    {
        var user = await _userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Email == email);
        if (user?.Address == null)
        {
            user!.Address = new()
            {
                City = addressDto.City,
                Country = addressDto.Country,
                Street = addressDto.Street,
                FristName = addressDto.FristName,
                LastName = addressDto.LastName
            };
        }
        else
        {
            user.Address.City = addressDto.City;
            user.Address.Country = addressDto.Country;
            user.Address.Street = addressDto.Street;
            user.Address.FristName = addressDto.FristName;
            user.Address.LastName = addressDto.LastName;
        }
        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded
            ? Result<AddressDto>.Ok(addressDto)
            : Result<AddressDto>.Fail(Error.Failure("UpdateOrInsertUserAddress.Failure", result.Errors.Select(e => e.Description).Aggregate((a, b) => a + ", " + b)));
    }
}
