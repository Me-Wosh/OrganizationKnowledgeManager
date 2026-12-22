namespace OrganizationKnowledgeManager.Backend.Domain.Documents;

public class DocumentChunkMetadata
{
    public const int MaxHeadingContextLength = 1024;
        
    private DocumentChunkMetadata() { }

    private DocumentChunkMetadata(string? headingContext)
    {
        HeadingContext = headingContext;
    }

    public string? HeadingContext { get; private set; }
    
    public static Result<DocumentChunkMetadata> Create(string? headingContext)
    {
        var validationErrors = Validate(headingContext);
        
        if (validationErrors.Count > 0)
            return Result.Invalid(validationErrors);

        return new DocumentChunkMetadata(headingContext);
    }
    
    private static List<ValidationError> Validate(string? headingContext)
    {
        var errors = new List<ValidationError>();
        
        if (headingContext?.Length > MaxHeadingContextLength)
            errors.Add(new ValidationError($"Heading context cannot exceed {MaxHeadingContextLength} characters"));

        return errors;
    }
}
