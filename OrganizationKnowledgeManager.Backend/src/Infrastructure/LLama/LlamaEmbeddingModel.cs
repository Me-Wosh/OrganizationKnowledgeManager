using LLama;
using OrganizationKnowledgeManager.Backend.Configuration;
using OrganizationKnowledgeManager.Backend.Features.Documents.Interfaces;

namespace OrganizationKnowledgeManager.Backend.Infrastructure.LLama;

public class LlamaEmbeddingModel(
    LLamaEmbedder embedder,
    [FromKeyedServices(ServiceKeys.EmbeddingConcurrencyLock)] SemaphoreSlim concurrencyLock) : IEmbeddingModel
{
    public async Task<float[]> GetEmbeddingsAsync(string text, CancellationToken cancellationToken)
    {
        await concurrencyLock.WaitAsync(cancellationToken);

        try
        {
            var embeddings = await embedder.GetEmbeddings(text, cancellationToken);
            return embeddings[0];
        }
        finally
        {
            concurrencyLock.Release();
        }
    }
}
