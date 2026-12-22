using System.Text;
using LLama.Abstractions;
using LLama.Common;
using LLama.Sampling;
using OrganizationKnowledgeManager.Backend.Features.Documents.Interfaces;

namespace OrganizationKnowledgeManager.Backend.Infrastructure.Documents;

public class TextHighlightingService(ILLamaExecutor executor) : ITextHighlightingService
{
    public async Task<Result<string>> GetHighlightSubstring(
        string documentChunkContent,
        string userQuery,
        CancellationToken cancellationToken)
    {
        var prompt = $"""
                      <|im_start|>system
                      You are a verbatim text extraction tool. Your only task is to copy the single exact sentence or phrase from the <document> that best matches the <query>.
                      Rules:
                      - Copy character-for-character in the original language, preserving all diacritics.
                      - Output ONLY the copied text from <document>.
                      - Never output the <query> itself.
                      - Always output the closest verbatim sentence from the chunk even if the relevance is weak, never refuse or state that no match was found.
                      - Do not translate, paraphrase, explain, or add quotes.<|im_end|>
                      <|im_start|>user
                      <document>
                      {documentChunkContent}
                      </document>

                      <query>{userQuery}</query>

                      Copy the single most relevant verbatim sentence or phrase from <document>:<|im_end|>
                      <|im_start|>assistant
                      """;

        var inferenceParams = new InferenceParams
        {
            MaxTokens = 180,
            AntiPrompts = ["<|im_end|>", "<|endoftext|>"],
            SamplingPipeline = new DefaultSamplingPipeline
            {
                Temperature = 0
            }
        };

        var stringBuilder = new StringBuilder();

        await foreach (var word in executor.InferAsync(prompt, inferenceParams, cancellationToken))
        {
            stringBuilder.Append(word);
        }
        
        var highlightedSubstring = stringBuilder.ToString().Trim().ReplaceLineEndings("").Replace("\t", "");
        
        if (string.IsNullOrEmpty(highlightedSubstring))
            return Result.Error("Highlighted substring is empty");
        
        if (highlightedSubstring.Length > documentChunkContent.Length)
            return Result.Error("Highlighted substring is longer than document chunk content");
        
        if (!documentChunkContent.Contains(highlightedSubstring))
            return Result.Error("Highlighted substring was not found in document chunk content");
        
        return Result.Success(highlightedSubstring);
    }
}
