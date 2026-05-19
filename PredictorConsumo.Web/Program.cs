using PredictorConsumo.Core.Interfaces;
using PredictorConsumo.Core.Services;
using PredictorConsumo.Core.Services.Algorithms;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<IAppStateService, AppStateService>();

// 2. Register all 4 Prediction Algorithms (Using Scoped so they instantiate when a web request needs them)
builder.Services.AddScoped<IPredictionAlgorithm, SmaAlgorithm>();
builder.Services.AddScoped<IPredictionAlgorithm, LinearRegressionAlgorithm>();
builder.Services.AddScoped<IPredictionAlgorithm, PercentageVariationAlgorithm>();
builder.Services.AddScoped<IPredictionAlgorithm, TrendDetectionAlgorithm>();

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
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
