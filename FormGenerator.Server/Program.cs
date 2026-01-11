using FormGenerator.Server.Data;
using FormGenerator.Shared;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options => options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);
builder.Services.AddRazorPages();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "FormGenerator API", Version = "v1" });
});
builder.Services.AddHttpContextAccessor();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };

    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {            
            var userIdClaim = context.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            var securityStampClaim = context.Principal?.FindFirst("SecurityStamp");

            if (userIdClaim != null && securityStampClaim != null)
            {
                var dbContext = context.HttpContext.RequestServices.GetRequiredService<ApplicationDbContext>();
                var userId = int.Parse(userIdClaim.Value);
                //var user1 = await dbContext.Users.FindAsync(userId);                
                var user = await dbContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId);

                if (user == null || user.SecurityStamp != securityStampClaim.Value)
                {
                    // Eğer veritabanındaki stamp ile tokendaki stamp eşleşmiyorsa yetkiyi iptal et
                    context.Fail("Invalid security stamp.");
                }
            }
        }
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();
app.MapFallbackToFile("index.html");

// Seed Roles and Admin
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var roles = new[] { AppRoles.SuperAdmin, AppRoles.Admin, AppRoles.Personel };
    foreach (var roleName in roles)
    {
        if (!context.Roles.Any(r => r.Name == roleName))
        {
            context.Roles.Add(new AppRole { Name = roleName });
        }
    }
    context.SaveChanges();

    var adminUser = context.Users.Include(u => u.UserRoles).FirstOrDefault(u => u.Email == "sa@test.com");
    if (adminUser == null)
    {
        var saRole = context.Roles.First(r => r.Name == AppRoles.SuperAdmin);
        adminUser = new AppUser
        {
            Email = "sa@test.com",
            Password = BCrypt.Net.BCrypt.HashPassword("123"),
            FirstName = "SuperAdmin",
            LastName = "User",
            UserRoles = new List<AppUserRole> { new AppUserRole { RoleId = saRole.Id } }
        };
        context.Users.Add(adminUser);
        context.SaveChanges();
    }
    else if (!adminUser.Password.StartsWith("$2")) // Check if it's already hashed with BCrypt
    {
        adminUser.Password = BCrypt.Net.BCrypt.HashPassword("123");
        context.SaveChanges();
    }
}

app.Run();
