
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

// Identity authentication with bearer tokens and roles
builder.Services
    .AddIdentityApiEndpoints<IdentityUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<GroupFlowApiDbContext>();

// Authorization
builder.Services.AddAuthorization();

// Allow React frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactFrontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",
                "http://localhost:5174",
                "http://localhost:5175"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Create Identity roles on startup
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = { "Admin", "Student" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            var result = await roleManager.CreateAsync(
                new IdentityRole(role));

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not create role: {role}");
            }
        }
    }
}

// Seed Teacher account for local examination
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<IdentityUser>>();

    const string email = "teacher@groupflow.no";
    var password = app.Configuration["DemoTeacher:Password"];

    if (!string.IsNullOrWhiteSpace(password))
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user == null)
        {
            user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    "Could not create Teacher account.");
            }
        }
        else if (!await userManager.CheckPasswordAsync(user, password))
        {
            throw new InvalidOperationException(
                "The existing Teacher account password does not match the configured demo password.");
        }

        if (!await userManager.IsInRoleAsync(user, "Admin"))
        {
            var result = await userManager.AddToRoleAsync(user, "Admin");

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    "Could not assign Admin role.");
            }
        }
    }
}

// OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

// CORS
app.UseCors("ReactFrontend");

// Authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

// Identity endpoints
app.MapGroup("/api/auth")
    .MapIdentityApi<IdentityUser>();

// API controllers
app.MapControllers();

app.Run();


