using System.Text;
using TCP_PR;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string mode = args.Length > 0 ? args[0].ToLowerInvariant() : "";

switch (mode)
{
    case "server":
        {
            using var cts = new CancellationTokenSource();
            Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };
            await EchoServer.RunAsync(EchoServer.DefaultPort, cts.Token);
            break;
        }

    case "chat-server":
        {
            using var cts = new CancellationTokenSource();
            Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };
            await ChatServer.RunAsync(ChatServer.DefaultPort, cts.Token);
            break;
        }

    default:
        Console.WriteLine("Режимы: server | chat-server");
        break;
}
