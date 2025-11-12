using Microsoft.Extensions.Options;
using WebAPI.Data;
using WebAPI.Models;
using WebAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5000", "https://localhost:7000");

// Add services to the container.
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<ApplicationDbContext>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.Configure<MyApplicationConfig>(builder.Configuration.GetSection("MyApplicationConfigs"));
builder.Services.AddSingleton(resolver =>
    resolver.GetRequiredService<IOptions<MyApplicationConfig>>().Value);


var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

//app.UseAuthorization();
app.MapControllers();
app.Run();
