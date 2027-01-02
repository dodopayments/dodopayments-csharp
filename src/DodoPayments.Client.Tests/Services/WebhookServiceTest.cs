using System.Threading.Tasks;

namespace DodoPayments.Client.Tests.Services;

public class WebhookServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var webhookDetails = await this.client.Webhooks.Create(
            new() { UrlValue = "url" },
            TestContext.Current.CancellationToken
        );
        webhookDetails.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var webhookDetails = await this.client.Webhooks.Retrieve(
            "whk_YdWqVEGKmSYKbsIyDxEab",
            new(),
            TestContext.Current.CancellationToken
        );
        webhookDetails.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var webhookDetails = await this.client.Webhooks.Update(
            "whk_YdWqVEGKmSYKbsIyDxEab",
            new(),
            TestContext.Current.CancellationToken
        );
        webhookDetails.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Webhooks.List(new(), TestContext.Current.CancellationToken);
        page.Validate();
    }

    [Fact]
    public async Task Delete_Works()
    {
        await this.client.Webhooks.Delete(
            "whk_YdWqVEGKmSYKbsIyDxEab",
            new(),
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public async Task RetrieveSecret_Works()
    {
        var response = await this.client.Webhooks.RetrieveSecret(
            "whk_YdWqVEGKmSYKbsIyDxEab",
            new(),
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }

    [Fact]
    public async Task Delete_DisposesTheResponse()
    {
        await TransportTest.DisposesTheResponse(this.client, client =>
            client.Webhooks.Delete(
                "whk_YdWqVEGKmSYKbsIyDxEab",
                new(),
                TestContext.Current.CancellationToken
            )
        );
    }
}
