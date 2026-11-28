using System.Collections.Concurrent;
using Clc.Kanbanize.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Clc.Kanbanize.Tests;

[TestClass]
public class CardCreationTests
{
    [TestMethod]
    [DataRow(null, "primary")]
    [DataRow("", "primary")]
    [DataRow("   ", "primary")]
    [DataRow("create", "create")]
    public async Task CreateCardUsesItsConfiguredKeyAndGetCardUsesThePrimaryKey(
        string? createKey, string expectedPostKey)
    {
        await VerifyRequests(url => new KanbanizeApiClient(url, "primary", createKey), expectedPostKey);
    }

    [TestMethod]
    public async Task TwoArgumentConstructorUsesPrimaryKey()
    {
        await VerifyRequests(url => new KanbanizeApiClient(url, "primary"), "primary");
    }

    [TestMethod]
    public async Task SettingsConstructorUsesConfiguredCardCreationKey()
    {
        await VerifyRequests(url => new KanbanizeApiClient(new KanbanizeApiClientSettings
        {
            Url = url,
            ApiKey = "primary",
            CardCreateApiKey = "create"
        }), "create");
    }

    private static async Task VerifyRequests(Func<string, KanbanizeApiClient> makeClient, string expectedPostKey)
    {
        var requests = new ConcurrentQueue<(string Method, string Path, string Key)>();
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        await using var app = builder.Build();
        app.Run(async context =>
        {
            var request = context.Request;
            requests.Enqueue((request.Method, request.Path.ToString(), request.Headers["apikey"].ToString()));
            var body = HttpMethods.IsPost(request.Method)
                ? """{"data":[{"card_id":123}]}"""
                : """{"data":{"card_id":123}}""";
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(body);
        });
        await app.StartAsync();

        var client = makeClient(app.Urls.Single());
        var created = client.CreateCard(new NewCardRequest { title = "Test card" });
        var fetched = client.GetCard(123);

        CollectionAssert.AreEqual(new[]
        {
            ("POST", "/api/v2/cards", expectedPostKey),
            ("GET", "/api/v2/cards/123", "primary")
        }, requests.ToArray());
        Assert.AreEqual(123, created.Data.Single().card_id);
        Assert.AreEqual(123, fetched.Data.card_id);
    }
}
