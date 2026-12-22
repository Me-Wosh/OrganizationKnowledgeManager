using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using OrganizationKnowledgeManager.Backend.Features.Search;

namespace OrganizationKnowledgeManager.Backend.Endpoints;

public class SearchEndpoints : IEndpointGroup
{
    public void MapEndpoints(RouteGroupBuilder builder)
    {
        var group = builder.MapGroup("/search");

        group.MapPost("/semantic", async Task<Result<SemanticSearchResponse>> (
            [FromBody] SearchRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            return await mediator.Send(new SemanticSearchQuery(request.Query), cancellationToken);
        });
        
        group.MapPost("/keyword", async Task<Result<KeyWordSearchResponse>> (
            [FromBody] SearchRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            return await mediator.Send(new KeyWordSearchQuery(request.Query), cancellationToken);
        });
    }

    public record SearchRequest([MaxLength(250)] string Query);
}
