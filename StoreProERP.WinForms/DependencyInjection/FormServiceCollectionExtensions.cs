using Microsoft.Extensions.DependencyInjection;
using StoreProERP.Forms;
using StoreProERP.Forms.Master;
using StoreProERP.Reports.Helpers;
using StoreProERP.Services.Users;

public static class FormServiceCollectionExtensions
{
    public static IServiceCollection AddStoreProForms(
        this IServiceCollection services)
    {
        services.AddTransient<LoginForm>();
        services.AddTransient<MainForm>();
        services.AddTransient<CategoryForm>();
        services.AddTransient<ProductForm>();
        services.AddTransient<CustomerForm>();
        services.AddTransient<SupplierForm>();
        services.AddTransient<UnitForm>();
        services.AddTransient<BrandForm>();
        services.AddTransient<PurchaseForm>();
        services.AddTransient<PurchaseListForm>();
        services.AddTransient<SalesForm>();
        services.AddTransient<SalesListForm>();
        services.AddTransient<ConnectionSettingsForm>();
        services.AddTransient<BackupDatabaseForm>();
        services.AddTransient<RestoreDatabaseForm>();
        services.AddTransient<StockOverviewForm>();
        services.AddTransient<SalesReturnForm>();
        services.AddTransient<PurchaseReturnForm>();
        services.AddTransient<PurchaseReturnsListForm>();
        services.AddTransient<SalesReturnsListForm>();
        services.AddTransient<StockMovementListForm>();
        services.AddTransient<IUserService, UserService>();
        services.AddTransient<UsersForm>();

        services.AddSingleton<InvoiceGenerator>();

        return services;
    }
}