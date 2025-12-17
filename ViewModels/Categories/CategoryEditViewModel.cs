using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CareLink.ViewModels.Categories;

public class CategoryEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Category Name is required")]
    [StringLength(200, ErrorMessage = "Category Name cannot exceed 200 characters")]
    [Display(Name = "Category Name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category Type is required")]
    [Display(Name = "Category Type")]
    public int CategoryTypeId { get; set; }

    // SelectList for dropdown
    public IEnumerable<SelectListItem> CategoryTypes { get; set; } = new List<SelectListItem>();
}
