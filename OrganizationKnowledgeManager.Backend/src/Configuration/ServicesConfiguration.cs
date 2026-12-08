using Amazon.Runtime;
using Amazon.S3;
using LLama;
using LLama.Common;
using Microsoft.EntityFrameworkCore;
using OrganizationKnowledgeManager.Backend.Configuration.Options;
using OrganizationKnowledgeManager.Backend.Features.Documents.Interfaces;
using OrganizationKnowledgeManager.Backend.Infrastructure.LLama;
using OrganizationKnowledgeManager.Backend.Middleware;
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

            services.Configure<LLamaEmbeddingOptions>(builder.Configuration.GetRequiredSection("LLamaEmbedding"));
            
            services.AddSingleton(_ =>
            {
                var configSection = builder.Configuration.GetRequiredSection("LLamaEmbedding");

                return new ModelParams(Path.Combine(builder.Environment.ContentRootPath, configSection["ModelPath"]!))
                {
                    Embeddings = true,
                    ContextSize = 512,
                    GpuLayerCount = int.Parse(configSection["GpuLayerCount"]!),
                    Threads = int.Parse(configSection["MaxThreads"]!),
                };
            });
            services.AddSingleton(sp => LLamaWeights.LoadFromFile(sp.GetRequiredService<ModelParams>()));
            services.AddSingleton(_ =>
            {
                var configSection = builder.Configuration.GetRequiredSection("LLamaEmbedding");
                var maxConcurrentRequests = int.Parse(configSection["MaxConcurrentRequests"]!);
                return new SemaphoreSlim(maxConcurrentRequests, maxConcurrentRequests);
            });
            services.AddScoped(sp => 
                new LLamaEmbedder(
                    sp.GetRequiredService<LLamaWeights>(), 
                    sp.GetRequiredService<ModelParams>()));
            
            services.AddSingleton<ITokenizer, LlamaTokenizer>();
            services.AddScoped<IEmbeddingModel, LlamaEmbeddingModel>();

            services.Configure<S3StorageOptions>(builder.Configuration.GetRequiredSection("S3Storage"));
        }
    }
}
