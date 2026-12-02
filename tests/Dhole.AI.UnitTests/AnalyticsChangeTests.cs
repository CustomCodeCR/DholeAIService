using System.Text.Json;
using Dhole.AI.Persistence.Messaging;
using Microsoft.Extensions.Configuration;

namespace Dhole.AI.UnitTests;

[TestClass]
public sealed class AnalyticsChangeTests
{
    [TestMethod]
    public void ProducerIsOptInAndEnvelopeContainsOnlyIdentityMetadata()
    {
        Assert.IsFalse(AnalyticsChange.IsEnabled(null));
        var id = Guid.NewGuid();
        var message = AnalyticsChange.Create("execution", id, "updated", DateTimeOffset.UtcNow);
        using var document = JsonDocument.Parse(message.PayloadJson);
        var root = document.RootElement;
        Assert.AreEqual(id, root.GetProperty("recordId").GetGuid());
        Assert.AreEqual(message.EventId, root.GetProperty("eventId").GetGuid());
        Assert.AreEqual("DholeAIService", root.GetProperty("sourceService").GetString());
        Assert.AreEqual(AnalyticsChange.EventName, root.GetProperty("eventName").GetString());
        Assert.IsTrue(root.EnumerateObject().Select(x => x.Name).ToHashSet().SetEquals(
            new[]{"eventId","sourceService","eventName","schemaVersion","occurredAtUtc","entityKind","recordId","action"}));
    }

    [TestMethod]
    public void StreamIsIsolatedAndConfigurationCannotRedirectToOtherChannels()
    {
        var config = new ConfigurationBuilder().Build();
        Assert.AreEqual(AnalyticsChange.StreamName, AnalyticsChange.ResolveStream(config));
        config["Redis:AnalyticsIngestion:StreamName"] = "dhole.ai.events";
        Assert.ThrowsExactly<InvalidOperationException>(() => AnalyticsChange.ResolveStream(config));
    }

    [TestMethod]
    public void RejectsUnapprovedEntity()
    {
        Assert.ThrowsExactly<ArgumentException>(() => AnalyticsChange.Create("connection", Guid.NewGuid(), "updated", DateTimeOffset.UtcNow));
    }
}
