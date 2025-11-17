using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using System.Net.Http.Json;
using TaskBoard.Data.Entities;

namespace TaskBoard.Integration.Tests;

public class BoardRealtimeTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public BoardRealtimeTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact(Skip = "Not implemented yet")]
    public async Task DragAndDrop_ShouldUpdateTaskStatus()
    {
        // Arrange
        // 1. Create a project
        // 2. Create a task in "To Do" status

        // Act
        // 3. Simulate drag-and-drop (e.g., via API call to update status)

        // Assert
        // 4. Verify task status is updated
        Assert.True(true);
    }
}
