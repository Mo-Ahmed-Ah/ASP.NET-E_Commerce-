using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Contracts;

public interface IAuthenticationServices
{
    Task<Result<UserDto>> LoginAsync(LoginDto loginDto);
    Task<Result<UserDto>> RegistrAsync(RegisterDto registrDto);
    Task<Result<bool>> CheckEmailExistsAsync(string email);
    Task<Result<UserDto>> GetCurrentUser(string email);
    Task<Result<AddressDto>> GetUserAddressAsync(string email);
    Task<Result<AddressDto>> UpSertUserAddressAsync(string email, AddressDto addressDto);
}
