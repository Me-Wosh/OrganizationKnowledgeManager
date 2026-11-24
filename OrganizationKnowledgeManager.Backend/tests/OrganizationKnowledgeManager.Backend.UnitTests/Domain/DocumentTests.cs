using OrganizationKnowledgeManager.Backend.Domain.Documents;

namespace OrganizationKnowledgeManager.Backend.UnitTests.Domain;

public class DocumentTests
{
    [Fact]
    public void Create_WithValidValues_CreatesDocument()
    {
        var result = Document.Create("guide.pdf", "application/pdf");

        Assert.True(result.IsSuccess);
        Assert.Equal("guide.pdf", result.Value.FileName);
        Assert.Equal("application/pdf", result.Value.ContentType);
        Assert.Empty(result.Value.AllowedRoles);
    }

    [Fact]
    public void Create_WithEmptyValues_ReturnsBothValidationErrors()
    {
        var result = Document.Create("  ", " ");

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Equal(2, result.ValidationErrors.Count());
    }

    [Fact]
    public void Create_WithFileNameLongerThanLimit_ReturnsInvalidResult()
    {
        var result = Document.Create(new string('a', Document.MaxFileNameLength + 1), "text/plain");

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Contains(result.ValidationErrors, error => error.ErrorMessage.Contains("file name"));
    }

    [Fact]
    public void Create_WithContentTypeLongerThanLimit_ReturnsInvalidResult()
    {
        var result = Document.Create("guide.txt", new string('a', Document.MaxContentTypeLength + 1));

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Contains(result.ValidationErrors, error => error.ErrorMessage.Contains("content type"));
    }
}