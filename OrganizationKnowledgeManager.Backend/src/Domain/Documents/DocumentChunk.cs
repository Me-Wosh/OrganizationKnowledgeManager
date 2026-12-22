using Pgvector;

namespace OrganizationKnowledgeManager.Backend.Domain.Documents;

public class DocumentChunk : BaseEntity
{
    public const int ContextSize = 512;
    public const float Overlap = 0.15f;
    public const int MaxContentLength = 4096;
    public const int EmbeddingDimensions = 1024;
    
    private readonly List<Guid> _allowedRoles = [];
    
    private DocumentChunk() { }

    private DocumentChunk(string content, Vector embedding, int chunkIndex, DocumentChunkMetadata? metadata = null)
    {
        Content = content;
        Embedding = embedding;
        ChunkIndex = chunkIndex;
        Metadata = metadata;
    }

    public string Content { get; private set; } = null!;
    public Vector Embedding { get; private set; } = null!;
    public int ChunkIndex { get; private set; }
    public DocumentChunkMetadata? Metadata { get; private set; }

    public Guid DocumentId { get; private set; }
    public Document Document { get; private set; } = null!;
    public IReadOnlyCollection<Guid> AllowedRoles => _allowedRoles;

    public static Result<DocumentChunk> Create(
        string content,
        float[] embedding,
        int chunkIndex,
        DocumentChunkMetadata? metadata = null)
    {
        var validationErrors = Validate(content, embedding, chunkIndex);
        
        if (validationErrors.Count > 0)
            return Result.Invalid(validationErrors);

        return new DocumentChunk(content, new Vector(embedding), chunkIndex, metadata);
    }

    private static List<ValidationError> Validate(string content, float[] embedding, int chunkIndex)
    {
        var errors = new List<ValidationError>();
        
        if (string.IsNullOrWhiteSpace(content))
            errors.Add(new ValidationError("Content cannot be empty"));
        
        else if (content.Length > MaxContentLength)
            errors.Add(new ValidationError($"Content cannot exceed {MaxContentLength} characters"));

        var dimensions = embedding.Length;
        
        if (dimensions != EmbeddingDimensions)
        {
            errors.Add(new ValidationError(
                $"Embedding dimensions ({dimensions}) do not match expected {EmbeddingDimensions} dimensions"));
        }

        if (embedding.Any(value => !float.IsFinite(value)))
            errors.Add(new ValidationError("Embedding values must be finite"));
        
        if (chunkIndex < 0)
            errors.Add(new ValidationError("Chunk index cannot be negative"));

        return errors;
    }
}
