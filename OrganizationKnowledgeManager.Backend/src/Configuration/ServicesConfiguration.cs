using Amazon.Runtime;
using Amazon.S3;
using Microsoft.EntityFrameworkCore;
using OrganizationKnowledgeManager.Backend.Middleware;
using OrganizationKnowledgeManager.Backend.Options;
using OrganizationKnowledgeManager.Backend.Persistence;
using Serilog;

namespace OrganizationKnowledgeManager.Backend.Configuration;

public static class ServicesConfiguration
{
    extension(IServiceCollection services)
    {
        public void AddServices(WebApplicationBuilder builder)
        {
            if (builder.Environment.IsProduction())
            {
                services.AddExceptionHandler<GlobalExceptionHandler>();
                services.AddProblemDetails();
            }

            services.AddOpenApi();
            services.AddValidation();
            services.AddHealthChecks();
            services.AddLogging();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .CreateLogger();

            builder.Host.UseSerilog();

            services.AddDbContext<OrganizationKnowledgeManagerDbContext>(options =>
            {
                options.UseNpgsql(builder.Configuration.GetConnectionString("OrganizationKnowledgeManagerDb"))
                    .UseSnakeCaseNamingConvention();
            });

            services.AddMediatR(cfg =>
            {
                cfg.LicenseKey = builder.Configuration.GetRequiredSection("MediatR:LicenseKey").Value;
                cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
            });

            services.AddSingleton<IAmazonS3>(_ =>
            {
                var configSection = builder.Configuration.GetRequiredSection("S3Storage");
                var credentials = new BasicAWSCredentials(configSection["AccessKey"], configSection["SecretKey"]);

                var s3Config = new AmazonS3Config
                {
                    ServiceURL = configSection["ServiceUrl"],
                    ForcePathStyle = true
                };
                
                return new AmazonS3Client(credentials, s3Config);
            });

            services.Configure<S3StorageOptions>(builder.Configuration.GetRequiredSection("S3Storage"));
        }
    }
}
