using Microsoft.Extensions.DependencyInjection;
using OrganizationKnowledgeManager.Backend.Features.Documents.Interfaces;

namespace OrganizationKnowledgeManager.Backend.IntegrationTests.Infrastructure.Documents;

public class DocumentChunkingServiceTests(NoDockerServicesWebApplicationFactory webApplicationFactory)
    :  IClassFixture<NoDockerServicesWebApplicationFactory>
{
    [Fact]
    public async Task ChunkDocument_GivenSmallDocument_ReturnsOneChunk()
    {
        const string fileName = "SmallDocument.md";
        await using var document = File.OpenRead(GetTestDocumentPath(fileName));
        await using var scope = webApplicationFactory.Services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IDocumentChunkingService>();
        
        var chunkingResult = await service.ChunkDocument(document, fileName, CancellationToken.None);
        
        Assert.True(chunkingResult.IsSuccess);
        Assert.Single(chunkingResult.Value);
    }
    
    [Fact]
    public async Task ChunkDocument_GivenDocumentWithMultipleHeadings_ChunksDocumentByHeadingAndAppendsHeadingContext()
    {
        const string fileName = "LargeDocument.md";
        var expectedHeadingContexts = new []
        {
            "# Dokumentacja Techniczna: Przemysłowy Kontroler Logiczny PLC-M400 ## 1. Opis Ogólny",
            "# Dokumentacja Techniczna: Przemysłowy Kontroler Logiczny PLC-M400 ## 2. Budowa i Parametry Pracy",
            "# Dokumentacja Techniczna: Przemysłowy Kontroler Logiczny PLC-M400 ## 3. Procedura Uruchomienia",
            "# Dokumentacja Techniczna: Przemysłowy Kontroler Logiczny PLC-M400 ## 4. Konserwacja i Bezpieczeństwo"
        };
        await using var document = File.OpenRead(GetTestDocumentPath(fileName));
        await using var scope = webApplicationFactory.Services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IDocumentChunkingService>();
        
        var chunkingResult = await service.ChunkDocument(document, fileName, CancellationToken.None);
        var documentChunks = chunkingResult.Value.ToArray();
        
        Assert.True(chunkingResult.IsSuccess);
        Assert.Equal(4, documentChunks.Length);
        Assert.Equal(expectedHeadingContexts.Length, documentChunks.Length);
        Assert.All(documentChunks, (chunk, index) => Assert.StartsWith(expectedHeadingContexts[index], chunk.Content));
        Assert.All(documentChunks, chunk => Assert.NotNull(chunk.Metadata?.HeadingContext));
        Assert.All(documentChunks, (chunk, index) => Assert.Equal(expectedHeadingContexts[index], chunk.Metadata!.HeadingContext));
    }
    
    [Fact]
    public async Task ChunkDocument_GivenDocumentWithLargeTable_SplitsTableAndPreservesTableHeader()
    {
        const string fileName = "LargeTable.md";
        const string expectedTableHeader =
            "| ID | Nazwa Procesu | Kategoria | Opis Działania | Właściciel |\n| --- | --- | --- | --- | --- |";
        await using var document = File.OpenRead(GetTestDocumentPath(fileName));
        await using var scope = webApplicationFactory.Services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IDocumentChunkingService>();
        
        var chunkingResult = await service.ChunkDocument(document, fileName, CancellationToken.None);
        var documentChunks = chunkingResult.Value.ToArray();
        
        Assert.True(chunkingResult.IsSuccess);
        Assert.NotEmpty(documentChunks);
        Assert.NotEqual(1, documentChunks.Length);
        Assert.All(documentChunks,
            chunk => Assert.StartsWith(expectedTableHeader.Replace(" ", ""), chunk.Content.Replace(" ", "")));
    }
    
    private static string GetTestDocumentPath(string fileName)
    {
        return Path.Combine(AppContext.BaseDirectory, "TestData", "MarkdownDocuments", fileName);
    }
}
