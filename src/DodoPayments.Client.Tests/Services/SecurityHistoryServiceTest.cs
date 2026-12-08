using System.Threading.Tasks;

namespace DodoPayments.Client.Tests.Services;

public class SecurityHistoryServiceTest : TestBase
{
    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.SecurityHistory.List(
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }
}
