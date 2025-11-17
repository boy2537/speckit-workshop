using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskBoard.Components;
using TaskBoard.Data;
using TaskBoard.Services;

namespace TaskBoard.PerformanceTests
{
    public class BoardLatencyTest
    {
        private readonly WebApplicationFactory<Program> _factory;

        public BoardLatencyTest(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task BoardLatencyTestAsync()
        {
            // Create a new instance of the web application factory
            var factory = _factory.WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");
                builder.UseStartup<Program>();
            });

            // Create a new instance of the web application
            var app = factory.CreateClient();

            // Send a GET request to the board endpoint
            var response = await app.GetAsync("/api/projects/1/tasks");

            // Check if the response was successful
            response.EnsureSuccessStatusCode();

            // Get the latency from the response headers
            var latency = response.Headers.GetValues("X-Response-Time").First();

            // Print the latency to the console
            Console.WriteLine("Board latency: " + latency);
        }
    }
}