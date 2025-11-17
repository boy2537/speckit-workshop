using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace TaskBoard.Integration.Tests;

public class ProjectApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ProjectApiTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact(Skip = "Needs TestContainers Postgres setup; scaffold test placeholder")] 
    public async Task GetProjects_ReturnsOk()
    {
        using var client = _factory.CreateClient();
        var resp = await client.GetAsync("/api/projects");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact(Skip = "Needs TestContainers Postgres setup; scaffold test placeholder")]
    public async Task CreateTask_ShouldCreateAndBroadcast() {
        // Arrange
        using var client = _factory.CreateClient();
        var projectId = Guid.NewGuid(); // Replace with a valid project ID after setup
        var createTaskRequest = new {
            Title = "Test Task",
            Description = "Test Description"
        };

        // Act: Create the task
        var createTaskResponse = await client.PostAsJsonAsync($"/api/projects/{projectId}/tasks", createTaskRequest);

        // Assert: Verify the response
        createTaskResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        // TODO: Add SignalR assertions here (requires SignalR client setup in test)
    }
}
