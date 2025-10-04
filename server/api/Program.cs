using System.ComponentModel.DataAnnotations;
using api;
using api.Helpers;
using api.Security;
using api.Service;
using dataaccess;
using Microsoft.EntityFrameworkCore;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        ConfigurationServiceCollectionExtensions(builder.Services);
        var app = builder.Build();
        
        var appOptions = app.Services.GetRequiredService<AppOptions>();
        Validator.ValidateObject(appOptions, new ValidationContext(appOptions), true);
        app.UseExceptionHandler(config => { });
        app.UseOpenApi();
        app.UseSwaggerUi(config => { config.Path = String.Empty;});
        app.UseCors(config =>
        {
            config.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
        });
        app.MapControllers();
        app.GenerateApiClientsFromOpenApi("/../../client/src/generated-client.ts").GetAwaiter().GetResult();
        app.Run();
    }

    private static void ConfigurationServiceCollectionExtensions(IServiceCollection services)
    {
        services.AddSingleton<AppOptions>(provider =>
        {
            var configuration = provider.GetRequiredService<IConfiguration>();
            var appOptions = new AppOptions();
            configuration.GetSection(nameof(AppOptions)).Bind(appOptions);
            return appOptions;
        });
        services.AddDbContext<MyDbContext>((builderServices, options) =>
        {
            options.UseNpgsql(builderServices.GetRequiredService<AppOptions>().Db);
        });
        services.AddControllers();
        services.AddOpenApiDocument(config =>
        {
            config.Title = "Pantry Swagger";
            config.Version = "v1.0.0";
            config.Description = "Swagger page for the freezer app.";
        });
        services.AddCors();
        services.AddScoped<IFagyasztoService, FagyasztoService>();
        services.AddScoped<ISeeder, SeedWithRelations>();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddScoped<ITokenService, JwtService>();
    }
}

