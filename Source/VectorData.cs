// -------------------------------------------------------------------------------------
// <copyright file="VectorData.cs">
//   Copyright (c) 2026 Michael Ryan
//   Licensed under the MIT License. See LICENSE file in the project root.
// </copyright>
// -------------------------------------------------------------------------------------

namespace StrangeLens;

/// <summary>Raw SVG path data for a single icon. Duotone icons supply both
///    <see cref="Primary"/> and <see cref="Secondary"/>.</summary>
internal readonly record struct VectorData(string ViewBox, string[] Primary, string[]? Secondary = null);
