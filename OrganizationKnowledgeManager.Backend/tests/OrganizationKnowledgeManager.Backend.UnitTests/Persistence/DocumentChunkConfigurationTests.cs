using OrganizationKnowledgeManager.Backend.Domain.Documents;

namespace OrganizationKnowledgeManager.Backend.UnitTests.Persistence;

public class DocumentChunkConfigurationTests : EntityFrameworkTestBase
{
    [Fact]
    public void Configure_SetsMaximumContentColumnLength()
    {
        var content = GetProperty<DocumentChunk>(nameof(DocumentChunk.Content));
        Assert.Equal(DocumentChunk.MaxContentLength, content.GetMaxLength());
    }

    [Fact]
    public void Configure_SetsVectorColumnType()
    {
        var embedding = GetProperty<DocumentChunk>(nameof(DocumentChunk.Embedding));
        Assert.Equal(
            $"vector({DocumentChunk.EmbeddingDimensions})",
            embedding.FindAnnotation("Relational:ColumnType")?.Value);
    }

    [Fact]
    public void Configure_SetsHnswIndexWithInnerProductOperatorForEmbedding()
    {
        var documentChunkType = GetEntityType<DocumentChunk>();
        var embeddingIndex = Assert.Single(documentChunkType.GetIndexes(), index =>
            index.Properties.Any(property => property.Name == nameof(DocumentChunk.Embedding)));

        Assert.Equal("hnsw", embeddingIndex.FindAnnotation("Npgsql:IndexMethod")?.Value);
        Assert.Equal(
            new[] { "vector_ip_ops" },
            embeddingIndex.FindAnnotation("Npgsql:IndexOperators")?.Value);
    }

    [Fact]
    public void Configure_SetsGinIndexForRolesColumn()
    {
        var documentChunkType = GetEntityType<DocumentChunk>();
        var rolesIndex = Assert.Single(documentChunkType.GetIndexes(), index =>
            index.Properties.Any(property => property.Name == nameof(DocumentChunk.AllowedRoles)));

        Assert.Equal("gin", rolesIndex.FindAnnotation("Npgsql:IndexMethod")?.Value);
    }
    
    [Fact]
    public void Configure_SetsMaximumHeadingContextColumnLength()
    {
        var metadata = GetEntityType<DocumentChunk>()
            .FindNavigation(nameof(DocumentChunk.Metadata))!
            .TargetEntityType;
        var headingContext = metadata.FindProperty(nameof(DocumentChunkMetadata.HeadingContext))!;

        Assert.Equal(DocumentChunkMetadata.MaxHeadingContextLength, headingContext.GetMaxLength());
    }
}
