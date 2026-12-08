using Amazon.S3;
using Microsoft.Extensions.Options;
using OrganizationKnowledgeManager.Backend.Configuration.Options;
using OrganizationKnowledgeManager.Backend.Persistence;

namespace OrganizationKnowledgeManager.Backend.Features.Documents;

public record GetDocumentQuery(Guid Id) : IQuery<GetDocumentResponse>; 

public record GetDocumentResponse(Stream Stream, string ContentType, string FileName);

public class GetDocumentQueryHandler(
    OrganizationKnowledgeManagerDbContext dbContext,
    IAmazonS3 s3,
    IOptions<S3StorageOptions> s3StorageOptions,
    ILogger<GetDocumentQueryHandler> logger) : IQueryHandler<GetDocumentQuery, GetDocumentResponse>
{
    public async Task<Result<GetDocumentResponse>> Handle(GetDocumentQuery query, CancellationToken cancellationToken)
    {
        var document = await dbContext.Documents.FindAsync([query.Id], cancellationToken);

        if (document is null)
            return Result.NotFound("Document not found");

        try
        {
            var @object = await s3.GetObjectAsync(
                s3StorageOptions.Value.BucketName,
                document.FileName,
                cancellationToken);
            
            return Result.Success(
                new GetDocumentResponse(@object.ResponseStream, document.ContentType, document.FileName));
        }
        catch (AmazonS3Exception exception)
        {
            logger.LogError(exception, "Failed to retrieve file \"{FileName}\" from S3",  document.FileName);
            return Result.CriticalError("Failed to retrieve document");
        }
    }
}
