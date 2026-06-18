// File: IModelDiscovery.cs
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PocketJihad.Runtime
{
    public interface IModelDiscovery
    {
        /// <summary>
        /// Ermittelt sämtliche Modell‑Root‑Verzeichnisse (z. B. Ordner, in denen *.gguf‑Dateien liegen).
        /// </summary>
        Task<IReadOnlyCollection<string>> GetModelRootsAsync(
            IEnumerable<string>? additionalDirectories = null,
            System.Threading.CancellationToken ct = default);
    }
}