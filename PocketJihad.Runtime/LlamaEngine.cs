// File: LlamaEngine.cs
using LLama;                       // <-- NuGet‑Package LLama
using Microsoft.Extensions.Logging;
using PocketJihad.Shared;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PocketJihad.Runtime
{
    internal sealed class LlamaEngine : ILlamaEngine
    {
        private readonly ILogger<LlamaEngine> _log;

        public LlamaEngine(ILogger<LlamaEngine>? logger = null)
        {
            _log = logger ?? Microsoft.Extensions.Logging.Abstractions.NullLogger<LlamaEngine>.Instance;
        }

        public async Task<IReadOnlyCollection<ModelInfo>> LoadAllModelsAsync(
            IEnumerable<string>? additionalDirectories = null,
            CancellationToken ct = default)
        {
            var discovery = new ModelDiscoveryService((ILogger<ModelDiscoveryService>) _log);
            var roots = await discovery.GetModelRootsAsync(additionalDirectories, ct);

            var list = new List<ModelInfo>();

            foreach (var root in roots)
            {
                try
                {
                    var info = await LoadModelAsync(root, ct);
                    if (info != null)
                    {
                        list.Add(info);
                    }
                }
                catch (Exception ex) when (ex is IOException)
                {
                    // IO errors (missing files, permission …) loggen, aber nicht aborten
                    _log.LogError(ex, "Fehler beim Laden des Modells aus {Root}", root);
                }
                // Andere Exceptions werden *nicht* abgefangen – sie propagieren nach oben,
                // weil die Service‑Logik sie dort schon kann.
            }

            return list;
        }

        // -----------------------------------------------------------------
        // Einzelner Modell‑Loader (der eigentliche LLM‑Wrapper wird hier
        // durch die LLama‑Bibliothek ersetzt).  Für das Minimal‑Beispiel
        // erzeugen wir einfach ein ModelInfo-Objekt aus vorhandenen Dateien.
        // -----------------------------------------------------------------
        private async Task<ModelInfo?> LoadModelAsync(string rootDirectory, CancellationToken ct)
        {
            try
            {
                ct.ThrowIfCancellationRequested();
            }
            catch
            {
                this._log.LogInformation("Laden von {Root} abgebrochen", rootDirectory);
                return null;
            }

            // 1️⃣ .gguf‑Dateien finden
            var ggufFiles = Directory.GetFiles(rootDirectory, "*.gguf", SearchOption.AllDirectories);
            if (!ggufFiles.Any())
                throw new InvalidOperationException($"Keine .gguf‑Datei in {rootDirectory}");

            var modelFile = ggufFiles[0]; // wir nehmen das erste (im Original wurden mehr geprüft)
            string? visionFile = null;

            foreach (var f in ggufFiles)
            {
                var fn = Path.GetFileName(f);
                if (new[] { "mmproj", "vision", "encoder", "projector" }
                        .Any(k => fn.Contains(k, StringComparison.OrdinalIgnoreCase)))
                {
                    visionFile = f;
                }
            }

            // 2️⃣ Parameter aus dem Ordner‑/Dateinamen auslesen (wie im alten ModelInfo‑Ctor)
            double? parameters = ParseParameterFromName(Path.GetFileName(rootDirectory));

            // 3️⃣ Omni‑Erkennung (wie im alten Code)
            bool isOmni = ggufFiles.Length > 2; // MiniCPM‑Heuristik

            // 4️⃣ Ternäre Quantisierung prüfen (Regex, exakt wie vorher)
            bool isTernary = IsTernaryQuantizedFromName(modelFile);

            // 5️⃣ Größe ermitteln
            long sizeBytes = ggufFiles.Sum(f => new FileInfo(f).Length);
            double sizeInMb = sizeBytes / (1024.0 * 1024.0);

            // 6️⃣ ModelInfo‑Objekt bauen (Immutable Record)
            var info = new ModelInfo(
                Name: Path.GetFileName(rootDirectory),
                RootDirectory: Path.GetFullPath(rootDirectory),
                ModelFilePath: modelFile,
                VisionFilePath: visionFile,
                SizeInMb: sizeInMb,
                ParametersB: parameters,
                IsOmni: isOmni,
                IsTernaryQuantized: isTernary);

            return await Task.FromResult(info);
        }

        // -----------------------------------------------------------------
        // Hilfs‑Methoden (identisch zu den alten Regex‑Tests)
        // -----------------------------------------------------------------
        private static double? ParseParameterFromName(string fileOrFolderName)
        {
            var match = System.Text.RegularExpressions.Regex.Match(
                fileOrFolderName,
                @"(?:^|[-_\s])(\d+(?:\.\d+)?)([bBmM])(?:[-_\s.]|$)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            if (!match.Success) return null;

            var number = double.Parse(match.Groups[1].Value, System.Globalization.NumberStyles.Float,
                                      System.Globalization.CultureInfo.InvariantCulture);
            var unit = match.Groups[2].Value.ToLowerInvariant();

            return unit == "b" ? number / 1000.0 : number;
        }

        private static bool IsTernaryQuantizedFromName(string filePath)
        {
            var name = Path.GetFileName(filePath);
            return System.Text.RegularExpressions.Regex.IsMatch(
                name,
                @"(?:^|[-_\s])TQ[12](?:_0)?(?:[-_\s]|$)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }
    }
}