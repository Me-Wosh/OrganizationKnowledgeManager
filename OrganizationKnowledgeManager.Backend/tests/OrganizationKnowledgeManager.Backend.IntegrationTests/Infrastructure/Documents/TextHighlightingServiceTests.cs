using Microsoft.Extensions.DependencyInjection;
using OrganizationKnowledgeManager.Backend.Features.Documents.Interfaces;

namespace OrganizationKnowledgeManager.Backend.IntegrationTests.Infrastructure.Documents;

public class TextHighlightingServiceTests(NoDockerServicesWebApplicationFactory webApplicationFactory) 
    : IClassFixture<NoDockerServicesWebApplicationFactory>
{
    [Fact]
    public async Task GetHighlightSubstring_HighlightsSubstring()
    {
        const string documentChunkContent = "# Dokumentacja Techniczna: Przemysłowy Kontroler Logiczny PLC-M400 ## 2." +
                                            " Budowa i Parametry Pracy\n\nObudowa kontrolera została wykonana z " + 
                                            "trudnopalnego poliwęglanu, przystosowanego do montażu na standardowej " + 
                                            "szynie DIN wewnątrz szaf sterowniczych. Urządzenie zasilane jest " + 
                                            "napięciem stałym 24 V i wyposażone w szesnaście wejść optoizolowanych " + 
                                            "oraz dwanaście wyjść przekaźnikowych. Na panelu przednim znajduje się " + 
                                            "monochromatyczny wyświetlacz diagnostyczny, diody sygnalizujące stan " + 
                                            "poszczególnych kanałów oraz port komunikacyjny Ethernet do integracji z " +
                                            "siecią zakładową.";
        const string userQuery = "biało-czarny ekran do diagnostyki";
        await using var scope = webApplicationFactory.Services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<ITextHighlightingService>();
        
        var highlightedSubstringResult = await service.GetHighlightSubstring(
            documentChunkContent,
            userQuery,
            CancellationToken.None);
        
        var highlightedSubstring = highlightedSubstringResult.Value;
        
        Assert.True(highlightedSubstringResult.IsSuccess);
        Assert.NotEmpty(highlightedSubstring);
        Assert.Contains(highlightedSubstring, documentChunkContent);
        Assert.True(highlightedSubstring.Length <= documentChunkContent.Length);
    }
}
