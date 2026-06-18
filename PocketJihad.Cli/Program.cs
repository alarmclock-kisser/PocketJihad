// File: Program.cs
using Microsoft.Extensions.Logging;
using PocketJihad.Runtime;

namespace PocketJihad.Cli
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // -----------------------------------------------------------------
            // 1️⃣ LoggerFactory (ohne extra‑Package – einfach ohne Console)
            // -----------------------------------------------------------------
            var loggerFactory = LoggerFactory.Create(builder => { });
            var logger = loggerFactory.CreateLogger<LlamaService>();

            // -----------------------------------------------------------------
            // 2️⃣ Service benutzen – kein DI‑Setup nötig, die Instanz ist
            //    bereits self‑contained.
            // -----------------------------------------------------------------
            var service = new LlamaService(logger);

            var models = service.GetAllModels();

            foreach (var m in models)
            {
                // Wir drucken einfach den hübschen Namen; kein extra logging nötig
                Console.WriteLine($"Found: {m.DisplayName}");
            }

            await Task.CompletedTask; // nur, damit Main als async ausgeführt wird
        }
    }
}