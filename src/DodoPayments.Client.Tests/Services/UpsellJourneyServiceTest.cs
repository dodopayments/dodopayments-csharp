using System.Threading.Tasks;

namespace DodoPayments.Client.Tests.Services;

public class UpsellJourneyServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var upsellJourney = await this.client.UpsellJourneys.Retrieve(
            "id",
            new(),
            TestContext.Current.CancellationToken
        );
        upsellJourney.Validate();
    }
}
