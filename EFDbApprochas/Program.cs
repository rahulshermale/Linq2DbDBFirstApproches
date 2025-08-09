using LinqToDB.AspNet; // Add this using directive for AddLinqToDBContext extension method
using EFDbApprochas.Models;
using LinqToDB;
using LinqToDB.AspNet.Logging;
using DataModel;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddLinqToDBContext<MyCrudAppDbDb>((provider, options) => 
options.UseSqlServer(
    builder.Configuration.GetConnectionString("MyConnectionString"))
    .UseDefaultLogging(provider)
);

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();