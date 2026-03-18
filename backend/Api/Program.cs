using System.Text.Json;
using System.Text.Json.Serialization;
using App;
using Bof.OpenData;
using FastEndpoints;
using Platform.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddBofOpenDataClient();
builder.Services.AddMediator(cfg => cfg
    .RegisterBofOpenDataServices()
    .RegisterAppServices()
);

builder.Services.AddOptions<JsonSerializerOptions>()
    .Configure(options =>
        {
            options.NumberHandling = JsonNumberHandling.AllowReadingFromString;
        }
    );

builder.Services
    .AddFastEndpoints()
    .AddResponseCaching()
    .AddResponseCompression();

builder.Services.AddCors();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();
app.UseCors(options =>
{
    options
        .WithOrigins("frontend")
        .WithMethods("GET")
        .AllowAnyHeader();
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Map default endpoints (e.g. for health checks) before applying caching and compression,
// so that they can be applied to as many endpoints as possible,
// but after exception handling, so that exceptions from the endpoints can be handled properly.
app.MapDefaultEndpoints();

// Caching and compression should be applied as late as possible in the pipeline, so that they can be applied to as many endpoints as possible, but before the endpoints are executed
app.UseResponseCaching();

// Response compression should be applied after output caching, since if the response is already cached, we don't want to waste resources compressing it again.
app.UseResponseCompression();

// FastEndpoints should be mapped as late as possible in the pipeline, so that all middleware is applied to the endpoints.
app.MapFastEndpoints();

app.Run();
