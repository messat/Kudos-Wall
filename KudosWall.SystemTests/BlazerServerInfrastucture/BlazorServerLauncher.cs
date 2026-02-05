using System.Diagnostics;
using System.Net.Sockets;

namespace KudosWall.SystemTests.BlazerServerInfrastucture;

public sealed class BlazorServerLauncher : IDisposable
{
    private readonly Process _process;
    public string BaseUrl { get; }

    public BlazorServerLauncher(string projectPath, int port)
    {
        BaseUrl = $"https://localhost:{port}/";

        var startInfo = new ProcessStartInfo() 
        {
            FileName = "dotnet",
            Arguments = $"run --project \"{projectPath}\" --urls \"{BaseUrl}\"",
            UseShellExecute = false,
            CreateNoWindow = true
        };

        _process = Process.Start(startInfo) ?? throw new Exception("Failed to start Blazor server process.");
    }

    public void WaitUntilReady(TimeSpan timeout)
    {
        var start = DateTime.UtcNow;
        var port = new Uri(BaseUrl).Port;

        while (DateTime.UtcNow - start < timeout)
        {
            if (IsPortOpen("localhost", port))
                return;

            Thread.Sleep(200);
        }

        throw new TimeoutException($"Blazor server did not start listening in time: {BaseUrl}");
    }

    private static bool IsPortOpen(string host, int port)
    {
        try
        {
            using var client = new TcpClient();
            var task = client.ConnectAsync(host, port);
            return task.Wait(TimeSpan.FromMilliseconds(200)) && client.Connected;
        }
        catch
        {
            return false;
        }
    }

    public void Dispose()
    {
        try
        {
            if (!_process.HasExited)
            {
                _process.Kill(entireProcessTree: true);
            }
        }
        catch {}

        _process.WaitForExit(3000);
    }
}
