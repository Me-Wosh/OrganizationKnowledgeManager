using System.Reflection;
using OrganizationKnowledgeManager.Backend.Endpoints;
using OrganizationKnowledgeManager.Backend.Endpoints.Filters;

namespace OrganizationKnowledgeManager.Backend.Configuration;

public static class EndpointsConfiguration
{
    extension(WebApplication app)
    {
        public void MapEndpoints()
        {
            var api = app.MapGroup("/api")
                .DisableAntiforgery();

            api.AddEndpointFilter<ArdalisResultMapper>();

            var endpointGroups = Assembly.GetExecutingAssembly()
                .DefinedTypes
                .Where(t => t.IsAssignableTo(typeof(IEndpointGroup)) && !t.IsInterface && !t.IsAbstract);

            foreach (var group in endpointGroups)
            {
                var instance = Activator.CreateInstance(group) as IEndpointGroup;
                instance?.MapEndpoints(api);
            }
        }
    }
}
