namespace TechVault.API.src.Extensions;

public static class CorsExtensions
{
    public static IServiceCollection AddCustomCors(this IServiceCollection services, IConfiguration config)
    {
        var portalOrigin = config["Cors:PortalOrigin"]?.Trim().TrimEnd('/');

        services.AddCors(options =>
        {
            options.AddPolicy("FrontendClient", policy =>
            {
                policy
                    .WithOrigins("https://localhost:4001", "http://localhost:4000")
                    .WithMethods("GET", "POST", "PUT", "DELETE")
                    .AllowAnyHeader();

                if (!string.IsNullOrEmpty(portalOrigin))
                    policy.WithOrigins(portalOrigin);
            });

            // options.AddPolicy("AllowAll", policy =>
            //     {
            //         policy
            //             .AllowAnyOrigin()
            //             .AllowAnyMethod()
            //             .AllowAnyHeader();
            //     });
        });
        return services;
    }
}
