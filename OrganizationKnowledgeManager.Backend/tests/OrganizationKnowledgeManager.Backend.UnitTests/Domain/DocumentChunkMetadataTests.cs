using OrganizationKnowledgeManager.Backend.Domain.Documents;

namespace OrganizationKnowledgeManager.Backend.UnitTests.Domain;

public class DocumentChunkMetadataTests
{
    [Fact]
    public void Create_GivenHeadingContextLongerThanLimit_ReturnsInvalidResult()
    {
        var result = DocumentChunkMetadata.Create(new string('a', DocumentChunkMetadata.MaxHeadingContextLength + 1));

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Contains(result.ValidationErrors, error => error.ErrorMessage.Contains("Heading context cannot exceed"));
    }
}
