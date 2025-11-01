using IMS.WebApp.Data;
using IMS.WebApp.Services.Interfaces;
using IMS.WebApp.Services.Implementations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options => {
    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Add MVC services
builder.Services.AddControllersWithViews();

// Add IMS DbContext
builder.Services.AddDbContext<IMSContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("InventoryManagement"), 
        b => b.MigrationsAssembly("IMS.WebApp"));
});

//DI repositories
builder.Services.AddTransient<IInventoryRepository, InventoryRepository>();
builder.Services.AddTransient<IProductRepository, ProductRepository>();
builder.Services.AddTransient<IInventoryTransactionRepository, InventoryTransactionRepository>();
builder.Services.AddTransient<IProductTransactionRepository, ProductTransactionRepository>();
builder.Services.AddTransient<IProductCostCalculationRepository, ProductCostCalculationRepository>();
builder.Services.AddTransient<IInventoryCostLayerRepository, InventoryCostLayerRepository>();

//DI use cases
builder.Services.AddTransient<IViewInventoriesByNameUseCase, IMS.WebApp.Services.Implementations.Inventories.ViewInventoriesByNameUseCase>();
builder.Services.AddTransient<IViewInventoryByIdUseCase, IMS.WebApp.Services.Implementations.Inventories.ViewInventoryByIdUseCase>();
builder.Services.AddTransient<IAddInventoryUseCase, IMS.WebApp.Services.Implementations.Inventories.AddInventoryUseCase>();
builder.Services.AddTransient<IEditInventoryUseCase, IMS.WebApp.Services.Implementations.Inventories.EditInventoryUseCase>();

builder.Services.AddTransient<IViewProductsByNameUseCase, IMS.WebApp.Services.Implementations.Products.ViewProductsByNameUseCase>();
builder.Services.AddTransient<IAddProductUseCase, IMS.WebApp.Services.Implementations.Products.AddProductUseCase>();
builder.Services.AddTransient<IViewProductByIdUseCase, IMS.WebApp.Services.Implementations.Products.ViewProductByIdUseCase>();
builder.Services.AddTransient<IEditProductUseCase, IMS.WebApp.Services.Implementations.Products.EditProductUseCase>();
builder.Services.AddTransient<IDeleteProductUseCase, IMS.WebApp.Services.Implementations.Products.DeleteProductUseCase>();
builder.Services.AddTransient<IPurchaseInventoryUseCase, IMS.WebApp.Services.Implementations.Activities.PurchaseInventoryUseCase>();
builder.Services.AddTransient<IValidateEnoughInventoriesForProducingUseCase, IMS.WebApp.Services.Implementations.Validations.ValidateEnoughInventoriesForProducingUseCase>();
builder.Services.AddTransient<IProduceProductUseCase, IMS.WebApp.Services.Implementations.Activities.ProduceProductUseCase>();
builder.Services.AddTransient<ISellProductUseCase, IMS.WebApp.Services.Implementations.Activities.SellProductUseCase>();
builder.Services.AddTransient<ISearchInventoryTransactionsUseCase, IMS.WebApp.Services.Implementations.Reports.SearchInventoryTransactionsUseCase>();
builder.Services.AddTransient<ISearchProductTransactionsUseCase, IMS.WebApp.Services.Implementations.Reports.SearchProductTransactionsUseCase>();

//DI cost calculation use cases
builder.Services.AddTransient<IManageInventoryCostLayersUseCase, IMS.WebApp.Services.Implementations.CostCalculation.ManageInventoryCostLayersUseCase>();
builder.Services.AddTransient<ICalculateProductCostUseCase, IMS.WebApp.Services.Implementations.CostCalculation.CalculateProductCostUseCase>();
builder.Services.AddTransient<IViewProductCostReportUseCase, IMS.WebApp.Services.Implementations.Reports.ViewProductCostReportUseCase>();

var app = builder.Build();

// Ensure database is created and migrated
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<IMSContext>();
    context.Database.Migrate();
    
    var identityContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    identityContext.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
