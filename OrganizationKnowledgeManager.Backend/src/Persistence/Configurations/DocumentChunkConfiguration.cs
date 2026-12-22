using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrganizationKnowledgeManager.Backend.Domain.Documents;

namespace OrganizationKnowledgeManager.Backend.Persistence.Configurations;

public class DocumentChunkConfiguration : IEntityTypeConfiguration<DocumentChunk>
{
    public void Configure(EntityTypeBuilder<DocumentChunk> builder)
    {
        builder
            .Property(documentChunk => documentChunk.Content)
            .HasMaxLength(DocumentChunk.MaxContentLength);
        
        builder
            .Property(documentChunk => documentChunk.Embedding)
            .HasColumnType($"vector({DocumentChunk.EmbeddingDimensions})");
        
        builder
            .HasIndex(documentChunk => documentChunk.Embedding)
            .HasMethod("hnsw")
            // Used embedding model produces normalized vectors so it is safe to use inner product for performance gain
            // instead of cosine distance which would re-normalize already normalized vectors
            .HasOperators("vector_ip_ops"); 
        
        builder
            .HasIndex(documentChunk => documentChunk.AllowedRoles)
            .HasMethod("gin");

        builder
            .OwnsOne(documentChunk => documentChunk.Metadata, metadata =>
            {
                metadata
                    .Property(m => m.HeadingContext)
                    .HasMaxLength(DocumentChunkMetadata.MaxHeadingContextLength);
            });
    }
}
