namespace GateManager.Tests;

using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

public sealed class GateTesting : IClassFixture<ApiFixture>
{
    private readonly ApiFixture _apiFixture;

    public GateTesting(ApiFixture apiFixture)
    {
        _apiFixture = apiFixture;
    }

    [Fact]
    public async Task WorkEndpoint_WaitsUntilGateIsReleased()
    {
        try
        {
            CancellationTokenSource cancellationTokenSource = new();
        
            HttpClient httpClient = _apiFixture.WebApplicationFactory.CreateClient();
            httpClient.Timeout = new TimeSpan(0, 0, 30);
        
            await File.WriteAllTextAsync(IGateManager.GateLoggingFileName, "Test - Started\n", CancellationToken.None);

            Task requestTask = httpClient.GetAsync("/test",cancellationTokenSource.Token);

            await _apiFixture.GateManager.WaitUntilReached(IGateManager.BeforeDoingWorkGate, cancellationTokenSource.Token);
        
            await File.AppendAllTextAsync(IGateManager.GateLoggingFileName, "Test - Gate Released\n", CancellationToken.None);

            await cancellationTokenSource.CancelAsync();
     
            _apiFixture.GateManager.ReleaseGate("BeforeDoingWork");

            await requestTask;
        
            await File.AppendAllTextAsync(IGateManager.GateLoggingFileName, "Test - Completed\n", CancellationToken.None);
        }
        catch (Exception e)
        {
        }
    }
}
