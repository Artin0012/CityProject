using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebApplication1.DbContexts;
using WebApplication1.Identity;
using WebApplication1.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Auto Mapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// Add DbContext SQL
builder.Services.AddDbContext<CityInfoDbContexts>(option =>
{
    // option.UseSqlServer(builder.Configuration["ConectionStrings:SqlConection"]);
    option.UseSqlServer("Data Source=.;Initial Catalog=MyDb;Integrated Security=true;TrustServerCertificate=True;MultipleActiveResultSets=true;");
});

//Identity add role,...
builder.Services.AddIdentity<UserIdentity, IdentityRole>()
    .AddEntityFrameworkStores<CityInfoDbContexts>()
    .AddDefaultTokenProviders();


// Repository
builder.Services.AddScoped<ICityInfoRepository, CityInfoRepository>();

//Authentication
builder.Services
    .AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidateIssuer = true,
            ValidateIssuerSigningKey = true,
            ValidateAudience = true,
            ValidIssuer = builder.Configuration["Authentication:Issuer"],
            ValidAudience = builder.Configuration["Authentication:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.ASCII.GetBytes(builder.Configuration["Authentication:SecretForKey"])
                )

        };
    });





var app = builder.Build();

//Premission Run
async Task SeedRolesAndAdminAsync(IServiceProvider services)
{
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<UserIdentity>>();

    // تعریف Roles
    string[] roles = { "Admin", "User", "Editor" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
    // ساخت پیش فرض Admin
    string adminUserName = "Admin";
    string adminEmail = "Admin@gmail.com";
    string adminPassword = "A123456789z";

    var adminUser = await userManager.FindByNameAsync(adminUserName);
    if (adminUser == null)
    {
        adminUser = new UserIdentity
        {
            UserName = adminUserName,
            Email = adminEmail,
        };

        var result = await userManager.CreateAsync(adminUser, adminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}

// Seed فراخوانی
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await SeedRolesAndAdminAsync(services);
}
// Configure the HTTP request pipeline.
#region piepline

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

}

app.UseHttpsRedirection();
//app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// domani.com/Controller/Action

//app.UseEndpoints((endpoint =>
//{
//    endpoint.MapControllers();
//}));

#endregion

app.Run();