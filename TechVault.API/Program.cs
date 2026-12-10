using System.Text.Json;
using System.Text.Json.Serialization;
using TechVault.API.src.DB;
using TechVault.API.src.Extensions;
using TODOs.API.src.Middleware;


var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));

builder.Services.Configure<RouteHandlerOptions>(o => o.ThrowOnBadRequest = true);


builder.Services.AddDb(builder.Configuration);
builder.Services.AddJwt(builder.Configuration);
builder.Services.ConfigureSwagger();

builder.Services.AddValidation();
builder.Services.AddCustomizeProblemDetails();

builder.Services.AddExceptionHandler<ExceptionHandler>();

builder.Services.AddCustomCors(builder.Configuration); // add cors


var app = builder.Build();

app.UseHttpsRedirection();

app.Run();
