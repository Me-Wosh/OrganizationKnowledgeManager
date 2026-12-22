using OrganizationKnowledgeManager.Backend.Domain.Documents;

namespace OrganizationKnowledgeManager.Backend.UnitTests.Domain;

public class DocumentChunkTests
{
    [Fact]
    public void Create_GivenValidValues_CreatesDocumentChunk()
    {
        var embedding = new float[DocumentChunk.EmbeddingDimensions];
        embedding[0] = 0.5f;

        var result = DocumentChunk.Create(
            "chunk content",
            embedding,
            3,
            DocumentChunkMetadata.Create("heading context"));

        var documentChunk = result.Value;

        Assert.True(result.IsSuccess);
        Assert.Equal("chunk content", documentChunk.Content);
        Assert.Equal(embedding, documentChunk.Embedding.ToArray());
        Assert.Equal(3, documentChunk.ChunkIndex);
        Assert.Empty(documentChunk.AllowedRoles);
        Assert.NotNull(documentChunk.Metadata?.HeadingContext);
        Assert.Equal("heading context", documentChunk.Metadata?.HeadingContext);
    }

    [Fact]
    public void Create_GivenEmptyContent_ReturnsInvalidResult()
    {
        var result = DocumentChunk.Create("  ", new float[DocumentChunk.EmbeddingDimensions], 0);

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Contains(result.ValidationErrors, error => error.ErrorMessage.Contains("Content cannot be empty"));
    }

    [Fact]
    public void Create_GivenContentLongerThanLimit_ReturnsInvalidResult()
    {
        var result = DocumentChunk.Create(
            new string('a', DocumentChunk.MaxContentLength + 1),
            new float[DocumentChunk.EmbeddingDimensions],
            0);

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Contains(result.ValidationErrors, error => error.ErrorMessage.Contains("Content cannot exceed"));
    }

    [Fact]
    public void Create_GivenIncorrectEmbeddingDimensions_ReturnsInvalidResult()
    {
        var result = DocumentChunk.Create("chunk content", [], 0);

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Contains(result.ValidationErrors, error => error.ErrorMessage.Contains("Embedding dimensions"));
    }

    [Theory]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    [InlineData(float.NegativeInfinity)]
    public void Create_GivenNonFiniteEmbeddingValue_ReturnsInvalidResult(float value)
    {
        var embedding = new float[DocumentChunk.EmbeddingDimensions];
        embedding[0] = value;

        var result = DocumentChunk.Create("chunk content", embedding, 0);

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Contains(result.ValidationErrors, error => error.ErrorMessage.Contains("Embedding values must be finite"));
    }

    [Fact]
    public void Create_GivenNegativeChunkIndex_ReturnsInvalidResult()
    {
        var result = DocumentChunk.Create(
            "chunk content",
            new float[DocumentChunk.EmbeddingDimensions],
            -1);

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Contains(result.ValidationErrors, error => error.ErrorMessage.Contains("Chunk index cannot be negative"));
    }
}