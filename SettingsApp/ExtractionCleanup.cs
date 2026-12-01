// -------------------------------------------------------------------------------------
// <copyright file="ExtractionCleanup.cs">
//   Copyright (c) 2026 Michael Ryan
//   Licensed under the MIT License. See LICENSE file in the project root.
// </copyright>
// -------------------------------------------------------------------------------------

namespace StrangeLens.SettingsApp;

using System;
using System.IO;
using System.Threading.Tasks;

/// <summary>
///    Removes files unpacked by older versions of this app.
/// </summary>
/// <remarks>
///    A single-file publish of a WinUI 3 app unpacks its bundled files on first run to
///    <c>%TEMP%\.net\&lt;exe name&gt;\&lt;hash&gt;\</c>, with a new hash folder for every build. .NET
///    never removes old ones, so each update would leave the previous version's files behind
///    (241 MB per version for the self-contained 1.4.0 and earlier). This deletes every sibling
///    of the folder the running copy was unpacked to.
/// </remarks>
internal static class ExtractionCleanup
{
   /// <summary>Starts the cleanup on a background thread; never throws and never blocks startup.</summary>
   internal static void RemoveStaleExtractionsInBackground()
   {
      _ = Task.Run(RemoveStaleExtractions);
   }

   private static void RemoveStaleExtractions()
   {
      try
      {
         var current = Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory);
         var exePath = Environment.ProcessPath;
         var exeDirectory = Path.GetDirectoryName(exePath);

         // Only a single-file bundle runs from a folder other than the exe's own. A normal
         // build (Rider, Debug) has nothing to clean up.
         if (exePath is null || exeDirectory is null || string.Equals(
                Path.TrimEndingDirectorySeparator(exeDirectory),
                current,
                StringComparison.OrdinalIgnoreCase))
         {
            return;
         }

         // The parent is the per-app folder (...\.net\StrangeLens.Settings), named after the exe.
         // Anything else means an unexpected layout, so leave it alone.
         var appRoot = Path.GetDirectoryName(current);
         if (appRoot is null || !string.Equals(
                Path.GetFileName(appRoot),
                Path.GetFileNameWithoutExtension(exePath),
                StringComparison.OrdinalIgnoreCase))
         {
            return;
         }

         foreach (var directory in Directory.EnumerateDirectories(appRoot))
         {
            if (!string.Equals(directory, current, StringComparison.OrdinalIgnoreCase))
            {
               TryDelete(directory);
            }
         }
      }
      catch (Exception)
      {
         // Cleanup is best-effort housekeeping and must never affect the app.
      }
   }

   private static void TryDelete(string directory)
   {
      try
      {
         // Rename first: Windows refuses to rename a folder while files inside it are open,
         // so a folder still used by another running version is skipped whole instead of
         // being half-deleted underneath it. The renamed folder no longer matches any build,
         // so if the delete below is interrupted, the next run removes the rest.
         var doomed = directory + ".delete";
         if (!directory.EndsWith(".delete", StringComparison.OrdinalIgnoreCase))
         {
            Directory.Move(directory, doomed);
            directory = doomed;
         }

         Directory.Delete(directory, recursive: true);
      }
      catch (Exception)
      {
         // In use, already gone, or no permission: try again next launch.
      }
   }
}
