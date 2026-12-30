using Microsoft.EntityFrameworkCore;
using Restaurants.Application.Extensions;
using Restaurants.InfraStructure.DataBase;
using Restaurants.InfraStructure.Extensions;
using Restaurants.InfraStructure.Seeders;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddInfraService(builder.Configuration, builder.Environment);
builder.Services.AddApplicationService();
builder.Services.AddFluentValidationAutoValidation();



var app = builder.Build();




using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<RestaurantsDbContext>();
    await dbContext.Database.MigrateAsync();
    var seeder = scope.ServiceProvider.GetRequiredService<IRestaurantsSeeder>();
    await seeder.Seed();
}










// dependency injection
// the service will live as long as the app is running..
// builder.Services.AddSingleton

// the service will live throw the http request then die
// builder.Services.AddScoped

// the service will be created every time is requested 
// builder.Services.AddTransient




// Configure the HTTP request pipeline.

app.UseHttpsRedirection();


app.UseAuthorization();

app.MapControllers();

app.Run();
