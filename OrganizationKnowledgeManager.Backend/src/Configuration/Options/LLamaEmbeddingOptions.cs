namespace OrganizationKnowledgeManager.Backend.Configuration.Options;

public class LLamaEmbeddingOptions
{
    public required string ModelPath { get; init; }
    public int GpuLayerCount { get; init; }
    public int MaxThreads { get; init; }
    public int MaxConcurrentRequests { get; init; }
}
