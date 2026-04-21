using System.ComponentModel.DataAnnotations;

namespace WMS.Model.ViewModels;

/// <summary>
/// Universal ViewModel for Product (Compatible with both SQL and NoSQL)
/// Used for displaying product information in views
/// </summary>
public class ProductViewModel
{
    public int Id { get; set; }

    [Display(Name = "Product Name")]
    [Required(ErrorMessage = "Product name is required")]
    [StringLength(200, ErrorMessage = "Product name cannot exceed 200 characters")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "SKU")]
    [Required(ErrorMessage = "SKU is required")]
    [StringLength(50, ErrorMessage = "SKU cannot exceed 50 characters")]
    public string SKU { get; set; } = string.Empty;

    [Display(Name = "Description")]
    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string? Description { get; set; }

    [Display(Name = "Price")]
    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = false)]
    public decimal Price { get; set; }

    [Display(Name = "Stock Quantity")]
    [Required(ErrorMessage = "Stock quantity is required")]
    [Range(0, int.MaxValue, ErrorMessage = "Stock quantity must be 0 or greater")]
    public int StockQuantity { get; set; }

    [Display(Name = "Category")]
    [Required(ErrorMessage = "Category is required")]
    public int CategoryId { get; set; }

    [Display(Name = "Category Name")]
    public string? CategoryName { get; set; }

    [Display(Name = "Status")]
    public string Status { get; set; } = "Active";

    [Display(Name = "Created Date")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}", ApplyFormatInEditMode = false)]
    public DateTime CreatedDate { get; set; }

    [Display(Name = "Modified Date")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}", ApplyFormatInEditMode = false)]
    public DateTime? ModifiedDate { get; set; }

    // Display helpers
    public string FormattedPrice => Price.ToString("C");
    public string StockStatus => StockQuantity > 0 ? "In Stock" : "Out of Stock";
    public string StockStatusBadge => StockQuantity > 10 ? "success" : StockQuantity > 0 ? "warning" : "danger";
}
