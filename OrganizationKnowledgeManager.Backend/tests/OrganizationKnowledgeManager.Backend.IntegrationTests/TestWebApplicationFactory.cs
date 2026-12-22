using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Microsoft.AspNetCore.Mvc.Testing;

namespace OrganizationKnowledgeManager.Backend.IntegrationTests;

[Flags]
public enum TestDockerServices
{
    None,
    PostgreSql,
    SeaweedFs
}

public class TestWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly ComposeContainer? _composeContainer;

    protected TestWebApplicationFactory(TestDockerServices services)
    {
        if (services.HasFlag(TestDockerServices.None))
            return;
        
        var builder = new ComposeBuilder("docker:cli")
            .WithComposeFile(
                Path.Combine(CommonDirectoryPath.GetSolutionDirectory().DirectoryPath, "docker-compose.yaml"));

        if (services.HasFlag(TestDockerServices.PostgreSql))
            builder = AddPostgreSql(builder);
        
        if (services.HasFlag(TestDockerServices.SeaweedFs))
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

public class NoDockerServicesWebApplicationFactory() : TestWebApplicationFactory(TestDockerServices.None);
public class PostgreSqlOnlyWebApplicationFactory() : TestWebApplicationFactory(TestDockerServices.PostgreSql);
public class SeaweedFsOnlyWebApplicationFactory() : TestWebApplicationFactory(TestDockerServices.SeaweedFs);
