// File: ModelInfo.cs
using System;

namespace PocketJihad.Shared
{
    /// <summary>
    /// Immutable Model‑Meta‑Daten.  Nur Daten, keine Logik mehr.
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