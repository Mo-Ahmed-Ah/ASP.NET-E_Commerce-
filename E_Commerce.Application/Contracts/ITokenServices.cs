namespace E_Commerce.Application.Contracts;

public interface ITokenServices
{
    string CreateToken(string userId, string email, string userName, IReadOnlyList<string> roles);
}
