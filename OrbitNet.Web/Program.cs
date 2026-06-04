var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Agregar HttpClientFactory para comunicacion entre puertos
builder.Services.AddHttpClient();

// Configurar CORS para permitir comunicacion entre puertos 5000 y 5001
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost5000", policy =>
    {
            policy.WithOrigins("http://localhost:5000", "http://localhost:5001")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
    });
});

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

// Usar CORS
app.UseCors("AllowLocalPorts");

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Carga}/{action=Index}/{id?}");

app.Run();
