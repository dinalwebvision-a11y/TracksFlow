using WEBIXAProduct.Repository;
using WEBIXAProduct.Repository.IRepository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<ISuperAdminRepository, SuperAdminRepository>();
builder.Services.AddScoped<IModuleRepository, ModuleRepository>();
builder.Services.AddScoped<ICouponRepository, CouponRepository>();
builder.Services.AddScoped<IMonthRepository, MonthRepository>();
builder.Services.AddScoped<IYearRepository, YearRepository>();
builder.Services.AddScoped<IPartnerRepository, PartnerRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ISalesPartyRepository, SalesPartyRepository>();
builder.Services.AddScoped<ISalesTeamRepository, SalesTeamRepository>();
builder.Services.AddScoped<ITargetRepository, TargetRepository>();
builder.Services.AddScoped<IPaymentTargetRepository, PaymentTargetRepository>();
builder.Services.AddScoped<IPaymentTeamRepository, PaymentTeamRepository>();
builder.Services.AddScoped<ITypeRepository, TypeRepository>();
builder.Services.AddScoped<IIncomeEntryRepository, IncomeEntryRepository>();
builder.Services.AddScoped<ITeamPanelRepository, TeamPanelRepository>();
builder.Services.AddScoped<IAddSalesPartyByTeamRepository, AddSalesPartyByTeamRepository>();
builder.Services.AddScoped<IDailySalesRepository, DailySalesRepository>();
builder.Services.AddScoped<IDailyPaymentRepository, DailyPaymentRepository>();
builder.Services.AddScoped<IPartnerAddCustomerReository, PartnerAddCustomerReository>();
builder.Services.AddScoped<IPartnerPanelRepository, PartnerPanelRepository>();
builder.Services.AddScoped<IDailyRitualsRepository, DailyRitualsRepository>();
builder.Services.AddScoped<ITeamDailyRitualsRepository, TeamDailyRitualsRepository>();
builder.Services.AddScoped<ITeamSideRepository, TeamSideRepository>();
builder.Services.AddScoped<IMainRepository, MainRepository>();
builder.Services.AddScoped<INewsRepository, NewsRepository>();
builder.Services.AddScoped<ISalesModulereportRepository, SalesModulereportRepository>();
builder.Services.AddScoped<IPaymentModulereportRepository, PaymentModulereportRepository>();
builder.Services.AddScoped<IAccountModuleReportRepository, AccountModuleReportRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IUpdateCustomerRepository, UpdateCustomerRepository>();
builder.Services.AddScoped<IBirthdayRepository, BirthdayRepository>();



builder.Services.AddSession();                 // ? Add this line
builder.Services.AddDistributedMemoryCache();  // ? Required for session
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Main}/{action=Home}/{id?}");


app.Run();
