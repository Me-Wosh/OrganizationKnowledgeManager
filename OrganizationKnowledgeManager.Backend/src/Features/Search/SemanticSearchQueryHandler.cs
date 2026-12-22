using Microsoft.EntityFrameworkCore;
using OrganizationKnowledgeManager.Backend.Features.Documents.Interfaces;
using OrganizationKnowledgeManager.Backend.Persistence;
using Pgvector.EntityFrameworkCore;

namespace OrganizationKnowledgeManager.Backend.Features.Search;

public record SemanticSearchQuery(string Query) : IQuery<SemanticSearchResponse>;

public record SemanticSearchResponse(IEnumerable<SemanticSearchResult> SearchResults);

public record SemanticSearchResult(Guid DocumentId, double Similarity, string? FoundHeading, string? FoundSubstring);

public class SemanticSearchQueryHandler(
    OrganizationKnowledgeManagerDbContext dbContext,
    IEmbeddingModel embeddingModel,
    ITextHighlightingService textHighlightingService,
    ILogger<SemanticSearchQueryHandler> logger) : IQueryHandler<SemanticSearchQuery, SemanticSearchResponse>
{
    public async Task<Result<SemanticSearchResponse>> Handle(SemanticSearchQuery query, CancellationToken cancellationToken)
    {
        var queryVector = await embeddingModel.GetEmbeddingsAsync(query.Query, cancellationToken);
        
        var similarityResult = await dbContext
            .DocumentChunks
            .Select(chunk => new
            {
                Similarity = -chunk.Embedding.MaxInnerProduct(queryVector),
                chunk.Content,
                chunk.ChunkIndex,
                HeadingContext = chunk.Metadata != null ? chunk.Metadata.HeadingContext : null,
                chunk.DocumentId,
            })
            .OrderByDescending(chunk => chunk.Similarity)
            .Take(5)
            .ToListAsync(cancellationToken);

        var searchResults = new List<SemanticSearchResult>();
        
        foreach (var result in similarityResult)
        {
            var highlightedSubstring = await textHighlightingService.GetHighlightSubstring(
                result.Content,
                query.Query,
                cancellationToken);
            
            if (!highlightedSubstring.IsSuccess)
            {
                logger.LogWarning(
                    "Found text could not be evaluated because of following errors: {Errors}",
                    highlightedSubstring.Errors);
            }
            
            searchResults.Add(new SemanticSearchResult(
                result.DocumentId,
                result.Similarity,
                result.HeadingContext,
                highlightedSubstring));
        }

        return Result.Success(new SemanticSearchResponse(searchResults));
    }
}
