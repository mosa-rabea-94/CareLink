using System.ComponentModel.DataAnnotations;

namespace CareLink.ViewModels.Categories;

public class CategoryIndexViewModel
{
    public int Id { get; set; }

    [Display(Name = "Category Name")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Category Type")]
    public string CategoryTypeName { get; set; } = string.Empty;

    [Display(Name = "Linked Customers")]
    public int LinkedCustomersCount { get; set; }
}
