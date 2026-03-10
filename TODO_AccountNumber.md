# TODO: Add Account Number to Account

## Steps:
- [x] 1. Add AccountNumber property to Core/Domain/Entity/Account.cs
- [x] 2. Update DTOs in Core/Application/DTO/AccountDto.cs
- [x] 3. Update AccountService in Core/Application/Service/AccountService.cs
- [x] 4. Update AddAccountDialog in Web/Components/Pages/AddAccountDialog.razor
- [x] 5. Update Accounts.razor in Web/Components/Pages/Accounts.razor
- [ ] 6. Run SQL script to fix NULL values in AccountNumber column (AddAccountNumberColumn.sql)

# TODO: Add ASP.NET Core Identity

## Steps:
- [x] 1. Add Microsoft.AspNetCore.Identity.EntityFrameworkCore package to Domain.csproj
- [x] 2. Update User entity to inherit from IdentityUser
- [x] 3. Update ApplicationDbContext to inherit from IdentityDbContext
- [x] 4. Update Program.cs to add Identity services with password configuration
- [x] 5. Create Login.razor page
- [x] 6. Update RegisterUser.razor to use Identity
- [x] 7. Update NavMenu.razor with Login/Logout functionality
- [ ] 8. Run database migrations to create Identity tables

