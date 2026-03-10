using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Infrastructure.Data;


using Infrastructure.Repositories;

using Core.Domain;
using Core.Application.Services;
using Core.Application;
using Microsoft.Identity.Client;
using System.Transactions;
using Core.Application.Abstractions;


namespace Infrastructure.DependencyInjection
{
    public static class ServiceContainer
    {
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
           services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            
            
            
            
            // // Register Application Services
           
           services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<IFinancialReportService, FinancialReportService>(); // Ensure this interface exists
            services.AddScoped<ILedgerServices, LedgerService>(); // Ensure this interface exists
            services.AddScoped<IBudgetService, BudgetService>();
            
            return services;
    }
    }
}

