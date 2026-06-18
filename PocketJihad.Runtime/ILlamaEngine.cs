// File: ILlamaEngine.cs
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PocketJihad.Shared;

namespace PocketJihad.Runtime
{
    /// <summary>
    /// Abstraktion über die eigentliche LLama‑Bibliothek.
    /// </summary>
    public interface ILlamaEngine
    {
        /// <summary>
        /// Erzeugt ein fertiges <see cref="ModelInfo"/>‑Objekt für das gegebene Root‑Verzeichnis.
        /// </summary>
        Task<IReadOnlyCollection<ModelInfo>> LoadAllModelsAsync(
            IEnumerable<string>? additionalDirectories = null,
            CancellationToken ct = default);
    }
}