using System.IdentityModel.Tokens.Jwt; // classes to create and manipulate JSON Web Tokens (JWT).
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity; // Handles user authentication and role management.
using Microsoft.EntityFrameworkCore; // ORM to map these model classes to relational database tables
using Microsoft.IdentityModel.Tokens; // Used for token validation.
using Microsoft.OpenApi.Models; // generating API documentation using Swagger
using RailWayManager.Data; // Project-specific namespaces.
using RailWayManager.Interface;
using RailWayManager.Models;
using RailWayManager.Services;

var builder = WebApplication.CreateBuilder(args); //  Initializes the application with configuration settings, services, and middleware.

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers(); // API controllers in the application.
builder.Services.AddEndpointsApiExplorer();

// Swagger documentation.
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Authentication", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Insert Token",
        Name = "Auth",
        Type = SecuritySchemeType.Http,
        BearerFormat = "Jwt",
        Scheme = "bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme{
                Reference= new OpenApiReference{
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new String[]{}
        }
    });
});


// Services for database
builder.Services.AddDbContext<RailwayDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DbConnection")));


// Service for Identity
builder.Services.AddIdentity<User, IdentityRole>() // Defines User as the user entity and IdentityRole as the role entity.
        .AddEntityFrameworkStores<RailwayDbContext>() // Stores user information in RailwayDbContext.
        .AddDefaultTokenProviders();



// Registering Dependency injection - Registers services as Scoped, meaning each HTTP request gets a new instance.
builder.Services.AddScoped<ITrainService, TrainServices>();
// builder.Services.AddScoped<IPassengerService, PassengerService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<ITokenService, TokenService>();



// builder.Services.AddAuthorization(); - "AdminPolicy" - Requires Admin role. "UserPolicy" - Requires User role.
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));
    options.AddPolicy("UserPolicy", policy => policy.RequireRole("User"));
});


builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.RequireHttpsMetadata = false; // Set to true in production.
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };

    // Custom events to intercept unauthorized and forbidden responses. 401 and 403 Unauthorized responds with - 
    options.Events = new JwtBearerEvents
    {
        OnChallenge = async context =>
        {
            // Prevent the default behavior.
            context.HandleResponse();
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";
            var message = "You must be signed in either as a user or as an admin";
            await context.Response.WriteAsync("{\"message\": \"" + message + "\"}");
        },
        OnForbidden = async context =>
        {
            context.Response.StatusCode = 403;
            context.Response.ContentType = "application/json";
            var message = "You must be signed in either as a user or as an admin";
            await context.Response.WriteAsync("{\"message\": \"" + message + "\"}");
        }
    };
});


// builder.Services.AddAuthentication(options =>
// {
//     options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//     options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//     options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
// })
//     .AddJwtBearer(options =>
//     {
//         options.SaveToken = true;
//         options.RequireHttpsMetadata = false;

//         options.TokenValidationParameters = new TokenValidationParameters()
//         {
//             ValidateIssuer = true,
//             ValidateAudience = true,
//             ValidIssuer = builder.Configuration["Jwt:Issuer"],
//             ValidAudience = builder.Configuration["Jwt:Audience"],
//             IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
//         };
//     });


var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseAuthentication(); //  Enables JWT authentication.
app.UseAuthorization(); // Enables role-based authorization.
app.MapControllers(); // Maps API controllers.
app.UseHttpsRedirection(); // HTTPS connections.


// Creates Admin and User roles if they don't exist. Creates a default Admin user if none exists.
async Task SeedRolesAndAdminUser(IServiceProvider serviceProvider)
{
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = serviceProvider.GetRequiredService<UserManager<User>>();

    string[] roleNames = { "Admin", "User" }; // Ensure USER role exists

    foreach (var roleName in roleNames)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    // // Optionally create an Admin user
    var adminEmail = "admin@example.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        var newAdmin = new User { UserName = "admin", Email = adminEmail };
        var result = await userManager.CreateAsync(newAdmin, "Admin@123"); // Set a strong password
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(newAdmin, "Admin");
        }
    }
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await SeedRolesAndAdminUser(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding roles");
    }
}

app.Run();