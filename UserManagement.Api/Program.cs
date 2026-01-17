using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization.Conventions;
using UserManagement.Application.Abstractions;
using UserManagement.Application.Services;
using UserManagement.Infrastructure.Identity;
using UserManagement.Infrastructure.Persistence;
using UserManagement.Infrastructure.Settings;
using UserManagement.Application.DTOs;
using UserManagement.Application.Validators;

try
{
    var pack = new ConventionPack { new IgnoreIfNullConvention(true) };
    ConventionRegistry.Register("IgnoreIfNull", pack, t => true);

    // Register GuidSerializer globally
    BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
}
catch (Exception ex)
{
    Console.WriteLine($"MongoDB Registration Warning: {ex.Message}");
}

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Bind Settings
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

// Register Dependencies
builder.Services.AddSingleton<IUserRepository, MongoUserRepository>();
builder.Services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
builder.Services.AddSingleton<IEmailService, MailKitEmailService>();
builder.Services.AddScoped<IUserService, UserService>();

// Register Validators
builder.Services.AddScoped<IValidator<RegisterUserRequestDto>, NameValidator>();
builder.Services.AddScoped<IValidator<UpdateUserRequestDto>, NameValidator>();
builder.Services.AddScoped<IValidator<AdminCreateUserRequestDto>, NameValidator>();

builder.Services.AddScoped<IValidator<RegisterUserRequestDto>, AgeValidator>();
builder.Services.AddScoped<IValidator<UpdateUserRequestDto>, AgeValidator>();
builder.Services.AddScoped<IValidator<AdminCreateUserRequestDto>, AgeValidator>();

builder.Services.AddScoped<IValidator<RegisterUserRequestDto>, PasswordValidator>();
builder.Services.AddScoped<IValidator<AdminCreateUserRequestDto>, PasswordValidator>();

builder.Services.AddScoped<IValidator<RegisterUserRequestDto>, IdentityUniquenessValidator>();
builder.Services.AddScoped<IValidator<AdminCreateUserRequestDto>, UsernameValidator>();
builder.Services.AddScoped<IValidator<AdminCreateUserRequestDto>, AdminIdentityUniquenessValidator>();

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

app.UseAuthorization();
app.MapControllers();

app.Run();
