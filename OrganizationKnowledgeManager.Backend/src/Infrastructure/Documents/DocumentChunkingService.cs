using System.Text;
using ElBruno.MarkItDotNet;
using Microsoft.Extensions.DataIngestion;
using Microsoft.ML.Tokenizers;
using OrganizationKnowledgeManager.Backend.Domain.Documents;
using OrganizationKnowledgeManager.Backend.Features.Documents.Interfaces;

namespace OrganizationKnowledgeManager.Backend.Infrastructure.Documents;

public class DocumentChunkingService(
    MarkdownService markdownService,
    Tokenizer tokenizer,
    IEmbeddingModel embeddingModel,
    ILogger<DocumentChunkingService> logger) : IDocumentChunkingService
{
    public async Task<Result<IEnumerable<DocumentChunk>>> ChunkDocument(
        Stream document,
        string fileName,
        CancellationToken cancellationToken)
    {
        var conversionResult = await markdownService.ConvertAsync(
            document,
            Path.GetExtension(fileName),
            cancellationToken);

        if (!conversionResult.Success)
        {
            logger.LogError(
                "Failed to convert document to markdown. Error message: {ErrorMessage}",
                conversionResult.ErrorMessage);

            return Result.Error("Failed to convert document to markdown");
        }

        await using var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(conversionResult.Markdown));

        var reader = new MarkdownReader();
        
        var ingestionDocument = await reader.ReadAsync(
            memoryStream,
            fileName,
            "text/markdown",
            cancellationToken);
        
        var ingestionOptions = new IngestionChunkerOptions(tokenizer)
        {
            MaxTokensPerChunk = DocumentChunk.ContextSize,
            OverlapTokens = (int)(DocumentChunk.ContextSize * DocumentChunk.Overlap)
        };

        var chunker = new HeaderChunker(ingestionOptions);
        var documentChunks = new List<DocumentChunk>();

        await foreach (var (index, chunk) in chunker
                           .ProcessAsync(ingestionDocument, cancellationToken)
                           .Index()
                           .WithCancellation(cancellationToken))
        {
            
            var content = chunk.Content;
            var embedding = await embeddingModel.GetEmbeddingsAsync(content, cancellationToken);

            var metadata = DocumentChunkMetadata.Create(chunk.Context);

            if (!metadata.IsSuccess)
                return metadata.Map();
            
            var documentChunk = DocumentChunk.Create(
                content,
                embedding,
                index,
                metadata);
            
            if (!documentChunk.IsSuccess)
                return documentChunk.Map();
            
            documentChunks.Add(documentChunk);
        }
        
        return documentChunks;
    }
}
