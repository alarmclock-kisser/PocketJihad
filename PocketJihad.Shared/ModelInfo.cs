// File: ModelInfo.cs
using System;
using System.IO;

namespace PocketJihad.Shared
{
    /// <summary>
    /// Immutable Modell‑Metadaten, gebaut aus dem Ergebnis der Llama‑Engine.
    /// </summary>
    public sealed record ModelInfo(
        string Name,
        string RootDirectory,
        string ModelFilePath,
        string? VisionFilePath,
        double SizeInMb,
        double? ParametersB,
        bool IsOmni,
        bool IsTernaryQuantized)
    {
        /// <summary>Ein hübscher Anzeigename (wie im alten Code).</summary>
        public string DisplayName
        {
            get
            {
                var tag = IsOmni ? "[ ☆ ] " :
                          (VisionFilePath != null ? "[ ◎ ]" : "[ ≡ ] ");

                var param = ParametersB.HasValue
                    ? ParametersB < 1
                        ? $"{(int) (ParametersB * 1000)}M"
                        : $"{(int) ParametersB}B"
                    : "?";

                return $"{tag}{Name} <{param}> ({(SizeInMb / 1024.0):F3} GB)";
            }
        }
    }
}