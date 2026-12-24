using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Application.DTOs.Identity;

public class RegisterDto
{
    [Required(ErrorMessage = "The Email Is Required"), EmailAddress]
    public string Email { get; set; } = default!;
    [Required(ErrorMessage = "The Password Is Required")]
    public string Password { get; set; } = default!;
    [Required(ErrorMessage = "The User Name Is Required")]
    public string UserName { get; set; } = default!;
    [Required(ErrorMessage = "The Display Name Is Required")]
    public string DisplayName { get; set; } = default!;
    public string? PhoneNumber { get; set; }

}
