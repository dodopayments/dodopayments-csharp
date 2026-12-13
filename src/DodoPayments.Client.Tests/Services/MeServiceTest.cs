using System.Threading.Tasks;

namespace DodoPayments.Client.Tests.Services;

public class MeServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var meResponse = await this.client.Me.Retrieve(
            new(),
            TestContext.Current.CancellationToken
        );
        meResponse.Validate();
    }
}
