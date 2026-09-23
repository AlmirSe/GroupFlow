using Microsoft.EntityFrameworkCore;
using GroupFlowApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();

// Add SQLite database
builder.Services.AddDbContext<GroupFlowApiDbContext>(options =>
    options.UseSqlite("Data Source=groupflowapi.db"));

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Map API controllers
app.MapControllers();

app.Run();