using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using OrganizationKnowledgeManager.Backend.Persistence;

namespace OrganizationKnowledgeManager.Backend.UnitTests;

public abstract class EntityFrameworkTestBase : IDisposable
{
    private readonly DbContext _dbContext;

    protected EntityFrameworkTestBase()
    {
        var options = new DbContextOptionsBuilder<OrganizationKnowledgeManagerDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _dbContext = new OrganizationKnowledgeManagerDbContext(options);
    }
    
    public void Dispose() => _dbContext.Dispose();
    
    protected IReadOnlyEntityType GetEntityType<TEntity>() where TEntity : class =>
        _dbContext.Model.FindEntityType(typeof(TEntity))!;
    
    protected IReadOnlyProperty GetProperty<TEntity>(string propertyName) where TEntity : class =>
        GetEntityType<TEntity>().FindProperty(propertyName)!;
}
