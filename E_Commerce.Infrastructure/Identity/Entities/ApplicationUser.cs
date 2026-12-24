using Microsoft.AspNetCore.Identity;

namespace E_Commerce.Infrastructure.Identity.Entities;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = default!;
    public int MyProperty { get; set; }
    public Address? Address { get; set; }
}
