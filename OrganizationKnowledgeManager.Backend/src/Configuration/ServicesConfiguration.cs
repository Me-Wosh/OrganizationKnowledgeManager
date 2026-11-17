using Microsoft.EntityFrameworkCore;
using OrganizationKnowledgeManager.Backend.Middleware;
using OrganizationKnowledgeManager.Backend.Persistence;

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

            services.AddDbContext<OrganizationKnowledgeManagerDbContext>(options =>
            {
                options.UseNpgsql(builder.Configuration.GetConnectionString("OrganizationKnowledgeManagerDb"));
            });

            services.AddMediatR(cfg =>
            {
                cfg.LicenseKey = builder.Configuration.GetRequiredSection("MediatR:LicenseKey").Value;
                cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
            });
        }
    }
}
