namespace OrganizationKnowledgeManager.Backend.Configuration;

public static class ServiceKeys
{
    public const string EmbeddingModelParams = nameof(EmbeddingModelParams);
    public const string LLMModelParams = nameof(LLMModelParams);
    public const string EmbeddingWeights = nameof(EmbeddingWeights);
    public const string LLMWeights = nameof(LLMWeights);
    public const string EmbeddingConcurrencyLock = nameof(EmbeddingConcurrencyLock);
    public const string LLMConcurrencyLock = nameof(LLMConcurrencyLock);
}
