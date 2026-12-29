using System;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EveOPreview.Services.Implementation;

internal static class EveXoOverlayServer
{
    private static int _started;

    public static void Start()
    {
        if (Interlocked.Exchange(ref _started, 1) == 1)
        {
            return;
        }

        _ = Task.Run(ListenAsync);
    }

    private static async Task ListenAsync()
    {
        while (true)
        {
            try
            {
                await using var pipe = new NamedPipeServerStream(
                    EveXoOverlayProtocol.PipeName,
                    PipeDirection.In,
                    1,
                    PipeTransmissionMode.Byte,
                    PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                await pipe.WaitForConnectionAsync().ConfigureAwait(false);
                using var reader = new StreamReader(pipe, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, bufferSize: 1024, leaveOpen: true);
                var text = await reader.ReadToEndAsync().ConfigureAwait(false);
                if (EveXoOverlayProtocol.TryParse(text, out var rows))
                {
                    EveXoOverlayStore.Replace(rows);
                }
            }
            catch (Exception)
            {
                await Task.Delay(250).ConfigureAwait(false);
            }
        }
    }
}
