using System.Threading.Tasks;

namespace DodoPayments.Client.Tests.Services;

public class AuditLogServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var auditEntry = await this.client.AuditLogs.Retrieve(
            "id",
            new(),
            TestContext.Current.CancellationToken
        );
        auditEntry.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.AuditLogs.List(new(), TestContext.Current.CancellationToken);
        page.Validate();
    }
}
