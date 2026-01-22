using FluentValidation;
using OrdersAPI.DbContextConfig;
using OrdersAPI.DTOs;
using OrdersAPI.Filters;
using OrdersAPI.Mappings;
using OrdersAPI.Models;
using OrdersAPI.Repositories;
using OrdersAPI.Services;
using OrdersAPI.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<ApplicationDbContext>();

builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<IValidator<CreateOrderDto>, CreateOrderDtoValidator>();
builder.Services.AddScoped<IValidator<CreateOrderItemDto>, CreateOrderItemDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateOrderDto>, UpdateOrderDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateOrderItemDto>, UpdateOrderItemDtoValidator>();

builder.Services.AddAutoMapper(cfg => { }, typeof(OrderMappingProfile));

builder.Services.AddScoped<ValidationFilter<CreateOrderDto>>();
builder.Services.AddScoped<ValidationFilter<UpdateOrderDto>>();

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