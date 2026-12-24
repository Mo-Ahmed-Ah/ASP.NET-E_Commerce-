using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Contracts;

public interface IIdentityServices
{
    Task<Result<IdentityUserResult>> FinedUserByEmail(string email);
    Task<Result<bool>> CheckPasswordAsync(string email, string password);
    Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registrDto);
}
