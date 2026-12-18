using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using OrganizationKnowledgeManager.Backend.Persistence;
using Pgvector;

namespace OrganizationKnowledgeManager.Backend.UnitTests;

public abstract class EntityFrameworkTestBase : IDisposable
{
    private readonly DbContext _dbContext;

    protected EntityFrameworkTestBase()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _dbContext = new TestDbContext(options);
    }
    
    public void Dispose() => _dbContext.Dispose();
    
    protected IReadOnlyEntityType GetEntityType<TEntity>() where TEntity : class =>
        _dbContext.Model.FindEntityType(typeof(TEntity))!;
    
    protected IReadOnlyProperty GetProperty<TEntity>(string propertyName) where TEntity : class =>
        GetEntityType<TEntity>().FindProperty(propertyName)!;

    private class TestDbContext(DbContextOptions<TestDbContext> options)
        : OrganizationKnowledgeManagerDbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var jsonSerializerOptions = new JsonSerializerOptions();

            var vectorConverter = new ValueConverter<Vector, string>(
                v => JsonSerializer.Serialize(v.ToArray(), jsonSerializerOptions),
                v => new Vector(JsonSerializer.Deserialize<float[]>(v, jsonSerializerOptions)));

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(Vector))
                        property.SetValueConverter(vectorConverter);
                }
            }
        }
    }
}
