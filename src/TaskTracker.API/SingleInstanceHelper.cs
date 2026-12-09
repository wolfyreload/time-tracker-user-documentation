using System.IO.Pipes;
using System.Runtime.InteropServices;
using Serilog;

namespace TaskTracker.API;

public static class SingleInstanceHelper
{
    private const int AsfwAny = -1;
    private static readonly string InstanceName = $"TimeTracker-{Environment.UserName}";

    // Held for the lifetime of the process; Windows releases it when the process exits
    private static Mutex? _instanceMutex;

    public static bool TryClaimInstance()
    {
        _instanceMutex = new Mutex(true, $"Local\\{InstanceName}", out var isFirstInstance);
        if (!isFirstInstance)
        {
            _instanceMutex.Dispose();
            _instanceMutex = null;
        }

        return isFirstInstance;
    }

    public static void ActivateRunningInstance()
    {
        // Windows only lets the process the user just launched take focus, so hand that right to the running instance
        if (OperatingSystem.IsWindows())
        {
            AllowSetForegroundWindow(AsfwAny);
        }

        try
        {
            using var client = new NamedPipeClientStream(".", InstanceName, PipeDirection.Out);
            client.Connect(TimeSpan.FromSeconds(5));
            client.WriteByte(1);
        }
        catch (Exception ex) when (ex is TimeoutException or IOException)
        {
            // The running instance may still be starting up; nothing more we can do
        }
    }

    public static void ListenForActivation(Action onActivate)
    {
        Task.Run(async () =>
        {
            while (true)
            {
                try
                {
                    await using var server = new NamedPipeServerStream(
                        InstanceName,
                        PipeDirection.In,
                        1,
                        PipeTransmissionMode.Byte,
                        PipeOptions.Asynchronous
                    );
                    await server.WaitForConnectionAsync();
                    onActivate();
                }
                catch (Exception ex)
                {
                    Log.Warning(ex, "Single instance activation listener failed");
                    await Task.Delay(TimeSpan.FromSeconds(1));
                }
            }
        });
    }

    [DllImport("user32.dll")]
    private static extern bool AllowSetForegroundWindow(int processId);
}
