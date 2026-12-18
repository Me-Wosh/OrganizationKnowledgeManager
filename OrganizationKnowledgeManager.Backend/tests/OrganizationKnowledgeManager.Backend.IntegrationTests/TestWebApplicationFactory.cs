using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Microsoft.AspNetCore.Mvc.Testing;

namespace OrganizationKnowledgeManager.Backend.IntegrationTests;

[Flags]
public enum TestServices
{
    None,
    PostgreSql,
    SeaweedFs
}

public class TestWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly ComposeContainer? _composeContainer;

    protected TestWebApplicationFactory(TestServices services)
    {
        if (services.HasFlag(TestServices.None))
            return;
        
        var builder = new ComposeBuilder("docker:cli")
            .WithComposeFile(
                Path.Combine(CommonDirectoryPath.GetSolutionDirectory().DirectoryPath, "docker-compose.yaml"));

        if (services.HasFlag(TestServices.PostgreSql))
            builder = AddPostgreSql(builder);
        
        if (services.HasFlag(TestServices.SeaweedFs))
            builder = AddSeaweedFs(builder);
        
        _composeContainer = builder.Build();
    }
    
    public async Task InitializeAsync()
    {
        if (_composeContainer is not null)
            await _composeContainer.StartAsync();
    }

    public async Task DisposeAsync()
    {
        if (_composeContainer is not null)
            await _composeContainer.StopAsync();
    }

    private static ComposeBuilder AddPostgreSql(ComposeBuilder builder)
    {
        return builder;
    }

    private static ComposeBuilder AddSeaweedFs(ComposeBuilder builder)
    {
        return builder;
    }
}

public class NoServicesWebApplicationFactory() : TestWebApplicationFactory(TestServices.None);
public class PostgreSqlOnlyWebApplicationFactory() : TestWebApplicationFactory(TestServices.PostgreSql);
public class SeaweedFsOnlyWebApplicationFactory() : TestWebApplicationFactory(TestServices.SeaweedFs);
