namespace OrganizationKnowledgeManager.Backend.Domain.Documents;

public class Document : BaseEntity
{
    public const int MaxFileNameLength = 255;
    public const int MaxContentTypeLength = 255;
    public const int MaxSize = 10 * 1024 * 1024; // 10 MB
    public static readonly HashSet<string> AllowedContentTypes =
    [
        "text/plain",
        "text/markdown",
        "application/pdf",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
    ];
    
    private readonly List<Guid> _allowedRoles = [];
    private readonly List<DocumentChunk> _documentChunks = [];
    
    private Document() { }
    
    private Document(string fileName, string contentType, IEnumerable<DocumentChunk> documentChunks)
    {
        FileName = fileName;
        ContentType = contentType;
        _documentChunks.AddRange(documentChunks);
    }
    
    public string FileName { get; private set; } = null!;
    public string ContentType { get; private set; } = null!;

    public IReadOnlyCollection<Guid> AllowedRoles => _allowedRoles;
    public IReadOnlyCollection<DocumentChunk> DocumentChunks => _documentChunks;

    public static Result<Document> Create(
        string fileName,
        string contentType,
        IEnumerable<DocumentChunk> documentChunks)
    {
        var validationErrors = Validate(fileName, contentType);
        
        if (validationErrors.Count > 0)
            return Result.Invalid(validationErrors);

        return new Document(fileName, contentType, documentChunks);
    }
    
    private static List<ValidationError> Validate(string fileName, string contentType)
    {
        var errors = new List<ValidationError>();
        
        fileName = fileName.Trim();
        
        if (string.IsNullOrWhiteSpace(fileName))
            errors.Add(new ValidationError("Document file name cannot be empty"));

        else if (fileName.Length > MaxFileNameLength)
            errors.Add(new ValidationError($"Document file name cannot exceed {MaxFileNameLength} characters"));
        
        contentType = contentType.Trim();
        
        if (string.IsNullOrWhiteSpace(contentType))
            errors.Add(new ValidationError("Document content type cannot be empty"));
        
        else if (contentType.Length > MaxContentTypeLength)
            errors.Add(new ValidationError($"Document content type cannot exceed {MaxContentTypeLength} characters"));
        
        return errors;
    }
}
