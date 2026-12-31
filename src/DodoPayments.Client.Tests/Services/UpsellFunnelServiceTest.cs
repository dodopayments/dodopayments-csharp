using System.Text.Json;
using System.Threading.Tasks;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Services;

public class UpsellFunnelServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var upsellFunnel = await this.client.UpsellFunnels.Create(
            new() { Name = "name" },
            TestContext.Current.CancellationToken
        );
        upsellFunnel.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var upsellFunnel = await this.client.UpsellFunnels.Retrieve(
            "id",
            new(),
            TestContext.Current.CancellationToken
        );
        upsellFunnel.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var upsellFunnel = await this.client.UpsellFunnels.Update(
            "id",
            new() { Name = "name" },
            TestContext.Current.CancellationToken
        );
        upsellFunnel.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.UpsellFunnels.List(
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task Archive_Works()
    {
        var upsellFunnel = await this.client.UpsellFunnels.Archive(
            "id",
            new(),
            TestContext.Current.CancellationToken
        );
        upsellFunnel.Validate();
    }

    [Fact]
    public async Task Publish_Works()
    {
        var upsellFunnel = await this.client.UpsellFunnels.Publish(
            "id",
            new(),
            TestContext.Current.CancellationToken
        );
        upsellFunnel.Validate();
    }

    [Fact]
    public async Task Restore_Works()
    {
        var upsellFunnel = await this.client.UpsellFunnels.Restore(
            "id",
            new(),
            TestContext.Current.CancellationToken
        );
        upsellFunnel.Validate();
    }

    [Fact]
    public async Task RetrieveProductOptions_Works()
    {
        var upsellProductOptions = await this.client.UpsellFunnels.RetrieveProductOptions(
            new(),
            TestContext.Current.CancellationToken
        );
        upsellProductOptions.Validate();
    }

    [Fact]
    public async Task RetrieveReport_Works()
    {
        var upsellReport = await this.client.UpsellFunnels.RetrieveReport(
            "id",
            new(),
            TestContext.Current.CancellationToken
        );
        upsellReport.Validate();
    }

    [Fact]
    public async Task Unpublish_Works()
    {
        var upsellFunnel = await this.client.UpsellFunnels.Unpublish(
            "id",
            new(),
            TestContext.Current.CancellationToken
        );
        upsellFunnel.Validate();
    }

    [Fact]
    public async Task UpdateDraft_Works()
    {
        var upsellFunnel = await this.client.UpsellFunnels.UpdateDraft(
            "id",
            new()
            {
                Offers =
                [
                    new()
                    {
                        Key = "key",
                        Kind = UpsellOfferKind.Purchase,
                        ProductID = "product_id",
                        Accepted = "accepted",
                        Addons =
                        [
                            new()
                            {
                                AddonID = "addon_id",
                                DefaultQuantity = 0,
                                MaxQuantity = 0,
                            },
                        ],
                        Condition = new OneClickAvailable(
                            JsonSerializer.Deserialize<JsonElement>("{}")
                        ),
                        Declined = "declined",
                        DiscountID = "discount_id",
                        Headline = "headline",
                        TimerSeconds = 0,
                    },
                ],
                Triggers = [new() { RefID = "ref_id", Scope = UpsellTriggerScope.Product }],
            },
            TestContext.Current.CancellationToken
        );
        upsellFunnel.Validate();
    }
}
