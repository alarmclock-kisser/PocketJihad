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
    /// <summary>
    /// Einfache, selbst‑contained Implementierung. 
    /// Keine externen Parameter – liest die Konfiguration aus `AppSettings.ModelDirectories`.
    /// </summary>
    internal sealed class ModelDiscoveryService : IModelDiscovery
    {
        private readonly ILogger<ModelDiscoveryService> _log;

        // ----------------------------------------------------------------------
        // Der Service braucht *keine* externe Abhängigkeit – er kann im Ctor
        // einfach mit einem Null‑Logger oder dem realen Logging‑Framework gebaut werden.
        // ----------------------------------------------------------------------
        public ModelDiscoveryService()
            : this(null) { }

        public ModelDiscoveryService(ILogger<ModelDiscoveryService>? logger)
        {
            _log = logger ?? Microsoft.Extensions.Logging.Abstractions.NullLogger<ModelDiscoveryService>.Instance;
        }

        public async Task<IReadOnlyCollection<string>> GetModelRootsAsync(
            IEnumerable<string>? additionalDirectories = null,
            CancellationToken ct = default)
        {
            // -------------------------------------------------------------
            // 1️⃣  Konfiguration einlesen (hier als statisches Beispiel)
            // -------------------------------------------------------------
            var modelDirs = new List<string>
            {
                // Dies ist exakt das, was du im Original-AppSettings.json hast:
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

                var subDirs = Directory.EnumerateDirectories(Path.GetFullPath(dir)!, "*", SearchOption.AllDirectories);

                foreach (var sub in subDirs)
                {
                    if (Directory.GetFiles(sub, "*.gguf", SearchOption.TopDirectoryOnly).Any())
                        roots.Add(sub);
                }
            }

            // Sortiert, aber unveränderlich zurückgeben
            return await Task.FromResult(roots
                .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
                .ToArray());
        }
    }
}