using Golabgiri.Application.Registers;
using Golabgiri.Infrastracture;
using Golabgiri.Infrastracture.Context;
using Golabgiri.Presentation.Validations;
using Golabgiri.Presentation.Validations.Registers;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();
builder.Services.RegisterInfrastracture(builder.Configuration);
builder.Services.AddServicesRegistration();
builder.Services.AddValidatorRegistration(builder.Configuration);
builder.Services.AddScoped<ValidationFilter>();

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<ValidationFilter>();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }


app.UseHttpsRedirection();




app.Run();

