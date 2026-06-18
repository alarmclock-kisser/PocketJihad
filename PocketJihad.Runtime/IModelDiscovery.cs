// File: IModelDiscovery.cs
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace PocketJihad.Runtime
{
    /// <summary>
    /// Finds all directories that contain at least one *.gguf file.
    /// </summary>
    public interface IModelDiscovery
    {
        Task<IReadOnlyCollection<string>> GetModelRootsAsync(
            IEnumerable<string>? additionalDirectories = null,
            CancellationToken ct = default);
    }
}