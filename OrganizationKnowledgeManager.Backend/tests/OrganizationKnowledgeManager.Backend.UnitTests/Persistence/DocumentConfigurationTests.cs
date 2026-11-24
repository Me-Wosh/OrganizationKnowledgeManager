using OrganizationKnowledgeManager.Backend.Domain.Documents;

namespace OrganizationKnowledgeManager.Backend.UnitTests.Persistence;

public class DocumentConfigurationTests : EntityFrameworkTestBase
{
    [Fact]
    public void Configure_SetsMaximumFileNameColumnLength()
    {
        var fileName = GetProperty<Document>(nameof(Document.FileName));
        Assert.Equal(Document.MaxFileNameLength, fileName.GetMaxLength());
    }
    
    [Fact]
    public void Configure_SetsMaximumContentTypeColumnLength()
    {
        var contentType = GetProperty<Document>(nameof(Document.ContentType));
        Assert.Equal(Document.MaxContentTypeLength, contentType!.GetMaxLength());
    }
    
    [Fact]
    public void Configure_SetsGinIndexForRolesColumn()
    {
        var documentType = GetEntityType<Document>();
        var rolesIndex = Assert.Single(documentType.GetIndexes(), index =>
            index.Properties.Any(property => property.Name == nameof(Document.AllowedRoles)));
        Assert.Equal("gin", rolesIndex.FindAnnotation("Npgsql:IndexMethod")?.Value);
    }
}
