using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using OrganizationKnowledgeManager.Backend.Domain.Documents;
using OrganizationKnowledgeManager.Backend.Endpoints.Filters;
using OrganizationKnowledgeManager.Backend.Features.Documents;

namespace OrganizationKnowledgeManager.Backend.Endpoints;

public class DocumentEndpoints : IEndpointGroup
{
    public void MapEndpoints(RouteGroupBuilder builder)
    {
        var group = builder.MapGroup("/documents");

        group.MapGet("/{id:guid}",
            async Task<Results<FileStreamHttpResult, JsonHttpResult<Result<GetDocumentResponse>>>> (
                [FromRoute] Guid id,
                IMediator mediator,
                CancellationToken cancellationToken) =>
        {
            var response = await mediator.Send(new GetDocumentQuery(id), cancellationToken);

            if (!response.IsSuccess)
                return response.ToTypedResult();

            var document = response.Value;
            
            return TypedResults.File(document.Stream, document.ContentType, document.FileName);
        });
        
        group.MapPost("/", async Task<Result<Unit>> (
            [FromForm] UploadDocumentRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            if (!Document.AllowedContentTypes.Contains(request.Document.ContentType))
                return Result.Invalid(new ValidationError("Unsupported document type"));
            
            if (request.Document.Length > Document.MaxSize)
                return Result.Invalid(new ValidationError("Document size is too large"));
            
            return await mediator.Send(new UploadDocumentCommand(request.Document), cancellationToken);
        });
    }

    public record UploadDocumentRequest(IFormFile Document);
}
