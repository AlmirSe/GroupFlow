using Microsoft.EntityFrameworkCore;
using GroupFlowApi.Data;
using GroupFlowApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();

// Add SQLite database
builder.Services.AddDbContext<GroupFlowApiDbContext>(options =>
    options.UseSqlite("Data Source=groupflowapi.db"));

// Register Repository Pattern
builder.Services.AddScoped<IStudentGroupRepository, StudentGroupRepository>();

// Allow React frontend on ports 5173 and 5174
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactFrontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",
                "http://localhost:5174"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Enable CORS
app.UseCors("ReactFrontend");

// Map API controllers
app.MapControllers();

app.Run();
