using CareLink.Repositories.Interfaces;
using CareLink.ViewModels.Categories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CareLink.Controllers;

public class CategoriesController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoriesController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: Categories
    public async Task<IActionResult> Index()
    {
        var categories = await _unitOfWork.Categories.GetAllWithDetailsAsync();

        var viewModel = categories.Select(c => new CategoryIndexViewModel
        {
            Id = c.Id,
            Name = c.Name,
            CategoryTypeName = c.CategoryType.Name,
            LinkedCustomersCount = c.CustomerCategoryLinks.Count
        }).ToList();

        return View(viewModel);
    }

    // GET: Categories/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var category = await _unitOfWork.Categories.GetByIdWithDetailsAsync(id.Value);

        if (category == null)
        {
            return NotFound();
        }

        var viewModel = new CategoryDetailsViewModel
        {
            Id = category.Id,
            Name = category.Name,
            CategoryTypeName = category.CategoryType.Name,
            LinkedCustomers = category.CustomerCategoryLinks.Select(ccl => new CategoryCustomerViewModel
            {
                CustomerId = ccl.CustomerId,
                CustomerName = ccl.Customer.FullName,
                CustomerTypeName = ccl.Customer.CustomerType.Name,
                LinkedDate = ccl.CreationDate
            }).ToList()
        };

        return View(viewModel);
    }

    // GET: Categories/Create
    public async Task<IActionResult> Create()
    {
        var viewModel = new CategoryCreateViewModel
        {
            CategoryTypes = await GetCategoryTypeSelectListAsync()
        };

        return View(viewModel);
    }

    // POST: Categories/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryCreateViewModel viewModel)
    {
        if (ModelState.IsValid)
        {
            var category = new Data.Entities.Category
            {
                Name = viewModel.Name,
                CategoryTypeId = viewModel.CategoryTypeId
            };

            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();

            TempData["SuccessMessage"] = "Category created successfully!";
            return RedirectToAction(nameof(Index));
        }

        viewModel.CategoryTypes = await GetCategoryTypeSelectListAsync();
        return View(viewModel);
    }

    // GET: Categories/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var category = await _unitOfWork.Categories.GetByIdAsync(id.Value);

        if (category == null)
        {
            return NotFound();
        }

        var viewModel = new CategoryEditViewModel
        {
            Id = category.Id,
            Name = category.Name,
            CategoryTypeId = category.CategoryTypeId,
            CategoryTypes = await GetCategoryTypeSelectListAsync()
        };

        return View(viewModel);
    }

    // POST: Categories/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryEditViewModel viewModel)
    {
        if (id != viewModel.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var category = await _unitOfWork.Categories.GetByIdAsync(id);

                if (category == null)
                {
                    return NotFound();
                }

                category.Name = viewModel.Name;
                category.CategoryTypeId = viewModel.CategoryTypeId;

                _unitOfWork.Categories.Update(category);
                await _unitOfWork.SaveChangesAsync();

                TempData["SuccessMessage"] = "Category updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Unable to save changes. Try again.");
            }
        }

        viewModel.CategoryTypes = await GetCategoryTypeSelectListAsync();
        return View(viewModel);
    }

    // GET: Categories/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var category = await _unitOfWork.Categories.GetByIdWithDetailsAsync(id.Value);

        if (category == null)
        {
            return NotFound();
        }

        var viewModel = new CategoryDetailsViewModel
        {
            Id = category.Id,
            Name = category.Name,
            CategoryTypeName = category.CategoryType.Name,
            LinkedCustomers = category.CustomerCategoryLinks.Select(ccl => new CategoryCustomerViewModel
            {
                CustomerId = ccl.CustomerId,
                CustomerName = ccl.Customer.FullName,
                CustomerTypeName = ccl.Customer.CustomerType.Name,
                LinkedDate = ccl.CreationDate
            }).ToList()
        };

        return View(viewModel);
    }

    // POST: Categories/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            _unitOfWork.Categories.Remove(category);
            await _unitOfWork.SaveChangesAsync();

            TempData["SuccessMessage"] = "Category deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = "Unable to delete category. It may be linked to customers.";
            return RedirectToAction(nameof(Delete), new { id });
        }
    }

    #region Helper Methods

    private async Task<IEnumerable<SelectListItem>> GetCategoryTypeSelectListAsync()
    {
        var categoryTypes = await _unitOfWork.CategoryTypes.GetAllAsync();
        return categoryTypes.Select(ct => new SelectListItem
        {
            Value = ct.Id.ToString(),
            Text = ct.Name
        });
    }

    #endregion
}
