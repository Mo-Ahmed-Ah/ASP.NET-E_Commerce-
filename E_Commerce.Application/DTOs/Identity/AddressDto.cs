using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Application.DTOs.Identity;

public class AddressDto
{
    [Required]
    public string City { get; set; } = default!;
    [Required]
    public string Country { get; set; } = default!;
    [Required]
    public string Street { get; set; } = default!;
    [Required]
    public string FristName { get; set; } = default!;
    [Required]
    public string LastName { get; set; } = default!;
}
