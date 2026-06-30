using AutoMapper;
using ForgeHub.Application.Interfaces;
using ForgeHub.Application.Mapping;
using ForgeHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using ForeHub.Infrastructure;
using ForgeHub.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ADD 
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("dbconn")); 
});

builder.Services.AddAutoMapper(typeof(MapperConfig));
builder.Services.AddScoped<IManagerRepo, ManagerRepo>();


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
