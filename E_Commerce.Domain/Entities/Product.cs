using E_Commerce.Domain.Entities.Common;

namespace E_Commerce.Domain.Entities;

public class Product : BaseEntity<int>
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string PictureUrl { get; set; } = default!;
    public decimal Price { get; set; }

    #region Relationships
    public ProductBrand ProductBrand { get; set; } = default!;
    public int ProductBrandId { get; set; }
    public ProductType ProductType { get; set; } = default!;
    public int ProductTypeId { get; set; }
    #endregion
}
