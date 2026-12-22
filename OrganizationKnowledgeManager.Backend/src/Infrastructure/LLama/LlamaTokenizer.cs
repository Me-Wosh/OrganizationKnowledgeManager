using System.Buffers;
using LLama;
using LLama.Common;
using LLama.Native;
using Microsoft.ML.Tokenizers;
using OrganizationKnowledgeManager.Backend.Configuration;

namespace OrganizationKnowledgeManager.Backend.Infrastructure.LLama;

public class LlamaTokenizer(
    [FromKeyedServices(ServiceKeys.EmbeddingWeights)] LLamaWeights weights,
    [FromKeyedServices(ServiceKeys.EmbeddingModelParams)] ModelParams modelParams) : Tokenizer
{
    protected override EncodeResults<EncodedToken> EncodeToTokens(
        string? text,
        ReadOnlySpan<char> textSpan,
        EncodeSettings settings)
    {
        var source = text ?? textSpan.ToString();

        if (source.Length == 0)
        {
            return new EncodeResults<EncodedToken>
            {
                Tokens = [],
                CharsConsumed = 0,
                NormalizedText = null
            };
        }
        
        var rawTokens = Tokenize(source);
        var limit = Math.Min(rawTokens.Length, settings.MaxTokenCount);
        
        var tokens = new List<EncodedToken>(rawTokens.Length);
        var decoder = new StreamingTokenDecoder(modelParams.Encoding, weights);
        var charOffset = 0;

        for (var i = 0; i < limit; i++)
        {
            var token = rawTokens[i];
            decoder.Add(token);
            var value = decoder.Read();

            var start = charOffset;
            var end = Math.Min(source.Length, charOffset + value.Length);

            if (i == rawTokens.Length - 1 && end < source.Length)
                end = source.Length;
            
            tokens.Add(new EncodedToken((int)token, value, new Range(start, end)));
            charOffset = end;
        }

        return new EncodeResults<EncodedToken>
        {
            Tokens = tokens,
            CharsConsumed = charOffset,
            NormalizedText = null
        };
    }

    public override OperationStatus Decode(
        IEnumerable<int> ids,
        Span<char> destination,
        out int idsConsumed,
        out int charsWritten)
    {
        var decoder = new StreamingTokenDecoder(modelParams.Encoding, weights);
        var count = 0;

        foreach (var id in ids)
        {
            decoder.Add(id);
            count++;
        }

        var decoded = decoder.Read();

        if (decoded.Length > destination.Length)
        {
            idsConsumed = 0;
            charsWritten = 0;
            return OperationStatus.DestinationTooSmall;
        }
        
        decoded.AsSpan().CopyTo(destination);
        idsConsumed = count;
        charsWritten = decoded.Length;
        
        return OperationStatus.Done;
    }
    
    protected override int CountTokens(string? text, ReadOnlySpan<char> textSpan, EncodeSettings settings)
    {
        var source = text ?? textSpan.ToString();

        if (source.Length == 0)
            return 0;

        var count = Tokenize(source).Length;
        return Math.Min(count, settings.MaxTokenCount);
    }

    private LLamaToken[] Tokenize(string text)
    {
        return weights.Tokenize(text, false, false, modelParams.Encoding);
    }
}
