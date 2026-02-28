using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using UrlShortener.API.Models;
using UrlShortener.Domain.DtoModels;
using UrlShortener.Domain.Services;
using UrlShortener.Domain.UseCases.CreateShortUrl;
using UrlShortener.Domain.UseCases.DeleteShortUrl;
using UrlShortener.Domain.UseCases.GetShortUrl;
using UrlShortener.Domain.UseCases.UpdateShortUrl;
using UrlShortener.Storage.DatabaseContexts;
using UrlShortener.Storage.Providers;
using UrlShortener.Storage.Storages;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("defaultConnection"); 
builder.Services.AddDbContext<UrlShortenerDbContext>(options=>
    options.UseMySql(connectionString,ServerVersion.AutoDetect(connectionString),b=>b.MigrationsAssembly("UrlShortener.API")));

builder.Services.AddValidatorsFromAssemblyContaining<ShortenerdUrlDto>();

builder.Services.AddScoped<IShortenerUrlService, ShortenerUrlService>();

builder.Services.AddScoped<ICreateShortUrlUseCase, CreateShortUrlUseCase>();
builder.Services.AddScoped<ICreateShortUrlStorage, CreateShortUrlStorage>();

builder.Services.AddScoped<ICheckExistingShortUrl, CheckExistingShortUrl>(); 


builder.Services.AddScoped<IGetShortUrlUseCase, GetShortedUrlUseCase>();
builder.Services.AddScoped<IGetShortUrlStorage, GetShorteneredUrlStorage>();

builder.Services.AddScoped<IGuidProvider, GuidProvider>();
builder.Services.AddScoped<IMomentProvider, MomentProvider>(); 



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UrlShortenerDbContext>();
    db.Database.Migrate();
}
app.UseHttpsRedirection();

app.MapPost("/shortenerUrl", async(
    LongUrlRequest longUrlRequest,
    ICreateShortUrlUseCase shortUrlUseCase,
    HttpContext httpContext,
    CancellationToken cancellationToken) =>
{
    var command =
        new CreateShortUrlCommand(httpContext.Request.Scheme, httpContext.Request.Host.ToString(), longUrlRequest.LognUrl, 7);
    var shortUrl = await shortUrlUseCase.Execute(command, cancellationToken);
    return Results.Ok(shortUrl);
});

app.MapGet("/{code}", async ([FromQuery]string code, IGetShortUrlUseCase getLongUrl, CancellationToken cancellationToken) =>
{
    var command = new GetShortedUrlCommand(code); 
    var shortenerdUrlDto = await getLongUrl.Execute(command, cancellationToken);
    if (shortenerdUrlDto is null)
    {
        return Results.NotFound(); 
    }
    return Results.Redirect(shortenerdUrlDto.LongUrl); 
});

app.MapGet("/", () =>
{
    return Results.Ok("Hello World!"); 
});

app.MapDelete("delete/{code}", async(
    string code,
    IDeleteShortedUrlUseCase _deleteShortedUrlUseCase, 
    CancellationToken cancellationToken) =>
{
    var command = new DeleteShortUrlCommand(code);
    await _deleteShortedUrlUseCase.Execute(command, cancellationToken);
    return Results.NoContent(); 
});

app.MapPut("edit", async (
    string url, 
    IUpdateShortedUrlUseCase _updateShortenedUrlUseCase,
    CancellationToken cancellationToken, 
    int length = 7) =>
{
    var command = new UpdateShortenedUrlCommand(url, length);
    var updated = await _updateShortenedUrlUseCase.Execute(command, cancellationToken);

    return Results.Ok(updated); 
});


app.Run();