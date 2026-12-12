using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace YuCap;

/// <summary>
/// Where YuCap keeps its own files. Normally %APPDATA%\YuCap (and %LOCALAPPDATA%\YuCap for update downloads).
/// Set <c>YUCAP_DATA_DIR</c> to a full path to move settings, logs and update downloads elsewhere: every test or
/// diagnostic run must do that, so that it can never read, rewrite or delete the user's real settings. (Snapshots,
/// test reports and the training folder have their own places.)
/// </summary>
internal static class AppPaths
{
    public const string OverrideVariable = "YUCAP_DATA_DIR";

    /// <summary>The variable is set but is not a full path. The program then stops: falling back to the real folder
    /// is exactly what a test with a mistyped variable must never do.</summary>
    public static bool OverrideInvalid =>
        Environment.GetEnvironmentVariable(OverrideVariable) is { } env && !Path.IsPathFullyQualified(env.Trim());

    /// <summary>The override folder as a full path, or null when the variable is not set.</summary>
    public static string? Override
    {
        get
        {
            string? env = Environment.GetEnvironmentVariable(OverrideVariable);
            if (env == null) return null;
            if (OverrideInvalid) throw new InvalidOperationException(OverrideVariable + " must be a full path");
            return Path.GetFullPath(env.Trim());
        }
    }

    /// <summary>Appended to the single-instance name, so that a run with its own folder never hands its command line to
    /// the user's running YuCap (which would then save what the switches changed).</summary>
    public static string InstanceSuffix => Override is { } o
        ? "." + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(o.ToUpperInvariant())))[..16]
        : "";

    /// <summary>settings.json, logs, backups.</summary>
    public static string DataDir => Override
        ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YuCap");

    /// <summary>Things that belong to this PC only (update downloads).</summary>
    public static string LocalDir => Override is { } o
        ? Path.Combine(o, "local")
        : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YuCap");
}
