namespace OrganizationKnowledgeManager.Backend.Features.Documents.Interfaces;

public interface IEmbeddingModel
{
    Task<float[]> GetEmbeddingsAsync(string text, CancellationToken cancellationToken);
}
