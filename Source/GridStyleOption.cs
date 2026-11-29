// -------------------------------------------------------------------------------------
// <copyright file="GridStyleOption.cs">
//   Copyright (c) 2026 Michael Ryan
//   Licensed under the MIT License. See LICENSE file in the project root.
// </copyright>
// -------------------------------------------------------------------------------------

namespace StrangeLens
{
   using System.ComponentModel;

   public enum GridStyleOption
   {
      [Description("None")]
      None = 0,

      [Description("Solid")]
      Solid = 1,

      [Description("Dash")]
      Dash = 2,

      [Description("Dot")]
      Dot = 3,

      [Description("Dash, Dot")]
      DashDot = 4,

      [Description("Dash, Dot, Dot")]
      DashDotDot = 5,
   }
}
