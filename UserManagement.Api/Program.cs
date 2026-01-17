using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using UserManagement.Application.Abstractions;
using UserManagement.Application.Services;
using UserManagement.Infrastructure.Identity;
using UserManagement.Infrastructure.Persistence;
using UserManagement.Infrastructure.Settings;
using UserManagement.Application.DTOs;
using UserManagement.Application.Validators;

// Register MongoDB Guid Serializer
BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Bind Settings
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

// Register Dependencies
builder.Services.AddSingleton<IUserRepository, MongoUserRepository>();
builder.Services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
builder.Services.AddScoped<IUserService, UserService>();

// Register Validators
builder.Services.AddScoped<IValidator<RegisterUserRequestDto>, NameValidator>();
builder.Services.AddScoped<IValidator<RegisterUserRequestDto>, AgeValidator>();
builder.Services.AddScoped<IValidator<RegisterUserRequestDto>, PasswordValidator>();
builder.Services.AddScoped<IValidator<RegisterUserRequestDto>, IdentityUniquenessValidator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "User Management API V1");
    });
}

// app.UseHttpsRedirection(); // Disabled for easier local development
app.UseAuthorization();
app.MapControllers();

app.Run();
