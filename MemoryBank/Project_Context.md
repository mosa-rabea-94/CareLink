# CareLink Project - Memory Bank

## 📋 Project Overview

**Project Name:** CareLink  
**Framework:** ASP.NET Core MVC (.NET 9.0)  
**Database:** SQL Server (LocalDB)  
**ORM:** Entity Framework Core 9.0  
**Architecture:** Repository Pattern with Unit of Work  
**UI Template:** Sneat Bootstrap 5 Admin Template

### Purpose
CareLink is a customer relationship management system designed to link customers with various healthcare and wellness service categories. It manages customer information, service categories, and maintains many-to-many relationships between customers and their assigned service categories.

---

## 🗂️ Database Schema

### Core Entities

#### Customers Table
- **Id** (PK, int)
- **FullName** (string, required, max 200)
- **CustomerTypeId** (FK → CustomerType)
- **Email** (string, required, max 200, indexed)
- **Phone** (string, required, max 20, indexed)
- **Age** (int, required, 1-150)
- **GenderId** (FK → Gender)
- **CreationDate** (DateTime, required, indexed)

#### Category Table
- **Id** (PK, int)
- **Name** (string, required, max 200, indexed)
- **CategoryTypeId** (FK → CategoryType)

#### CustomerCategoryLink Table (Many-to-Many)
- **Id** (PK, int)
- **CustomerId** (FK → Customers, cascade delete)
- **CategoryId** (FK → Category, cascade delete)
- **CreationDate** (DateTime, required, indexed)
- **Unique Index:** (CustomerId, CategoryId) to prevent duplicates

### Lookup Tables

#### Gender
- Id, Name (max 50, unique)
- Seeded: Male, Female, Other

#### CustomerType
- Id, Name (max 100, unique)
- Seeded: Individual, Corporate, VIP, Regular

#### CategoryType
- Id, Name (max 100, unique)
- Seeded: Healthcare, Wellness, Emergency, Support

### Seeded Categories
- **Healthcare:** Primary Care, Specialist Care, Mental Health
- **Wellness:** Nutrition, Fitness, Preventive Care
- **Emergency:** 24/7 Hotline, Emergency Response
- **Support:** Home Care, Transportation, Medical Equipment

---

## 🏗️ Architecture

### Project Structure

```
/Data
  /Entities              - Entity classes with navigation properties
  /Configurations        - Fluent API configurations
  ApplicationDbContext.cs

/Repositories
  /Interfaces            - Repository interfaces
  /Implementations       - Repository implementations
  
/ViewModels
  /Customers            - Customer ViewModels
  /Categories           - Category ViewModels
  /CustomerCategoryLinks - Link ViewModels

/Controllers
  CustomersController.cs
  CategoriesController.cs
  CustomerCategoryLinksController.cs
  AuthController.cs
  HomeController.cs

/Views
  /Customers            - CRUD views for customers
  /Categories           - CRUD views for categories
  /CustomerCategoryLinks - Link management views
  /Shared               - Layout, menu, partials
  /Auth                 - Login, register, forgot password
  /Home                 - Landing page

/_TemplateReference     - Original template examples
```

### Design Patterns

#### Repository Pattern
- **IRepository<T>**: Generic repository interface with common CRUD operations
- **Specialized Repositories**: ICustomerRepository, ICategoryRepository, etc.
- **Benefits**: Abstraction over data access, testability, separation of concerns

#### Unit of Work Pattern
- **IUnitOfWork**: Coordinates work of multiple repositories
- **Transaction Support**: BeginTransaction, Commit, Rollback
- **Single SaveChanges**: Ensures atomicity across multiple operations

#### ViewModel Pattern
- **Separation**: Never expose entities directly to views
- **Validation**: Data annotations on ViewModels
- **SelectLists**: Prepared dropdown data for forms

---

## 🔗 Entity Relationships

### One-to-Many Relationships
1. **Gender → Customers**: One gender can have many customers
2. **CustomerType → Customers**: One customer type can have many customers
3. **CategoryType → Categories**: One category type can have many categories

### Many-to-Many Relationship
**Customers ↔ Categories** (via CustomerCategoryLink):
- One customer can have multiple categories
- One category can be assigned to multiple customers
- Unique constraint prevents duplicate links
- Cascade delete on both sides

### Delete Behavior
- **Lookup Tables → Entities**: Restrict (prevents deletion if in use)
- **CustomerCategoryLink → Customer/Category**: Cascade (deletes links when parent deleted)

---

## 💾 Data Access Patterns

### Common LINQ Queries

#### Get Customer with All Details
```csharp
await _context.Customers
    .Include(c => c.Gender)
    .Include(c => c.CustomerType)
    .Include(c => c.CustomerCategoryLinks)
        .ThenInclude(ccl => ccl.Category)
            .ThenInclude(cat => cat.CategoryType)
    .FirstOrDefaultAsync(c => c.Id == id);
```

#### Get Category with Linked Customers
```csharp
await _context.Categories
    .Include(c => c.CategoryType)
    .Include(c => c.CustomerCategoryLinks)
        .ThenInclude(ccl => ccl.Customer)
    .FirstOrDefaultAsync(c => c.Id == id);
```

#### Check if Link Exists
```csharp
await _context.CustomerCategoryLinks
    .AnyAsync(ccl => ccl.CustomerId == customerId && ccl.CategoryId == categoryId);
```

#### Search Customers
```csharp
await _context.Customers
    .Where(c => c.FullName.Contains(searchTerm) || 
               c.Email.Contains(searchTerm) || 
               c.Phone.Contains(searchTerm))
    .ToListAsync();
```

---

## 🎨 UI Template Rules

### Layout System
- **Base Layout**: _CommonMasterLayout.cshtml
- **Content Layout**: _ContentNavbarLayout.cshtml (vertical menu + navbar)
- **Menu**: Views/Shared/Sections/Menu/_VerticalMenu.cshtml

### Bootstrap 5 Classes
- **Cards**: `card`, `card-body`, `card-header`
- **Buttons**: `btn btn-primary`, `btn btn-danger`, `btn btn-sm`
- **Forms**: `form-control`, `form-label`, `mb-3`
- **Tables**: `table table-hover`, `table-responsive`
- **Icons**: `bx bx-[icon-name]` (Boxicons)

### Color Scheme
- **Primary**: Blue (#696cff)
- **Success**: Green
- **Danger**: Red
- **Warning**: Yellow
- **Text**: Body text uses default Bootstrap colors

---

## 🎯 CRUD Operation Patterns

### Standard Controller Actions

#### Index (List)
- **Purpose**: Display all records in a table
- **ViewModel**: CollectionViewModel (e.g., CustomerIndexViewModel)
- **Repository**: GetAllWithDetailsAsync()
- **View**: Table with search, filter, actions

#### Details (View)
- **Purpose**: Display single record with full details
- **ViewModel**: DetailsViewModel
- **Repository**: GetByIdWithDetailsAsync(id)
- **View**: Card layout with read-only fields

#### Create (New)
- **GET**: Load form with SelectLists
- **POST**: Validate, save, redirect to Index
- **ViewModel**: CreateViewModel with SelectLists
- **Validation**: Data annotations, ModelState

#### Edit (Update)
- **GET**: Load existing data with SelectLists
- **POST**: Validate, update, save, redirect
- **ViewModel**: EditViewModel with SelectLists
- **Anti-forgery**: [ValidateAntiForgeryToken]

#### Delete (Remove)
- **GET**: Show confirmation page
- **POST**: Delete, redirect to Index
- **Cascade**: Handled by EF Core configuration
- **Constraint Violations**: Try-catch for FK violations

---

## 🔐 Validation Rules

### Customer
- **FullName**: Required, max 200 characters
- **Email**: Required, valid email format, max 200
- **Phone**: Required, valid phone format, max 20
- **Age**: Required, 1-150 range
- **Gender**: Required (FK)
- **CustomerType**: Required (FK)

### Category
- **Name**: Required, max 200 characters
- **CategoryType**: Required (FK)

### CustomerCategoryLink
- **CustomerId**: Required
- **CategoryId**: Required
- **Unique**: No duplicate customer-category pairs

---

## 🚀 Key Features

### Customer Management
- Full CRUD operations
- Search by name, email, phone
- Filter by customer type
- View linked categories
- Track creation date

### Category Management
- Full CRUD operations
- Organize by category type
- View linked customers
- Prevent deletion if linked

### Link Management
- Assign multiple categories to customer
- Prevent duplicate links
- View all links
- Remove links
- Cascade delete with customer/category

---

## 🔧 Configuration

### Connection String
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CareLinkDb;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
}
```

### Dependency Injection
```csharp
services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

services.AddScoped<IUnitOfWork, UnitOfWork>();
services.AddScoped<ICustomerRepository, CustomerRepository>();
// ... other repositories
```

---

## 📦 Migrations

### Create Initial Migration
```bash
Add-Migration InitialCreate
Update-Database
```

### Add New Migration
```bash
Add-Migration [MigrationName]
Update-Database
```

### Rollback
```bash
Update-Database [PreviousMigrationName]
Remove-Migration
```

---

## 🧪 Testing Scenarios

### Customer Creation
1. Create customer with all required fields
2. Validate email and phone formats
3. Check age range validation
4. Ensure creation date is set

### Category Linking
1. Link multiple categories to customer
2. Prevent duplicate links
3. Remove links
4. Delete customer (cascade delete links)

### Search and Filter
1. Search customers by name
2. Search customers by email
3. Filter customers by type
4. View categories by type

---

## 📌 Naming Conventions

### Entities
- Singular names (Customer, Category, Gender)
- PascalCase for properties
- Suffix "Id" for foreign keys

### ViewModels
- EntityNameActionViewModel (CustomerCreateViewModel)
- Clear, descriptive names
- Match entity names where possible

### Repositories
- Interface: IEntityNameRepository
- Implementation: EntityNameRepository
- Methods: Async suffix for async methods

### Controllers
- Plural entity names (CustomersController)
- Standard action names (Index, Details, Create, Edit, Delete)

---

## 🎓 Best Practices Applied

1. **Async/Await**: All database operations are asynchronous
2. **Dependency Injection**: Constructor injection throughout
3. **Repository Pattern**: Abstract data access layer
4. **ViewModels**: Separation of concerns, no entities in views
5. **Validation**: Data annotations and ModelState validation
6. **Security**: Anti-forgery tokens, input validation
7. **Navigation Properties**: Full EF Core relationship support
8. **Indexes**: Performance optimization on commonly queried fields
9. **Transactions**: Unit of Work for multi-operation consistency
10. **Seed Data**: Initial data for lookup tables

---

## 🔮 Future Expansion Considerations

### Potential Enhancements
- **Authentication**: User accounts and roles
- **Authorization**: Role-based access control
- **Audit Trail**: Track changes to records
- **Soft Delete**: Mark as deleted instead of removing
- **Pagination**: For large datasets
- **Export**: CSV/Excel export functionality
- **Advanced Search**: Complex filtering and sorting
- **Reports**: Dashboard with analytics
- **File Upload**: Customer documents/photos
- **API**: RESTful API for mobile apps

### Database Extensions
- **CustomerNotes**: Additional customer information
- **CategoryPricing**: Pricing for different categories
- **Appointments**: Schedule customer appointments
- **ActivityLog**: Track user actions
- **Notifications**: Email/SMS notifications

---

## 📝 Notes

- This project uses .NET 9.0 (can be adapted to .NET 8)
- LocalDB is used for development; change connection string for production
- All lookup tables are seeded in ApplicationDbContext
- Template reference files are preserved in `_TemplateReference/` folder
- Menu is dynamically built in `_VerticalMenu.cshtml`

---

**Last Updated:** December 17, 2025  
**Version:** 1.0  
**Created By:** AI Assistant for CareLink Project
