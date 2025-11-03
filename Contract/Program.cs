using DataAccess.Data;
using DataAccess.Models;
using DataAccess.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")).EnableSensitiveDataLogging());

builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 3;
    options.Password.RequiredUniqueChars = 0;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;

}).AddEntityFrameworkStores<AppDbContext>();


// Add services to the container.
//builder.Services.AddControllersWithViews(options =>
//{
//    options.ModelBinderProviders.Insert(0, new PersianDateModelBinderProvider());
//});


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("DepartmentAccess", policy =>
    policy.RequireAssertion(context =>
    {
        var userDepartmentId = context.User.FindFirst("DepartmentId")?.Value;
        var isSuperAdmin = context.User.IsInRole("SuperAdmin");

        return isSuperAdmin || !string.IsNullOrEmpty(userDepartmentId);
    }));

    options.AddPolicy("DeleteRolePolicy", policy => policy.RequireClaim("Delete Role"));
    //options.AddPolicy("EditRolePolicy", policy => policy.RequireClaim("Edit Role","true"));
    options.AddPolicy("EditRolePolicy", policy => policy.RequireAssertion(context =>
    context.User.IsInRole("Admin") &&
    context.User.HasClaim(claim => claim.Type == "Edit Role" && claim.Value == "true") ||
    context.User.IsInRole("SuperAdmin")
        ));
});

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<ICustomersService, CustomersService>();
builder.Services.AddScoped<IContractService, ContractService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<ISupplementService, SupplementService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();
app.UseAuthentication();

app.MapStaticAssets();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}")
//    .WithStaticAssets();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "areas",
        pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
    );

    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}"
    ).WithStaticAssets();
});


//using (var scope = app.Services.CreateScope())
//{
//    await AppDbInitializer.SeedAsync(scope.ServiceProvider);
//}

app.Run();
