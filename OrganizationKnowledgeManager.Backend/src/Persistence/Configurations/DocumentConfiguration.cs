using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrganizationKnowledgeManager.Backend.Domain.Documents;

namespace OrganizationKnowledgeManager.Backend.Persistence.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder
            .Property(document => document.FileName)
            .HasMaxLength(Document.MaxFileNameLength);
        
        builder
            .Property(document => document.ContentType)
            .HasMaxLength(Document.MaxContentTypeLength);

        builder
            .HasIndex(document => document.AllowedRoles)
            .HasMethod("gin");
    }
}
