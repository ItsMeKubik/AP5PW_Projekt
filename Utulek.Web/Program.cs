using Microsoft.EntityFrameworkCore;
using Utulek.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("MySQL");
var serverVersion = ServerVersion.AutoDetect(connectionString);
builder.Services.AddDbContext<UtulekDbContext>(optionBuilder => optionBuilder.UseMySql(connectionString,serverVersion));


builder.Services.AddScoped(typeof(Utulek.Infrastructure.Repositories.IRepository<>), typeof(Utulek.Infrastructure.Repositories.Repository<>));
builder.Services.AddScoped<Utulek.Application.Interfaces.IAnimalService, Utulek.Application.Services.AnimalService>();
builder.Services.AddScoped<Utulek.Application.Interfaces.ICarouselService, Utulek.Application.Services.CarouselService>();
builder.Services.AddScoped<Utulek.Application.Interfaces.ICategoryService, Utulek.Application.Services.CategoryService>();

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

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{Action=Index}/{id?}")
    .WithStaticAssets();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
