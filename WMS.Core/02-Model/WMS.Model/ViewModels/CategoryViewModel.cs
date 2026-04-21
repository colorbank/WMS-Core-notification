using System.ComponentModel.DataAnnotations;

namespace WMS.Model.ViewModels;

/// <summary>
/// Universal ViewModel for Category (Compatible with both SQL and NoSQL)
/// Used for displaying category information in views
/// </summary>
public class CategoryViewModel
{
    public int Id { get; set; }

    [Display(Name = "Category Name")]
    [Required(ErrorMessage = "Category name is required")]
    [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Description")]
    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Created Date")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}", ApplyFormatInEditMode = false)]
    public DateTime CreatedDate { get; set; }

    [Display(Name = "Modified Date")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}", ApplyFormatInEditMode = false)]
    public DateTime? ModifiedDate { get; set; }

    [Display(Name = "Number of Products")]
    public int ProductCount { get; set; }

    // Display helpers
    public string StatusBadge => IsActive ? "success" : "secondary";
    public string StatusText => IsActive ? "Active" : "Inactive";
}
