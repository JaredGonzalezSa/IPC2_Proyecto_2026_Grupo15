using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using OrbitNet.Core;
using System.Globalization;
using OrbitNet.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews() 
// MVC controllers con soporte para localizacion
    .AddViewLocalization()
    .AddDataAnnotationsLocalization();

// Registro de servicios de localizacion (i18n)
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new []
    {
        new CultureInfo("es"),
        new CultureInfo("en")
    };

    options.DefaultRequestCulture = new RequestCulture("es");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

// El motor se registra como singleton para mantener su estado entre requests
builder.Services.AddSingleton<MotorSimulador>();  

// HttpClient para futuras integraciones con servicios externos
builder.Services.AddHttpClient();
builder.Services.AddScoped<RelayClientService>();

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

// Middleware de localización para procesar la cultura de cada request
var localizationOptions = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
if (localizationOptions != null)
{
    app.UseRequestLocalization(localizationOptions.Value);
}

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
