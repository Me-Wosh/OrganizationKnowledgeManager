using OrganizationKnowledgeManager.Backend.Domain.Documents;

namespace OrganizationKnowledgeManager.Backend.Features.Documents.Interfaces;

public interface IDocumentChunkingService
{
    Task<Result<IEnumerable<DocumentChunk>>> ChunkDocument(
        Stream document,
        string fileName,
        CancellationToken cancellationToken);
}
