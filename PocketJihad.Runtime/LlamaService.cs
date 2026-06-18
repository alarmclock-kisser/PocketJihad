using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LLama;
using PocketJihad.Shared;

namespace PocketJihad.Runtime
{
    public class LlamaService
    {
        private readonly AppSettings Settings;
        public readonly List<ModelInfo> ModelInfos = [];

        public LlamaService(AppSettings settings)
        {
            this.Settings = settings;

            var modelDirectories = this.GetOrUpdateModelRootDirectories();
            foreach (var modelDirectory in modelDirectories)
            {
                try
                {
                    this.ModelInfos.Add(new(modelDirectory));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading model info from directory '{modelDirectory}': {ex.Message}");
                }
            }
        }

        public IEnumerable<string> GetOrUpdateModelRootDirectories(IEnumerable<string>? additionalDirectories = null)
        {
            if (additionalDirectories != null)
            {
                this.Settings.ModelDirectories.AddRange(additionalDirectories);
            }

            var discoveredModelRoots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var configuredDirectory in this.Settings.ModelDirectories)
            {
                if (string.IsNullOrWhiteSpace(configuredDirectory))
                {
                    continue;
                }

                if (!Directory.Exists(configuredDirectory))
                {
                    Console.WriteLine($"Model directory not found: {configuredDirectory}");
                    continue;
                }

                foreach (var modelRoot in this.FindModelRootDirectories(configuredDirectory))
                {
                    discoveredModelRoots.Add(modelRoot);
                }
            }

            this.Settings.ModelDirectories = discoveredModelRoots
                .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return this.Settings.ModelDirectories;
        }

        private IEnumerable<string> FindModelRootDirectories(string baseDirectory)
        {
            var fullBasePath = Path.GetFullPath(baseDirectory);

            // If this directory itself contains gguf files, treat it as a model root.
            if (Directory.GetFiles(fullBasePath, "*.gguf", SearchOption.TopDirectoryOnly).Length > 0)
            {
                yield return fullBasePath;
            }

            foreach (var subDirectory in Directory.EnumerateDirectories(fullBasePath, "*", SearchOption.AllDirectories))
            {
                if (Directory.GetFiles(subDirectory, "*.gguf", SearchOption.TopDirectoryOnly).Length > 0)
                {
                    yield return Path.GetFullPath(subDirectory);
                }
            }
        }






    }
}
