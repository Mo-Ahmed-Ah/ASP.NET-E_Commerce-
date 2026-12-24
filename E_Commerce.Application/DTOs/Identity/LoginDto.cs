using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Application.DTOs.Identity;

public class LoginDto
{
    [Required(ErrorMessage = "The Email Is Required"), EmailAddress]
    public string Email { get; set; } = default!;
    [Required(ErrorMessage = "The Password Is Required")]
    public string Password { get; set; } = default!;
}
