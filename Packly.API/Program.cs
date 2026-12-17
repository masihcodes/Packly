using System.Text.Json;
using System.Text.Json.Serialization;
using Packly.API.src.DB;
using Packly.API.src.EndPoints;
using Packly.API.src.Extensions;
using Packly.API.src.Middleware;
using Packly.API.src.Services;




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


builder.Services.AddScoped<ILibraryService, LibraryService>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();
app.UseCors("FrontendClient");

app.UseMiddleware<ApiKey>();

app.UseAuthentication();
app.UseAuthorization();

app.AuthRoutes();
app.LibraryRoutes();
app.BookmarkRoutes();

app.Run();