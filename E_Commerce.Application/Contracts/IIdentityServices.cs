using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Contracts;

public interface IIdentityServices
{
    Task<Result<IdentityUserResult>> FinedUserByEmail(string email);
    Task<Result<bool>> CheckPasswordAsync(string email, string password);
    Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registrDto);
    Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string email);
    Task<Result<bool>> EmailExistsAsync(string email);
    Task<Result<AddressDto>> GetUserAddressByEmailAsync(string email);
    Task<Result<AddressDto>> UpdateOrInsertUserAddressAsync(string email, AddressDto addressDto);
}
