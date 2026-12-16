using Microsoft.EntityFrameworkCore;
using Restaurants.Application.Extensions;
using Restaurants.InfraStructure.DataBase;
using Restaurants.InfraStructure.Extensions;
using Restaurants.InfraStructure.Seeders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();



builder.Services.AddInfraService(builder.Configuration, builder.Environment);
builder.Services.AddApplicationService();




var app = builder.Build();


var scope = app.Services.CreateScope();

var seeder = scope.ServiceProvider.GetRequiredService<IRestaurantsSeeder>();
await seeder.Seed();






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
