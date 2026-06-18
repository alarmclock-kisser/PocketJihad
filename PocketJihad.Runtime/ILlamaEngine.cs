// File: ILlamaEngine.cs
using PocketJihad.Shared;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace PocketJihad.Runtime
{
    /// <summary>
    /// Wraps the real Llama library – returns a collection of <see cref="ModelInfo"/>.
    /// </summary>
    public interface ILlamaEngine
    {
        Task<IReadOnlyCollection<ModelInfo>> LoadAllModelsAsync(
            IEnumerable<string>? additionalDirectories = null,
            CancellationToken ct = default);
    }
}