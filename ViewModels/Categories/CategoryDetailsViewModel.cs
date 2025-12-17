using System.ComponentModel.DataAnnotations;

namespace CareLink.ViewModels.Categories;

public class CategoryDetailsViewModel
{
    public int Id { get; set; }

    [Display(Name = "Category Name")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Category Type")]
    public string CategoryTypeName { get; set; } = string.Empty;

    [Display(Name = "Linked Customers")]
    public List<CategoryCustomerViewModel> LinkedCustomers { get; set; } = new();
}

public class CategoryCustomerViewModel
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerTypeName { get; set; } = string.Empty;
    public DateTime LinkedDate { get; set; }
}
