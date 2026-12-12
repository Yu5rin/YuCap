using System;
using System.IO;

namespace YuCap;

/// <summary>
/// Where YuCap keeps its own files. Normally %APPDATA%\YuCap (and %LOCALAPPDATA%\YuCap for update downloads).
/// Set <c>YUCAP_DATA_DIR</c> to move all of it elsewhere: every test or diagnostic run must do that, so that
/// it can never read, rewrite or delete the user's real settings.
/// </summary>
internal static class AppPaths
{
    public const string OverrideVariable = "YUCAP_DATA_DIR";

    /// <summary>The override folder as a full path, or null when the variable is not set.</summary>
    public static string? Override
    {
        get
        {
            string? env = Environment.GetEnvironmentVariable(OverrideVariable);
            return string.IsNullOrWhiteSpace(env) ? null : Path.GetFullPath(env.Trim());
        }
    }

    /// <summary>settings.json, logs, backups.</summary>
    public static string DataDir => Override
        ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YuCap");

    /// <summary>Things that belong to this PC only (update downloads).</summary>
    public static string LocalDir => Override is { } o
        ? Path.Combine(o, "local")
        : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YuCap");
}
