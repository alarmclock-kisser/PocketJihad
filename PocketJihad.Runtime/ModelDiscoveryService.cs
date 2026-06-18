// File: ModelDiscoveryService.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace PocketJihad.Runtime
{
    internal sealed class ModelDiscoveryService : IModelDiscovery
    {
        private readonly ILogger<ModelDiscoveryService> _log;

        public ModelDiscoveryService(ILogger<ModelDiscoveryService>? logger = null)
        {
            // Falls kein Logger übergeben wird, benutzen wir den Null‑Logger.
            _log = logger ?? Microsoft.Extensions.Logging.Abstractions.NullLogger<ModelDiscoveryService>.Instance;
        }

        public async Task<IReadOnlyCollection<string>> GetModelRootsAsync(
            IEnumerable<string>? additionalDirectories = null,
            CancellationToken ct = default)
        {
            // ---- 1️⃣ Konfiguration (wie aus der ursprünglichen appsettings.json) ----
            var modelDirs = new List<string>
            {
                @"D:\Models\GGUF\Others"
            };

            if (additionalDirectories != null)
                modelDirs.AddRange(additionalDirectories);

            var roots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var dir in modelDirs)
            {
                if (string.IsNullOrWhiteSpace(dir) || !Directory.Exists(dir))
                {
                    _log.LogWarning("Model directory not found: {Dir}", dir);
                    continue;
                }

                foreach (var sub in Directory.EnumerateDirectories(Path.GetFullPath(dir)!, "*", SearchOption.AllDirectories))
                {
                    if (Directory.GetFiles(sub, "*.gguf", SearchOption.TopDirectoryOnly).Any())
                    {
                        roots.Add(sub);
                    }
                }
            }

            return await Task.FromResult(
                roots.OrderBy(p => p, StringComparer.OrdinalIgnoreCase).ToArray());
        }
    }
}