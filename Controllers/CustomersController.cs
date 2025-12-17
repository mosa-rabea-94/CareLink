using CareLink.Repositories.Interfaces;
using CareLink.ViewModels.Customers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CareLink.Controllers;

public class CustomersController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public CustomersController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: Customers
    public async Task<IActionResult> Index()
    {
        var customers = await _unitOfWork.Customers.GetAllWithDetailsAsync();

        var viewModel = customers.Select(c => new CustomerIndexViewModel
        {
            Id = c.Id,
            FullName = c.FullName,
            CustomerTypeName = c.CustomerType.Name,
            Email = c.Email,
            Phone = c.Phone,
            Age = c.Age,
            GenderName = c.Gender.Name,
            CreationDate = c.CreationDate,
            LinkedCategoriesCount = c.CustomerCategoryLinks.Count
        }).ToList();

        return View(viewModel);
    }

    // GET: Customers/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var customer = await _unitOfWork.Customers.GetByIdWithDetailsAsync(id.Value);

        if (customer == null)
        {
            return NotFound();
        }

        var viewModel = new CustomerDetailsViewModel
        {
            Id = customer.Id,
            FullName = customer.FullName,
            CustomerTypeName = customer.CustomerType.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            Age = customer.Age,
            GenderName = customer.Gender.Name,
            CreationDate = customer.CreationDate,
            LinkedCategories = customer.CustomerCategoryLinks.Select(ccl => new CustomerCategoryViewModel
            {
                CategoryId = ccl.CategoryId,
                CategoryName = ccl.Category.Name,
                CategoryTypeName = ccl.Category.CategoryType.Name,
                LinkedDate = ccl.CreationDate
            }).ToList()
        };

        return View(viewModel);
    }

    // GET: Customers/Create
    public async Task<IActionResult> Create()
    {
        var viewModel = new CustomerCreateViewModel
        {
            Genders = await GetGenderSelectListAsync(),
            CustomerTypes = await GetCustomerTypeSelectListAsync()
        };

        return View(viewModel);
    }

    // POST: Customers/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CustomerCreateViewModel viewModel)
    {
        if (ModelState.IsValid)
        {
            var customer = new Data.Entities.Customer
            {
                FullName = viewModel.FullName,
                CustomerTypeId = viewModel.CustomerTypeId,
                Email = viewModel.Email,
                Phone = viewModel.Phone,
                Age = viewModel.Age,
                GenderId = viewModel.GenderId,
                CreationDate = DateTime.Now
            };

            await _unitOfWork.Customers.AddAsync(customer);
            await _unitOfWork.SaveChangesAsync();

            TempData["SuccessMessage"] = "Customer created successfully!";
            return RedirectToAction(nameof(Index));
        }

        viewModel.Genders = await GetGenderSelectListAsync();
        viewModel.CustomerTypes = await GetCustomerTypeSelectListAsync();
        return View(viewModel);
    }

    // GET: Customers/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var customer = await _unitOfWork.Customers.GetByIdAsync(id.Value);

        if (customer == null)
        {
            return NotFound();
        }

        var viewModel = new CustomerEditViewModel
        {
            Id = customer.Id,
            FullName = customer.FullName,
            CustomerTypeId = customer.CustomerTypeId,
            Email = customer.Email,
            Phone = customer.Phone,
            Age = customer.Age,
            GenderId = customer.GenderId,
            CreationDate = customer.CreationDate,
            Genders = await GetGenderSelectListAsync(),
            CustomerTypes = await GetCustomerTypeSelectListAsync()
        };

        return View(viewModel);
    }

    // POST: Customers/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CustomerEditViewModel viewModel)
    {
        if (id != viewModel.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var customer = await _unitOfWork.Customers.GetByIdAsync(id);

                if (customer == null)
                {
                    return NotFound();
                }

                customer.FullName = viewModel.FullName;
                customer.CustomerTypeId = viewModel.CustomerTypeId;
                customer.Email = viewModel.Email;
                customer.Phone = viewModel.Phone;
                customer.Age = viewModel.Age;
                customer.GenderId = viewModel.GenderId;

                _unitOfWork.Customers.Update(customer);
                await _unitOfWork.SaveChangesAsync();

                TempData["SuccessMessage"] = "Customer updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Unable to save changes. Try again.");
            }
        }

        viewModel.Genders = await GetGenderSelectListAsync();
        viewModel.CustomerTypes = await GetCustomerTypeSelectListAsync();
        return View(viewModel);
    }

    // GET: Customers/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var customer = await _unitOfWork.Customers.GetByIdWithDetailsAsync(id.Value);

        if (customer == null)
        {
            return NotFound();
        }

        var viewModel = new CustomerDetailsViewModel
        {
            Id = customer.Id,
            FullName = customer.FullName,
            CustomerTypeName = customer.CustomerType.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            Age = customer.Age,
            GenderName = customer.Gender.Name,
            CreationDate = customer.CreationDate,
            LinkedCategories = customer.CustomerCategoryLinks.Select(ccl => new CustomerCategoryViewModel
            {
                CategoryId = ccl.CategoryId,
                CategoryName = ccl.Category.Name,
                CategoryTypeName = ccl.Category.CategoryType.Name,
                LinkedDate = ccl.CreationDate
            }).ToList()
        };

        return View(viewModel);
    }

    // POST: Customers/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer == null)
            {
                return NotFound();
            }

            _unitOfWork.Customers.Remove(customer);
            await _unitOfWork.SaveChangesAsync();

            TempData["SuccessMessage"] = "Customer deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = "Unable to delete customer. Please try again.";
            return RedirectToAction(nameof(Delete), new { id });
        }
    }

    #region Helper Methods

    private async Task<IEnumerable<SelectListItem>> GetGenderSelectListAsync()
    {
        var genders = await _unitOfWork.Genders.GetAllAsync();
        return genders.Select(g => new SelectListItem
        {
            Value = g.Id.ToString(),
            Text = g.Name
        });
    }

    private async Task<IEnumerable<SelectListItem>> GetCustomerTypeSelectListAsync()
    {
        var customerTypes = await _unitOfWork.CustomerTypes.GetAllAsync();
        return customerTypes.Select(ct => new SelectListItem
        {
            Value = ct.Id.ToString(),
            Text = ct.Name
        });
    }

    #endregion
}
