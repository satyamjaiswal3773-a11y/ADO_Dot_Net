using BusinessAccessLayer.Repositery.Contract;
using BusinessAccessLayer.Repositery.Services;
using CommonLayer.Models;
using DataAccessLayer.Operation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
MyConnect.MyConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddTransient<CustomerData>();
builder.Services.AddTransient<MyConnection>();
builder.Services.AddTransient<ICustomer,CustomerService>();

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

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Customer}/{action=Index}/{id?}");

app.Run();
