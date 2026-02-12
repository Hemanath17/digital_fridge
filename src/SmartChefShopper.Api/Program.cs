using Microsoft.AspNetCore.RateLimiting;
using SmartChefShopper.Api.Data;
using SmartChefShopper.Api.Data.Repositories;
using SmartChefShopper.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Smart Chef & Shopper API",
        Version = "v1",
        Description = "A zero-waste kitchen assistant API for tracking inventory and generating smart shopping lists"
    });
});

// Database (MySQL) + Dapper repositories
builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection(DatabaseOptions.SectionName));
builder.Services.Configure<GeminiOptions>(builder.Configuration.GetSection(GeminiOptions.SectionName));
builder.Services.AddSingleton<IDbConnectionFactory, MySqlConnectionFactory>();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<IRecipeRepository, RecipeRepository>();
builder.Services.AddScoped<IGapAnalysisService, GapAnalysisService>();
builder.Services.AddHttpClient<IGeminiClient, GeminiClient>();
builder.Services.AddScoped<IKitchenAssistantService, KitchenAssistantService>();
builder.Services.AddScoped<IAiRecipeService, AiRecipeService>();

// Configure CORS for frontend access
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5000", "https://localhost:5001")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Basic rate limiting to protect AI endpoints
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("AiLimiter", limiterOptions =>
    {
        limiterOptions.Window = TimeSpan.FromSeconds(30);
        limiterOptions.PermitLimit = 10;
        limiterOptions.QueueLimit = 0;
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Smart Chef & Shopper API v1");
        c.RoutePrefix = "swagger";
    });
}

// Enable static files from wwwroot
app.UseStaticFiles();

// Enable CORS
app.UseCors("AllowFrontend");

// Rate limiting
app.UseRateLimiter();

// Map controllers (API Controllers, not minimal APIs)
app.MapControllers().RequireRateLimiting("AiLimiter");

// Default route to serve index.html
app.MapFallbackToFile("index.html");

app.Run();

