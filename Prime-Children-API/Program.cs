using Microsoft.AspNetCore.Identity;
using Prime_Children.Core.Dependencies;
using Prime_Children.Data.Resources;
using Prime_Children.Infastructure.Dependencies;
using Prime_Children.Services.Dependencies;
using Prime_Children_API.Dependencies;
using Prime_Children_API.Extensions;
using Prime_Children_Data.Entity;
using Prime_Children_Infastructure.Data_Base;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// 1. Register the Swagger generator
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.DataBaseConfigure(builder.Configuration);
builder.Services.AddInfastructureDependencies();
builder.Services.AddServicesDependencies();
builder.Services.AddCoreDependencies();
builder.Services.AddHttpContextAccessor();
builder.Services.AddJwtDependencies(builder.Configuration);
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
});
builder.Services.AddIdentity<Person, IdentityRole>(options => {
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<PrimeChildrenDB>()
.AddDefaultTokenProviders();

var app = builder.Build();

//using (var scope = app.Services.CreateScope())
//{
//    var services = scope.ServiceProvider;
//    try
//    {

//        await DataBaseInitializer.SeedRolesAndAdminAsync(services);
//    }
//    catch (Exception ex)
//    {
//        var logger = services.GetRequiredService<ILogger<Program>>();
//        logger.LogError(ex, "An error occurred while seeding the database.");
//    }
//}
//2.Enable the middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); 
}
app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

app.Run();
