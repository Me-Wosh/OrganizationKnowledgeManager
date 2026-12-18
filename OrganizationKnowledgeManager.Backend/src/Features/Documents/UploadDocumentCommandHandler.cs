using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;
using OrganizationKnowledgeManager.Backend.Configuration.Options;
using OrganizationKnowledgeManager.Backend.Domain.Documents;
using OrganizationKnowledgeManager.Backend.Features.Documents.Interfaces;
using OrganizationKnowledgeManager.Backend.Persistence;

namespace OrganizationKnowledgeManager.Backend.Features.Documents;

public record UploadDocumentCommand(IFormFile Document) : ICommand<Unit>;

public class UploadDocumentCommandHandler(
    OrganizationKnowledgeManagerDbContext dbContext,
    IAmazonS3 s3,
    IDocumentChunkingService documentChunkingService,
    IOptions<S3StorageOptions> s3StorageOptions,
    ILogger<UploadDocumentCommandHandler> logger) : ICommandHandler<UploadDocumentCommand, Unit>
{
    public async Task<Result<Unit>> Handle(UploadDocumentCommand command, CancellationToken cancellationToken)
    {
        var storageKey = command.Document.FileName;

        await using var inputStream = command.Document.OpenReadStream();
        
        var documentChunkingResult = await documentChunkingService.ChunkDocument(
            inputStream,
            command.Document.FileName,
            cancellationToken);

        if (!documentChunkingResult.IsSuccess)
            return documentChunkingResult.Map();

        try
        {
            await s3.PutObjectAsync(new PutObjectRequest
            {
                BucketName = s3StorageOptions.Value.BucketName,
                Key = storageKey,
                ContentType = command.Document.ContentType,
                InputStream = inputStream
            }, cancellationToken);
        }
        catch (AmazonS3Exception exception)
        {
            logger.LogError(exception, "S3 upload failed");
            return Result.CriticalError("Document upload failed");
        }

        var document = Document.Create(
            command.Document.FileName,
            command.Document.ContentType,
            documentChunkingResult.Value);

        if (!document.IsSuccess)
        {
            try
            {
                await s3.DeleteObjectAsync(new DeleteObjectRequest
                {
                    BucketName = s3StorageOptions.Value.BucketName,
                    Key = storageKey
                }, cancellationToken);
            }
            catch (AmazonS3Exception exception)
            {
                logger.LogError(exception, "Failed to cleanup file after document metadata creation failed");
            }

            return document.Map();
        }
        
        await dbContext.Documents.AddAsync(document, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Created(Unit.Value);
    }
}
