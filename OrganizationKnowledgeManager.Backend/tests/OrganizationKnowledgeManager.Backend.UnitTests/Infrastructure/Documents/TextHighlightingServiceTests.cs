using System.Runtime.CompilerServices;
using LLama;
using LLama.Abstractions;
using LLama.Native;
using OrganizationKnowledgeManager.Backend.Infrastructure.Documents;

namespace OrganizationKnowledgeManager.Backend.UnitTests.Infrastructure.Documents;

public class TextHighlightingServiceTests
{
    [Theory]
    [InlineData(new [] { "" }, "Highlighted substring is empty")]
    [InlineData(new [] { "Na panelu przednim znajduje się monochromatyczny wyświetlacz diagnostyczny, diody sygnalizujące stan poszczególnych kanałów oraz port komunikacyjny Ethernet." }, "Highlighted substring is longer than document chunk content")]
    [InlineData(new [] { "dwanaście wyjść przekaźnikowych" }, "Highlighted substring was not found in document chunk content")]
    public async Task GetHighlightSubstring_WhenModelOutputsInvalidResponse_ReturnsErrorResult(string[] llmResponse, string errorMessage)
    {
        const string documentChunkContent =
            "Na panelu przednim znajduje się monochromatyczny wyświetlacz diagnostyczny.";
        const string userQuery = "biało-czarny ekran do diagnostyki";
        var executor = new FakeLlamaExecutor(llmResponse);
        var service = new TextHighlightingService(executor);
        
        var highlightedSubstringResult = await service.GetHighlightSubstring(
            documentChunkContent,
            userQuery,
            CancellationToken.None);
        
        Assert.Equal(ResultStatus.Error, highlightedSubstringResult.Status);
        Assert.NotEmpty(highlightedSubstringResult.Errors);
        Assert.Contains(highlightedSubstringResult.Errors, error => error == errorMessage);
    }
    
    private class FakeLlamaExecutor(IEnumerable<string> tokens) : ILLamaExecutor
    {
        public LLamaContext Context { get; }
        public bool IsMultiModal { get; }
        public MtmdWeights? ClipModel { get; }
        public List<SafeMtmdEmbed> Embeds { get; }
        
        public async IAsyncEnumerable<string> InferAsync(
            string text,
            IInferenceParams? inferenceParams = null,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            foreach (var token in tokens)
            {
                yield return token;
                await Task.Yield();
            }
        }
    }
}
