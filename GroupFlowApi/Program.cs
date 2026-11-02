
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GroupFlowApi.Data;
using GroupFlowApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

// API controllers
builder.Services.AddControllers();

// SQLite database
builder.Services.AddDbContext<GroupFlowApiDbContext>(options =>
    options.UseSqlite("Data Source=groupflowapi.db"));

// Repository Pattern
builder.Services.AddScoped<IStudentGroupRepository, StudentGroupRepository>();

// Identity authentication with bearer tokens
builder.Services.AddAuthorization();

builder.Services
    .AddIdentityApiEndpoints<IdentityUser>()
    .AddEntityFrameworkStores<GroupFlowApiDbContext>();

// Allow React frontend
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
else
{
    // Require HTTPS outside development
    app.UseHttpsRedirection();
}

// Enable CORS
app.UseCors("ReactFrontend");

// Authentication must run before authorization
app.UseAuthentication();
app.UseAuthorization();

// Identity endpoints
app.MapGroup("/api/auth").MapIdentityApi<IdentityUser>();

// API controllers
app.MapControllers();

app.Run();

