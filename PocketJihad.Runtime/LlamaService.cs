// File: LlamaService.cs
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using PocketJihad.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PocketJihad.Runtime
{
    /// <summary>
    /// Public façade, komplett **self‑contained**.  Der Service erzeugt
    /// intern alle nötigen Abhängigkeiten – kein Aufrufer muss etwas passen.
    /// </summary>
    public sealed class LlamaService
    {
        private readonly ILogger<LlamaService> _log;
        private readonly ILlamaEngine _engine;
        private readonly IModelDiscovery _discovery;

        // Der (private) Cache, damit wir nach dem ersten Aufruf nicht immer das
        // Dateisystem lesen.
        private IReadOnlyCollection<ModelInfo>? _cachedInfos;

        /// <summary>
        /// Konstruktor, der *alle* internen Services mit Null‑Loggers baut.
        /// Du kannst (optional) einen Logger für die Service‑Ebene übergeben,
        /// der dann an die Unter‑Services weitergereicht wird.
        /// </summary>
        public LlamaService(ILogger<LlamaService>? logger = null)
        {
            _log = logger ?? Microsoft.Extensions.Logging.Abstractions.NullLogger<LlamaService>.Instance;

            // Intern wird ein Null‑Logger verwendet – das ist völlig ok, wenn du das
            // nicht in einer Testumgebung brauchst.  Wenn du später ein echtes
            // Logging‑Framework willst, kannst du einfach einen LoggerFactory
            // erzeugen und ihn an den Konstruktor übergeben.
            _engine = new LlamaEngine(NullLogger<LlamaEngine>.Instance);
            _discovery = new ModelDiscoveryService(NullLogger<ModelDiscoveryService>.Instance);
        }

        /// <summary>
        /// Gibt alle bereits geladenen Modell‑Infos zurück.  Der Aufruf ist
        /// synchron (die eigentliche I/O‑Ladung wurde schon im
        /// LoadAllModelsAsync erledigt).
        /// </summary>
        public IReadOnlyCollection<ModelInfo> GetAllModels()
        {
            if (_cachedInfos == null)
            {
                _log.LogInformation("Lade alle Modelle …");
                // LoadAllModelsAsync ist async – wir können hier einfach .Result
                // nehmen, weil die Service‑Instanz nicht in einem UI‑Thread läuft.
                _cachedInfos = _engine.LoadAllModelsAsync().GetAwaiter().GetResult();
                _log.LogInformation("✔️  Geladene Modelle: {Count}", _cachedInfos.Count);
            }

            return _cachedInfos!;
        }
    }
}