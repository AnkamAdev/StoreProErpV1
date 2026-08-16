using Microsoft.Extensions.DependencyInjection;
using StoreProERP.Services.Authentication;
using StoreProERP.Services.Brands;
using StoreProERP.Services.Categories;
using StoreProERP.Services.Customers;
using StoreProERP.Services.Implementations;
using StoreProERP.Services.Initialization;
using StoreProERP.Services.Interfaces;
using StoreProERP.Services.Products;
using StoreProERP.Services.Purchases;
using StoreProERP.Services.Sales;

namespace StoreProERP.Services.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddStoreProServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthenticationService, AuthenticationService>();

        services.AddScoped<IDatabaseSeeder, DatabaseSeeder>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<IUnitService, UnitService>();
        services.AddScoped<IBrandService, BrandService>();
        services.AddScoped<IPurchaseService, PurchaseService>();
        services.AddScoped<ISaleService, SaleService>();
        services.AddScoped<ISalesReturnService, SalesReturnService>();
        services.AddScoped<IPurchaseReturnService, PurchaseReturnService>();
        services.AddScoped<IStockMovementService, StockMovementService>();

        return services;
    }
}
