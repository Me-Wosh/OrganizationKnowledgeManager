using Amazon.Runtime;
using Amazon.S3;
using ElBruno.MarkItDotNet;
using LLama;
using LLama.Abstractions;
using LLama.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML.Tokenizers;
using OrganizationKnowledgeManager.Backend.Configuration.Options;
using OrganizationKnowledgeManager.Backend.Domain.Documents;
using OrganizationKnowledgeManager.Backend.Features.Documents.Interfaces;
using OrganizationKnowledgeManager.Backend.Infrastructure.Documents;
using OrganizationKnowledgeManager.Backend.Infrastructure.LLama;
using OrganizationKnowledgeManager.Backend.Middleware;
using OrganizationKnowledgeManager.Backend.Persistence;
using Serilog;
using LlamaTokenizer = OrganizationKnowledgeManager.Backend.Infrastructure.LLama.LlamaTokenizer;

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
                options.UseNpgsql(
                        builder.Configuration.GetConnectionString("OrganizationKnowledgeManagerDb"),
                        npgsqlOptions => npgsqlOptions.UseVector())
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

            services.AddMarkItDotNet();
            
            services.Configure<LLamaEmbeddingOptions>(builder.Configuration.GetRequiredSection("LLamaEmbedding"));
            
            services.AddKeyedSingleton(ServiceKeys.EmbeddingModelParams, (_, _) =>
            {
                var configSection = builder.Configuration.GetRequiredSection("LLamaEmbedding");

                return new ModelParams(Path.Combine(builder.Environment.ContentRootPath, configSection["ModelPath"]!))
                {
                    Embeddings = true,
                    ContextSize = DocumentChunk.ContextSize,
                    GpuLayerCount = int.Parse(configSection["GpuLayerCount"]!),
                    Threads = int.Parse(configSection["MaxThreads"]!),
                };
            });
            services.AddKeyedSingleton(ServiceKeys.LLMModelParams, (_, _) =>
            {
                var configSection = builder.Configuration.GetRequiredSection("LLamaLLM");

                return new ModelParams(Path.Combine(builder.Environment.ContentRootPath, configSection["ModelPath"]!))
                {
                    ContextSize = uint.Parse(configSection["ContextSize"]!),
                    GpuLayerCount = int.Parse(configSection["GpuLayerCount"]!),
                    Threads = int.Parse(configSection["MaxThreads"]!),
                };
            });
            
            services.AddKeyedSingleton(ServiceKeys.EmbeddingWeights, (sp, _) => 
                LLamaWeights.LoadFromFile(sp.GetRequiredKeyedService<ModelParams>(ServiceKeys.EmbeddingModelParams)));
            services.AddKeyedSingleton(ServiceKeys.LLMWeights, (sp, _) => 
                LLamaWeights.LoadFromFile(sp.GetRequiredKeyedService<ModelParams>(ServiceKeys.LLMModelParams)));
            
            services.AddKeyedSingleton(ServiceKeys.EmbeddingConcurrencyLock, (_, _) =>
            {
                var configSection = builder.Configuration.GetRequiredSection("LLamaEmbedding");
                var maxConcurrentRequests = int.Parse(configSection["MaxConcurrentRequests"]!);
                return new SemaphoreSlim(maxConcurrentRequests, maxConcurrentRequests);
            });
            services.AddKeyedSingleton(ServiceKeys.LLMConcurrencyLock, (_, _) =>
            {
                var configSection = builder.Configuration.GetRequiredSection("LLamaLLM");
                var maxConcurrentRequests = int.Parse(configSection["MaxConcurrentRequests"]!);
                return new SemaphoreSlim(maxConcurrentRequests, maxConcurrentRequests);
            });
            
            services.AddScoped(sp => 
                new LLamaEmbedder(
                    sp.GetRequiredKeyedService<LLamaWeights>(ServiceKeys.EmbeddingWeights), 
                    sp.GetRequiredKeyedService<ModelParams>(ServiceKeys.EmbeddingModelParams)));

            services.AddScoped<ILLamaExecutor>(sp =>
            {
                var weights = sp.GetRequiredKeyedService<LLamaWeights>(ServiceKeys.LLMWeights);
                var modelParams = sp.GetRequiredKeyedService<ModelParams>(ServiceKeys.LLMModelParams);
                return new StatelessExecutor(weights, modelParams);
            });
            
            services.AddSingleton<Tokenizer, LlamaTokenizer>();
            services.AddScoped<IEmbeddingModel, LlamaEmbeddingModel>();
            
            services.AddScoped<IDocumentChunkingService, DocumentChunkingService>();
            services.AddScoped<ITextHighlightingService, TextHighlightingService>();

            services.Configure<S3StorageOptions>(builder.Configuration.GetRequiredSection("S3Storage"));
        }
    }
}
