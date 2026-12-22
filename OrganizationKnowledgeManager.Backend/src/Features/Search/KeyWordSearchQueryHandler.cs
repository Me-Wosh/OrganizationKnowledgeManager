using Microsoft.EntityFrameworkCore;
using OrganizationKnowledgeManager.Backend.Persistence;

namespace OrganizationKnowledgeManager.Backend.Features.Search;

public record KeyWordSearchQuery(string Query) : IQuery<KeyWordSearchResponse>;

public record KeyWordSearchResponse(IEnumerable<Guid> DocumentIds);

public class KeyWordSearchQueryHandler(OrganizationKnowledgeManagerDbContext dbContext) 
    : IQueryHandler<KeyWordSearchQuery, KeyWordSearchResponse>
{
    public async Task<Result<KeyWordSearchResponse>> Handle(KeyWordSearchQuery query, CancellationToken cancellationToken)
    {
        var documentIds = await dbContext
            .DocumentChunks
            .Include(chunk => chunk.Document)
            .Where(chunk => chunk.Content.Contains(query.Query))
            .Take(10)
            .Select(chunk => chunk.Document.Id)
            .ToListAsync(cancellationToken);

        if (documentIds.Count == 0)
            return Result.NotFound($"Searched phrase '{query.Query}' was not found");
        
        return Result.Success(new KeyWordSearchResponse(documentIds));
    }
}
