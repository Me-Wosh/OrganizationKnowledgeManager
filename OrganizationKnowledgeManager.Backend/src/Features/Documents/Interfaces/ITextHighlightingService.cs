namespace OrganizationKnowledgeManager.Backend.Features.Documents.Interfaces;

public interface ITextHighlightingService
{
    Task<Result<string>> GetHighlightSubstring(
        string documentChunkContent,
        string userQuery,
        CancellationToken cancellationToken);
}
