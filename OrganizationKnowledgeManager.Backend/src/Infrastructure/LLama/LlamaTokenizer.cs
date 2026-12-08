using LLama;
using LLama.Common;
using OrganizationKnowledgeManager.Backend.Features.Documents.Interfaces;

namespace OrganizationKnowledgeManager.Backend.Infrastructure.LLama;

public class LlamaTokenizer(LLamaWeights weights, ModelParams modelParams) : ITokenizer
{
    public int CountTokens(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;
        
        return weights.Tokenize(text, true, false, modelParams.Encoding).Length;
    }
}
