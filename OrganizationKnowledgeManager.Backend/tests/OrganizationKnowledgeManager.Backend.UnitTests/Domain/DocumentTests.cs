using OrganizationKnowledgeManager.Backend.Domain.Documents;

namespace OrganizationKnowledgeManager.Backend.UnitTests.Domain;

public class DocumentTests
{
    [Fact]
    public void Create_WithValidValues_CreatesDocument()
    {
        var result = Document.Create(
            "guide.pdf",
            "application/pdf", 
            [DocumentChunk.Create("chunk 1", new float[DocumentChunk.EmbeddingDimensions], 0)]);

        var document = result.Value;
        
        Assert.True(result.IsSuccess);
        Assert.Equal("guide.pdf", document.FileName);
        Assert.Equal("application/pdf", document.ContentType);
        Assert.Empty(document.AllowedRoles);
        Assert.Single(document.DocumentChunks);
        Assert.Equal("chunk 1", document.DocumentChunks.First().Content);
    }

    [Fact]
    public void Create_WithEmptyValues_ReturnsBothValidationErrors()
    {
        var result = Document.Create("  ", " ", []);

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Equal(2, result.ValidationErrors.Count());
    }

    [Fact]
    public void Create_WithFileNameLongerThanLimit_ReturnsInvalidResult()
    {
        var result = Document.Create(new string('a', Document.MaxFileNameLength + 1), "text/plain", []);

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Contains(result.ValidationErrors, error => error.ErrorMessage.Contains("file name"));
    }

    [Fact]
    public void Create_WithContentTypeLongerThanLimit_ReturnsInvalidResult()
    {
        var result = Document.Create("guide.txt", new string('a', Document.MaxContentTypeLength + 1), []);

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Contains(result.ValidationErrors, error => error.ErrorMessage.Contains("content type"));
    }
}