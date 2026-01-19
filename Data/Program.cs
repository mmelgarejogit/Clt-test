using CltTest;
using CltTest.Application.Addresses.Commands.CreateUserAddress;
using CltTest.Application.Addresses.Commands.DeleteUserAddress;
using CltTest.Application.Addresses.Commands.UpdateUserAddress;
using CltTest.Application.Addresses.Queries;
using CltTest.Application.Addresses.Queries.GetUserAddresses;
using CltTest.Application.Addresses.Queries.GetUserAddressesById;
using CltTest.Application.Addresses.Validators;
using CltTest.Application.Currency.Commands.CreateCurrency;
using CltTest.Application.Currency.Queries.ConvertCurrency;
using CltTest.Application.Currency.Queries.GetCurrencies;
using CltTest.Application.Currency.Validators;
using CltTest.Middleware;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using CltTest.Application.Users.Commands.CreateUser;
using CltTest.Application.Users.Commands.DeleteUser;
using CltTest.Application.Users.Commands.UpdateUser;
using CltTest.Application.Users.Queries.GetUserById;
using CltTest.Application.Users.Queries.GetUsers;
using CltTest.Application.Users.Validators;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddValidatorsFromAssemblyContaining<CreateUserRequestValidator>();

builder.Services.AddScoped<GetUsersHandler>();
builder.Services.AddScoped<GetUserByIdHandler>();
builder.Services.AddScoped<CreateUserHandler>();
builder.Services.AddScoped<UpdateUserHandler>();
builder.Services.AddScoped<DeleteUserHandler>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateAddressRequestValidator>();
builder.Services.AddScoped<GetUserAddressesHandler>();
builder.Services.AddScoped<GetUserAddressByIdHandler>();
builder.Services.AddScoped<CreateUserAddressHandler>();
builder.Services.AddScoped<UpdateUserAddressHandler>();
builder.Services.AddScoped<DeleteUserAddressHandler>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateCurrencyRequestValidator>();
builder.Services.AddScoped<GetCurrenciesHandler>();
builder.Services.AddScoped<CreateCurrencyHandler>();
builder.Services.AddScoped<ConvertCurrencyHandler>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<ApiKeyMiddleware>();

app.UseHttpsRedirection();

app.MapGet("/users", async (AppDbContext db) =>
{
    var users = await db.Users
        .Select(u => new { u.Id, u.Name, u.Email, u.IsActive })
        .ToListAsync();

    return Results.Ok(users);
});

app.MapGet("/users/{id:int}", async (int id, GetUserByIdHandler handler, CancellationToken ct) =>
{
    var data = await handler.Handle(new GetUserByIdQuery(id), ct);
    return data is null ? Results.NotFound() : Results.Ok(data);
});

app.MapPost("/users", async (
    CltTest.Models.CreateUserRequest req,
    IValidator<CltTest.Models.CreateUserRequest> validator,
    CreateUserHandler handler,
    CancellationToken ct) =>
{
    var validation = await validator.ValidateAsync(req, ct);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    var result = await handler.Handle(new CreateUserCommand(req), ct);

    if (!result.ok) return Results.Conflict(result.error);
    return Results.Created($"/users/{result.data!.Id}", result.data);
});

app.MapPut("/users/{id:int}", async (
    int id,
    CltTest.Models.UpdateUserRequest req,
    IValidator<CltTest.Models.UpdateUserRequest> validator,
    UpdateUserHandler handler,
    CancellationToken ct) =>
{
    var validation = await validator.ValidateAsync(req, ct);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    var result = await handler.Handle(new UpdateUserCommand(id, req), ct);

    if (!result.ok && result.error == "NotFound") return Results.NotFound();
    if (!result.ok) return Results.Conflict(result.error);

    return Results.Ok(result.data);
});

app.MapDelete("/users/{id:int}", async (int id, DeleteUserHandler handler, CancellationToken ct) =>
{
    var ok = await handler.Handle(new DeleteUserCommand(id), ct);
    return ok ? Results.NoContent() : Results.NotFound();
});

app.MapGet("/users/{userId:int}/addresses", async (
    int userId,
    GetUserAddressesHandler handler,
    CancellationToken ct) =>
{
    var data = await handler.Handle(new GetUserAddressesQuery(userId), ct);
    return Results.Ok(data);
});

app.MapGet("/users/{userId:int}/addresses/{addressId:int}", async (
    int userId,
    int addressId,
    GetUserAddressByIdHandler handler,
    CancellationToken ct) =>
{
    var data = await handler.Handle(new GetUserAddressByIdQuery(userId, addressId), ct);
    return data is null ? Results.NotFound() : Results.Ok(data);
});

app.MapPost("/users/{userId:int}/addresses", async (
    int userId,
    CltTest.Models.CreateAddressRequest req,
    IValidator<CltTest.Models.CreateAddressRequest> validator,
    CreateUserAddressHandler handler,
    CancellationToken ct) =>
{
    var validation = await validator.ValidateAsync(req, ct);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    var result = await handler.Handle(new CreateUserAddressCommand(userId, req), ct);

    if (!result.ok && result.error == "UserNotFound") return Results.NotFound("User not found");
    if (!result.ok) return Results.BadRequest(result.error);

    return Results.Created($"/users/{userId}/addresses/{result.data!.Id}", result.data);
});

app.MapPut("/users/{userId:int}/addresses/{addressId:int}", async (
    int userId,
    int addressId,
    CltTest.Models.UpdateAddressRequest req,
    IValidator<CltTest.Models.UpdateAddressRequest> validator,
    UpdateUserAddressHandler handler,
    CancellationToken ct) =>
{
    var validation = await validator.ValidateAsync(req, ct);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    var result = await handler.Handle(new UpdateUserAddressCommand(userId, addressId, req), ct);

    if (!result.ok && result.error == "NotFound") return Results.NotFound();
    if (!result.ok) return Results.BadRequest(result.error);

    return Results.Ok(result.data);
});

app.MapDelete("/users/{userId:int}/addresses/{addressId:int}", async (
    int userId,
    int addressId,
    DeleteUserAddressHandler handler,
    CancellationToken ct) =>
{
    var ok = await handler.Handle(new DeleteUserAddressCommand(userId, addressId), ct);
    return ok ? Results.NoContent() : Results.NotFound();
});

app.MapGet("/currencies", async (GetCurrenciesHandler handler, CancellationToken ct) =>
{
    var data = await handler.Handle(new GetCurrenciesQuery(), ct);
    return Results.Ok(data);
});

app.MapPost("/currencies", async (
    CltTest.Models.CreateCurrencyRequest req,
    IValidator<CltTest.Models.CreateCurrencyRequest> validator,
    CreateCurrencyHandler handler,
    CancellationToken ct) =>
{
    var validation = await validator.ValidateAsync(req, ct);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    var result = await handler.Handle(new CreateCurrencyCommand(req), ct);
    if (!result.ok) return Results.Conflict(result.error);

    return Results.Created($"/currencies/{result.data!.Id}", result.data);
});

app.MapPost("/currency/convert", async (
    CltTest.Models.ConvertCurrencyRequest req,
    IValidator<CltTest.Models.ConvertCurrencyRequest> validator,
    ConvertCurrencyHandler handler,
    CancellationToken ct) =>
{
    var validation = await validator.ValidateAsync(req, ct);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    var result = await handler.Handle(new ConvertCurrencyQuery(req), ct);
    if (!result.ok) return Results.BadRequest(result.error);

    return Results.Ok(result.data);
});

app.Run();
