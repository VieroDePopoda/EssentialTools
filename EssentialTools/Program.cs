using EssentialTools.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IValueCalculator, LinqValueCalculator>();
builder.Services.AddScoped<IDiscountHelper>(provider => ActivatorUtilities.CreateInstance<DefaultDiscountHelper>(provider, 50m));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Error");
}
app.UseStaticFiles();

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}");

app.UseAuthorization();

app.Run();
