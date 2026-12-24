namespace E_Commerce.Infrastructure.Identity.Entities;

public class JwtSettings
{
    public string SecretKey { get; set; } = default!;
    public string Issure { get; set; } = default!;
    public string Audionce { get; set; } = default!;
    public int ExpirationMinutes { get; set; }
}
