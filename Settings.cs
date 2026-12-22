using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace YuCap;

/// <summary>
/// Persisted settings stored under %APPDATA%\YuCap\settings.json (see <see cref="AppPaths"/>). Remembers the
/// capture mode, view options, volume, and window placement across launches.
/// </summary>
public sealed class AppSettings
{
    // Capture mode (null members => auto).
    public string? ModeCompression { get; set; }
    public int? ModeWidth { get; set; }
    public int? ModeHeight { get; set; }
    public int? ModeFps { get; set; }

    // View / window options.
    public int DisplayMode { get; set; }          // VideoDisplayMode
    public bool LockAspect { get; set; } = true;
    public bool Borderless { get; set; }
    public bool AlwaysOnTop { get; set; }
    public bool MenuVisible { get; set; } = true;
    public bool StatusVisible { get; set; } = true;
    /// <summary>The same two bars while fullscreen (kept apart from the windowed choice). Both are hidden by default, as before.</summary>
    public bool FullscreenMenuVisible { get; set; }
    public bool FullscreenStatusVisible { get; set; }
    /// <summary>The info overlay (Ctrl+Shift+I), shared by windowed and fullscreen as it always was. Off by default.</summary>
    public bool InfoVisible { get; set; }
    /// <summary>情報表示: "off" | "fps" (a small FPS counter) | "full" (all lines). null = a file written by an older version; taken from <see cref="InfoVisible"/> by Normalize.</summary>
    public string? InfoMode { get; set; }
    public int Volume { get; set; } = 100;
    public int AudioBufferMs { get; set; } = AudioEngine.DefaultBufferMs;
    /// <summary>0 = written before the audio path was rebuilt (v1.9); the old defaults of the buffer (120 / 200 ms) then mean "never changed" and move to the new default once.
    /// 2 = audio follows the video device (<see cref="AudioDeviceByVideo"/>): an older file's saved audio is moved into it once, at startup.</summary>
    public int AudioSettingsVersion { get; set; }

    // Snapshot output.
    public string? SnapshotDir { get; set; }      // null => Pictures\CaptureViewer
    public string SnapshotFormat { get; set; } = "png"; // "png" | "jpg"
    /// <summary>保存したらクリップボードにもコピーする (Ctrl+S / hotkey only; burst shots are not copied).</summary>
    public bool SnapshotAlsoCopy { get; set; }
    /// <summary>プロファイルごとにフォルダを分ける: save into &lt;保存先&gt;\&lt;active profile name&gt;\.</summary>
    public bool SnapshotByProfile { get; set; }

    // Video orientation (for camera-style sources).
    public int Rotation { get; set; }             // 0 / 90 / 180 / 270
    public bool Mirror { get; set; }

    // Renderer. "mf" is the proven Media Foundation preview and stays the default;
    // "d3d" is our own Direct3D 11 swap chain, which is what makes FSR upscaling
    // possible. It is opt-in (映像 → 描画方式) until verified on a 4K monitor.
    public string Renderer { get; set; } = "mf";            // "mf" | "d3d"
    public string ScalingQuality { get; set; } = "fsr";     // "standard" | "fsr" | "anime4k" | "nvrtx" (d3d only; nvrtx = NVIDIA RTX Video Super Resolution)
    public string HdrMode { get; set; } = "off";            // "off" | "rtx" | "simple" (d3d only): show on an HDR10 swap chain when Windows HDR is on for the monitor
    public int FsrSharpness { get; set; } = 50;              // 0..100 (d3d + fsr only)
    public string NativeResScale { get; set; } = "off";      // "off" | "auto" | "480".."1440" (d3d only): shrink to the picture's real detail before scaling
    public bool ChromaGuided { get; set; } = true;
    /// <summary>自分専用モデル: the name of a trained model (%LOCALAPPDATA%\YuCapTrain\models\&lt;name&gt;.hlsl) that くっきり uses instead of the built-in network; "" = the built-in one.</summary>
    public string A4kModel { get; set; } = "";
    /// <summary>学習用の絵を集める: save full-size source frames while playing (off by default), and the size cap of the folder in GB.</summary>
    public bool TrainCapture { get; set; }
    public int TrainCapGb { get; set; } = 5;
    /// <summary>アプリの中で学習するときの前回の選び方、と「学習中は映像の重い処理を止める」。</summary>
    public int TrainMinutes { get; set; } = 30;
    public string TrainArch { get; set; } = "M";             // "M" | "L"
    public string TrainLoss { get; set; } = "edge";          // "edge" | "texture"
    public bool TrainPauseHeavy { get; set; } = true;
    public string RestoreMode { get; set; } = "off";         // "off" | "on" (d3d only): Anime4K Restore (ぼやけ取り) before upscaling           // 色のにじみを抑える (d3d only): luma-guided chroma upsampling in the convert pass

    // Picture adjustments (Direct3D renderer only), in slider units; the defaults are neutral.
    public int AdjBrightness { get; set; }                   // -100..100 (0 = unchanged)
    public int AdjContrast { get; set; } = 100;              // 0..200 (100 = unchanged)
    public int AdjSaturation { get; set; } = 100;            // 0..200 (100 = unchanged)
    public int AdjGamma { get; set; } = 100;                 // 50..200, % of gamma 1.0 (100 = unchanged)
    public int ShadowBoost { get; set; }                     // 0..3 (off / weak / medium / strong): lift dark tones, highlights untouched

    // A/V sync offset in ms, one signed value: positive delays the audio, negative makes it
    // earlier (done by delaying the video, which only the Direct3D renderer can do).
    public int AvOffsetMs { get; set; }                      // -300..300 in steps of 10 (with AvAuto: the fine trim added to the automatic part)
    public bool AvAuto { get; set; }                         // steer the offset automatically so picture and sound agree inside YuCap

    // Black-border crop (Direct3D renderer only), in SOURCE pixels before rotation; 0 = none.
    public int CropLeft { get; set; }
    public int CropTop { get; set; }
    public int CropRight { get; set; }
    public int CropBottom { get; set; }

    // Low-latency presentation (Direct3D only, experimental): present at once, tear if allowed.
    public bool LowLatency { get; set; }

    // Frame interpolation (Direct3D only): make in-between frames when the display refreshes clearly
    // faster than the video arrives (30 -> 60, 60 -> 144 ...). Off by default; costs one frame of latency.
    public bool Interpolation { get; set; }

    // Which display fullscreen uses: "" = the one the window is on; otherwise "\.\DISPLAYn|name|WxH"
    // (see Displays.cs). Not part of the video profiles: it describes the room, not the source.
    public string FullscreenDisplay { get; set; } = "";

    // ゲーム機の電源に合わせる: when the picture comes back after "no signal" (the console was switched on) go fullscreen on the
    // 全画面にするモニター; when it goes away again, optionally return to the window. Off by default: a game's black screen that stays
    // for 3 seconds, or a dark still scene with a bit of text in it, can look like the card's "No Signal" screen, and a fullscreen that jumps
    // up by itself is not something to surprise anybody with.
    public bool SignalFullscreen { get; set; }
    public bool SignalLeaveFullscreen { get; set; }

    // 配信用ウィンドウ (OBS etc. capture it): open or not, and its client size: "1920x1080", "1280x720", "2560x1440", "3840x2160" or "video".
    public bool StreamWindowOpen { get; set; }
    public string StreamWindowSize { get; set; } = "1920x1080";

    // Snapshots at the size shown on screen (FSR included) instead of the source size
    // (Direct3D only). Off by default: the saved file stays the exact source picture.
    public bool SaveDisplaySize { get; set; }

    // Per-source presets (プロファイル): up to MaxProfiles, applied from the menu or Ctrl+1..9.
    // ActiveProfile is the name last applied / saved; whether it still matches the live values
    // is worked out on demand, so editing a value never rewrites the profile behind its back.
    public const int MaxProfiles = 9;
    public List<VideoProfile> Profiles { get; set; } = new();
    public string? ActiveProfile { get; set; }

    // Session state restored across launches.
    public bool Fullscreen { get; set; }
    public bool Pip { get; set; }

    // Picture-in-picture.
    public int PipOpacity { get; set; } = 80;      // idle opacity, 0..100 (%)
    public int PipOpacityHover { get; set; } = 100; // opacity while the mouse is over the window
    public bool PipClickThrough { get; set; }
    public int PipSizePct { get; set; } = 25;      // window size as % of the source resolution
    public int PipCorner { get; set; }             // 0=右下 1=左下 2=右上 3=左上

    // Update check. The endpoint lives in the settings file rather than in code
    // so it can be repointed without a rebuild — and so the user can see where
    // the app talks to.
    public bool UpdateCheckOnStartup { get; set; } = true;
    public const string DefaultUpdateApiUrl = "https://api.github.com/repos/Yu5rin/YuCap/releases/latest";
    public string UpdateApiUrl { get; set; } = DefaultUpdateApiUrl;
    /// <summary>Recorded for diagnostics only — the startup check is not throttled.</summary>
    public string? LastUpdateCheckUtc { get; set; }
    /// <summary>A version the user declined; not offered again until a newer one appears.</summary>
    public string? SkippedUpdateVersion { get; set; }
    /// <summary>Version and SHA256 of an update downloaded and verified in the
    /// background. Persisted so it survives the restart: it is applied when the
    /// app exits or, failing that (crash, forced kill, power loss), at the next launch.</summary>
    public string? StagedUpdateVersion { get; set; }
    public string? StagedUpdateSha256 { get; set; }
    /// <summary>Version that produced the "what's new" notice, so it shows once.</summary>
    public string? LastRunVersion { get; set; }
    /// <summary>Hotkey combos already reported as conflicting, to warn only once.</summary>
    public string? HotkeyConflictNotified { get; set; }

    // Behavior.
    /// <summary>Size of the text drawn over the video (notices, info panel), as % of the automatic size
    /// (which follows the monitor DPI and the video height). 100 = 自動.</summary>
    public int OverlayTextPct { get; set; } = 100;
    public bool CursorAutoHide { get; set; } = true;
    public int CursorHideSeconds { get; set; } = 3;

    /// <summary>How many times the way out of fullscreen has been shown (it stops after a few).</summary>
    public int FullscreenHintCount { get; set; }
    public bool GlobalHotkeys { get; set; } = true;
    // The Windows recording level we overwrote when capture started, remembered
    // across restarts so "入力レベルを元に戻す" still works after relaunching —
    // and tied to the device id so it is never written back to a different
    // device than the one it was read from.
    public string? CaptureLevelDeviceId { get; set; }
    public int CaptureLevelBefore { get; set; } = -1; // -1 = nothing to restore
    // Hotkey combos stored as System.Windows.Forms.Keys values
    // (0x20000 = Ctrl, 0x40000 = Alt, 0x10000 = Shift, low bits = key). 0 = disabled.
    public int HotkeySnapshot { get; set; } = 0x20000 | 0x40000 | 0x53; // Ctrl+Alt+S
    public int HotkeyMute { get; set; } = 0x20000 | 0x40000 | 0x4D;     // Ctrl+Alt+M
    public int HotkeyPip { get; set; } = 0x20000 | 0x40000 | 0x50;      // Ctrl+Alt+P
    public int HotkeyVolumeUp { get; set; } = 0x20000 | 0x40000 | 0x26;   // Ctrl+Alt+Up
    public int HotkeyVolumeDown { get; set; } = 0x20000 | 0x40000 | 0x28; // Ctrl+Alt+Down
    public int HotkeyStyle { get; set; } = 0x20000 | 0x40000 | 0x4C;      // Ctrl+Alt+L (なめらか ⇔ 低遅延)
    /// <summary>What to do when the input changes and another profile fits it clearly better: "off" | "ask" (offer it on the OSD) | "auto".</summary>
    public string AutoProfileMode { get; set; } = "ask";
    /// <summary>Endpoint id of the audio output (speakers) to play the capture audio on; null = follow the Windows default.</summary>
    public string? AudioOutputDeviceId { get; set; }
    public string DeviceKeyword { get; set; } = "JVA14";
    /// <summary>The video / audio capture device the user last picked from the menu (symbolic link / endpoint id).
    /// Startup and hot-plug prefer it, then <see cref="DeviceKeyword"/>; null = never picked. Never some other device.</summary>
    public string? VideoDeviceId { get; set; }
    public string? AudioDeviceId { get; set; }
    /// <summary>The audio device the user picked by hand while a given video device was in use (video id -> audio endpoint id).
    /// It wins over the audio device that belongs to that video device; absent = use the paired one.</summary>
    public Dictionary<string, string>? AudioDeviceByVideo { get; set; }
    public string Language { get; set; } = "ja";  // "ja" | "en"

    // Window placement.
    public int? WindowX { get; set; }
    public int? WindowY { get; set; }
    public int? WindowW { get; set; }
    public int? WindowH { get; set; }
    public bool WindowMaximized { get; set; }

    public CaptureMode? ToMode()
    {
        if (ModeCompression is { } c && ModeWidth is int w && ModeHeight is int h && ModeFps is int f)
            return new CaptureMode(c, w, h, f);
        return null;
    }

    public void SetMode(CaptureMode? mode)
    {
        ModeCompression = mode?.Compression;
        ModeWidth = mode?.Width;
        ModeHeight = mode?.Height;
        ModeFps = mode?.Fps;
    }

    /// <summary>
    /// Clamp ranges and replace nulls a hand-edited settings.json may hold.
    /// System.Text.Json happily assigns null to a non-nullable string property
    /// (it just skips validation), which used to crash every snapshot the
    /// moment SnapshotFormat or DeviceKeyword was null instead of missing.
    /// Called once by SettingsStore.Load on every successfully parsed file.
    /// </summary>
    public void Normalize()
    {
        DisplayMode = Math.Clamp(DisplayMode, 0, 3);
        InfoMode = InfoMode is "off" or "fps" or "full" ? InfoMode : (InfoVisible ? "full" : "off");
        Volume = Math.Clamp(Volume, 0, 500);
        if (AudioSettingsVersion < 1)
        {
            // The old buffer was the whole delay, so 120 (the old default) and 200 (a common bump) were never a deliberate
            // choice for the new meaning (a safety margin). Any other value is kept.
            if (AudioBufferMs is AudioEngine.LegacyDefaultMs or AudioEngine.LegacyAltMs) AudioBufferMs = AudioEngine.DefaultBufferMs;
            AudioSettingsVersion = 1;
        }
        AudioBufferMs = Math.Clamp(AudioBufferMs, AudioEngine.MinBufferMs, AudioEngine.MaxBufferMs);
        if (Rotation is not (0 or 90 or 180 or 270)) Rotation = 0;
        PipOpacity = Math.Clamp(PipOpacity, 0, 100);
        PipOpacityHover = Math.Clamp(PipOpacityHover, 10, 100);
        PipSizePct = Math.Clamp(PipSizePct, 5, 100);
        PipCorner = Math.Clamp(PipCorner, 0, 3);
        CursorHideSeconds = Math.Clamp(CursorHideSeconds, 1, 60);

        SnapshotFormat = (SnapshotFormat ?? "png").Trim().ToLowerInvariant();
        if (SnapshotFormat is not ("png" or "jpg")) SnapshotFormat = "png";

        DeviceKeyword = string.IsNullOrWhiteSpace(DeviceKeyword) ? "JVA14" : DeviceKeyword;
        Language = Language is "ja" or "en" ? Language : "ja";
        UpdateApiUrl = string.IsNullOrWhiteSpace(UpdateApiUrl) ? DefaultUpdateApiUrl : UpdateApiUrl;

        CaptureLevelBefore = Math.Clamp(CaptureLevelBefore, -1, 100);
        if (string.IsNullOrWhiteSpace(AudioOutputDeviceId)) AudioOutputDeviceId = null;
        if (string.IsNullOrWhiteSpace(VideoDeviceId)) VideoDeviceId = null;
        if (string.IsNullOrWhiteSpace(AudioDeviceId)) AudioDeviceId = null;
        if (AudioDeviceByVideo != null)
        {
            AudioDeviceByVideo = AudioDeviceByVideo
                .Where(kv => !string.IsNullOrWhiteSpace(kv.Key) && !string.IsNullOrWhiteSpace(kv.Value))
                .ToDictionary(kv => kv.Key, kv => kv.Value);
            if (AudioDeviceByVideo.Count == 0) AudioDeviceByVideo = null;
        }
        // Settings files from before the volume hotkeys have no such entries: the property initialisers
        // already gave them their defaults. Only a combo without a key (modifiers alone) is meaningless.
        if ((HotkeyVolumeUp & 0xFFFF) == 0) HotkeyVolumeUp = 0;
        if ((HotkeyVolumeDown & 0xFFFF) == 0) HotkeyVolumeDown = 0;
        if ((HotkeyStyle & 0xFFFF) == 0) HotkeyStyle = 0;
        AutoProfileMode = AutoProfileMode is "off" or "ask" or "auto" ? AutoProfileMode : "ask";

        // Anything unrecognised (typo, hand edit, a value from a newer build) falls
        // back to the safe choice: the Media Foundation path / the FSR default.
        FullscreenDisplay = (FullscreenDisplay ?? "").Trim();
        StreamWindowSize = StreamSizes.Normalize(StreamWindowSize);
        Renderer = NormalizeRenderer(Renderer);
        ScalingQuality = NormalizeQuality(ScalingQuality);
        A4kModel = (A4kModel ?? "").Trim();
        if (A4kModel != Path.GetFileName(A4kModel)) A4kModel = "";        // a name, never a path
        TrainCapGb = Math.Clamp(TrainCapGb, 1, 500);
        TrainMinutes = Math.Clamp(TrainMinutes, 1, 600);
        TrainArch = TrainArch == "L" ? "L" : "M";
        TrainLoss = TrainLoss == "texture" ? "texture" : "edge";
        FsrSharpness = Math.Clamp(FsrSharpness, 0, 100);
        NativeResScale = NormalizeNativeRes(NativeResScale);
        RestoreMode = NormalizeRestore(RestoreMode);
        HdrMode = NormalizeHdr(HdrMode);

        // Out-of-range picture adjustments (hand edit, newer build) are clamped, never reset:
        // a clamped value is still close to what was meant, and every range ends at a safe
        // picture. Contrast 0 or saturation 0 are valid (flat grey / monochrome) on purpose.
        AdjBrightness = Math.Clamp(AdjBrightness, -100, 100);
        AdjContrast = Math.Clamp(AdjContrast, 0, 200);
        AdjSaturation = Math.Clamp(AdjSaturation, 0, 200);
        AdjGamma = Math.Clamp(AdjGamma, 50, 200);   // also keeps 1/gamma finite in the shader

        // The slider moves in 10 ms steps; snap a hand-edited value to that grid so the dialog
        // and the engines always agree on what "0" and "+30" mean.
        AvOffsetMs = SnapAvOffset(AvOffsetMs);
        ShadowBoost = Math.Clamp(ShadowBoost, 0, VideoAdjustments.MaxShadow);

        CropLeft = Math.Clamp(CropLeft, 0, MaxCrop);
        CropTop = Math.Clamp(CropTop, 0, MaxCrop);
        CropRight = Math.Clamp(CropRight, 0, MaxCrop);
        CropBottom = Math.Clamp(CropBottom, 0, MaxCrop);

        // Profiles are normalised like the top-level values. A nameless one cannot be shown in
        // the menu, a duplicate name cannot be told apart from the first, and more than nine
        // have no Ctrl+digit: all are dropped rather than repaired.
        var kept = new List<VideoProfile>();
        foreach (VideoProfile? p in Profiles ?? new List<VideoProfile>())
        {
            if (p == null) continue;
            p.Normalize();
            if (p.Name.Length == 0) continue;
            if (kept.Exists(k => string.Equals(k.Name, p.Name, StringComparison.OrdinalIgnoreCase))) continue;
            if (kept.Count >= MaxProfiles) break;
            kept.Add(p);
        }
        Profiles = kept;
        ActiveProfile = Profiles.Find(p => string.Equals(p.Name, ActiveProfile, StringComparison.OrdinalIgnoreCase))?.Name;
    }

    public const int MaxCrop = 2000;

    // Shared by AppSettings.Normalize and VideoProfile.Normalize so the two can never disagree.
    internal static string NormalizeRenderer(string? v)
    {
        v = (v ?? "mf").Trim().ToLowerInvariant();
        return v is "mf" or "d3d" ? v : "mf";
    }

    public static readonly string[] NativeResValues = { "off", "auto", "480", "576", "720", "900", "1080", "1440" };

    internal static string NormalizeRestore(string? v) => v is "on" ? v : "off";

    internal static string NormalizeHdr(string? v) => v is "rtx" or "simple" ? v : "off";

    internal static string NormalizeNativeRes(string? v)
    {
        string t = (v ?? "").Trim().ToLowerInvariant();
        return Array.IndexOf(NativeResValues, t) >= 0 ? t : "off";
    }

    internal static string NormalizeQuality(string? v)
    {
        v = (v ?? "fsr").Trim().ToLowerInvariant();
        return v is "standard" or "fsr" or "anime4k" or "nvrtx" ? v : "fsr";
    }

    internal static int SnapAvOffset(int ms) => (int)Math.Round(Math.Clamp(ms, -300, 300) / 10.0) * 10;
}

public static class SettingsStore
{
    internal static string FilePath => Path.Combine(AppPaths.DataDir, "settings.json");

    /// <summary>Dated copies of settings.json, one for each change to the profiles. They survive the loss of
    /// settings.json and its .bak; <see cref="Load"/> falls back to the newest usable one.</summary>
    private static string GenerationDir => Path.Combine(AppPaths.DataDir, "backups");

    private const int KeepGenerations = 10;

    /// <summary>
    /// True when the last <see cref="Load"/> found a settings.json that exists but
    /// could not be read/parsed (as opposed to a first run with no file at all).
    /// Reflects only the most recent call.
    /// </summary>
    public static bool LastLoadFailed { get; private set; }

    /// <summary>
    /// True when settings.json exists but could not be READ at start (held by a backup tool, antivirus or a sync client,
    /// or no permission) - as opposed to read but corrupt. The real file is then intact, so nothing may be saved over it
    /// this session: <see cref="Save"/> does nothing while this is set (the defaults this session runs with would
    /// replace every profile, hotkey and device choice).
    /// </summary>
    public static bool SaveBlocked { get; private set; }

    /// <summary>Previous version of settings.json, kept by every <see cref="Save"/>; tried when settings.json is corrupt.</summary>
    private static string BackupPath => FilePath + ".bak";

    private const int ReadTries = 5;
    private const int ReadRetryMs = 200;
    private const int KeepBadCopies = 5;

    public static AppSettings Load()
    {
        string path = FilePath;
        string? text = null;
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                if (!File.Exists(path))
                {
                    // A first run, or the file was deleted: then the copies bring it back.
                    LastLoadFailed = false;
                    return RestoreFromCopies() ?? Fresh();
                }
                text = File.ReadAllText(path);
                break;
            }
            catch (FileNotFoundException)
            {
                LastLoadFailed = false;
                return RestoreFromCopies() ?? Fresh();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                if (attempt < ReadTries)
                {
                    Log.Info($"settings: read failed ({ex.GetType().Name}: {ex.Message.Split('\n')[0]}) - retry {attempt}/{ReadTries - 1}");
                    Thread.Sleep(ReadRetryMs);
                    continue;
                }
                // Held or unreadable, but not shown to be corrupt: run with defaults and leave the real file alone.
                LastLoadFailed = true;
                SaveBlocked = true;
                Log.Info($"settings: could not read {path} ({ex.Message.Split('\n')[0]}) - running with defaults; the file will NOT be overwritten this session");
                return Fresh();
            }
        }

        if (TryParse(text, out AppSettings? loaded, out string? why))
        {
            LastLoadFailed = false;
            return loaded!;
        }

        // The file was read but is corrupt (e.g. truncated by a power loss mid-write). Keep the evidence instead of
        // silently discarding it, so the user has something to hand us if they notice lost settings.
        PreserveBadFile(path, why);

        if (RestoreFromCopies() is { } restored)
        {
            LastLoadFailed = false;
            return restored;
        }

        LastLoadFailed = true;
        return Fresh();
    }

    /// <summary>What to run with when settings.json is gone or unreadable: settings.json.bak (the previous save) with the
    /// profiles of the newest copy - the .bak is one save behind, so a profile added by the last save is only in the
    /// copy. Without a usable .bak, the newest copy that parses. Null when there is neither.</summary>
    private static AppSettings? RestoreFromCopies()
    {
        AppSettings? previous = ReadCopy(BackupPath);
        (AppSettings? latest, string? latestFile) = Generations().Select(g => (Settings: ReadCopy(g.File), File: (string?)g.File))
            .FirstOrDefault(g => g.Settings != null);
        AppSettings? s = previous ?? latest;
        if (s == null) return null;

        // The copy is written after the save it belongs to, so it is normally not older than the .bak. An older one means
        // the copies could not be written for a while: then the .bak knows the profiles better.
        if (previous != null && latest != null && File.GetLastWriteTimeUtc(latestFile!) >= File.GetLastWriteTimeUtc(BackupPath))
        {
            previous.Profiles = latest.Profiles;
            previous.ActiveProfile = previous.Profiles.Any(p => p.Name == previous.ActiveProfile)
                ? previous.ActiveProfile : latest.ActiveProfile;
        }
        // A staged update recorded in an old copy says nothing about what is on disk now.
        s.StagedUpdateVersion = null;
        s.StagedUpdateSha256 = null;
        Log.Info($"settings: restored from {(previous != null ? BackupPath : "the newest copy in " + GenerationDir)} ({s.Profiles.Count} profiles)");
        return s;
    }

    private static AppSettings? ReadCopy(string file)
    {
        try
        {
            return File.Exists(file) && TryParse(File.ReadAllText(file), out AppSettings? s, out _) ? s : null;
        }
        catch (Exception ex)
        {
            Log.Info($"settings: copy unreadable {file} - {ex.Message.Split('\n')[0]}");
            return null;
        }
    }

    /// <summary>The dated copies, newest first. "Newest" is the running number in the name, not the date: a wrong PC
    /// clock must not make an old copy win.</summary>
    private static List<(string File, int Number)> Generations()
    {
        var list = new List<(string File, int Number)>();
        try
        {
            if (!Directory.Exists(GenerationDir)) return list;
            foreach (string f in Directory.GetFiles(GenerationDir, "settings-*.json"))
            {
                string[] parts = Path.GetFileNameWithoutExtension(f).Split('-');
                if (parts.Length > 1 && int.TryParse(parts[1], out int n)) list.Add((f, n));
            }
        }
        catch (Exception ex) { Log.Info("settings: copies unreadable - " + ex.Message.Split('\n')[0]); }
        return list.OrderByDescending(g => g.Number).ToList();
    }

    /// <summary>What makes two sets of profiles different to the user: names, order and values. The learned input
    /// signature and the selected profile change by themselves while playing and would push the older copies out.</summary>
    private static string ProfileFingerprint(AppSettings s) => JsonSerializer.Serialize(s.Profiles.Select(p =>
    {
        VideoProfile c = p.Clone(p.Name);
        c.Signature = null;
        return c;
    }));

    /// <summary>After a save: keep a dated copy when the profiles differ from the newest copy. "All deleted" is kept too
    /// (so a restore does not bring them back), but someone who never had a profile gets no copies.</summary>
    private static void KeepGeneration(AppSettings settings, byte[] data)
    {
        try
        {
            List<(string File, int Number)> copies = Generations();
            if (copies.Count == 0 && settings.Profiles.Count == 0) return;
            if (copies.Count > 0 && ReadCopy(copies[0].File) is { } last
                && ProfileFingerprint(last) == ProfileFingerprint(settings)) return;

            Directory.CreateDirectory(GenerationDir);
            int number = copies.Count > 0 ? copies[0].Number + 1 : 1;
            string file = Path.Combine(GenerationDir, $"settings-{number:D6}-{DateTime.Now:yyyyMMdd_HHmmss}.json");
            File.WriteAllBytes(file, data);
            foreach (var old in Generations().Skip(KeepGenerations)) File.Delete(old.File);
        }
        catch (Exception ex) { Log.Info("settings: could not keep a copy - " + ex.Message.Split('\n')[0]); }
    }

    private static bool TryParse(string text, out AppSettings? settings, out string? why)
    {
        settings = null;
        why = null;
        try
        {
            // the literal "null" is a broken file, not "all defaults": the copies must get their turn
            settings = JsonSerializer.Deserialize<AppSettings>(text) ?? throw new InvalidDataException("empty settings");
            settings.Normalize();
            return true;
        }
        catch (Exception ex)
        {
            why = ex.GetType().Name + ": " + ex.Message.Split('\n')[0];
            settings = null;
            return false;
        }
    }

    /// <summary>Move a corrupt settings.json aside under a time-stamped name (the last few are kept; a later failure no longer
    /// deletes the only copy of the earlier one).</summary>
    private static void PreserveBadFile(string path, string? why)
    {
        try
        {
            string dir = Path.GetDirectoryName(path)!;
            string bad = Path.Combine(dir, $"settings.bad-{DateTime.Now:yyyyMMdd-HHmmss}.json");
            if (File.Exists(bad)) File.Delete(bad);
            File.Move(path, bad);
            Log.Info($"settings: load failed ({why}); moved unreadable file to {bad}");
            var old = new DirectoryInfo(dir).EnumerateFiles("settings.bad*.json")
                .OrderByDescending(f => f.LastWriteTimeUtc).Skip(KeepBadCopies).ToList();
            foreach (FileInfo f in old) { try { f.Delete(); } catch { /* ignore */ } }
        }
        catch (Exception moveEx)
        {
            Log.Info($"settings: load failed ({why}); could not preserve bad file — {moveEx.Message}");
        }
    }

    /// <summary>Defaults, through <see cref="AppSettings.Normalize"/> like a loaded file (the first-run and
    /// corrupt-file paths used to skip it, which left <c>AudioSettingsVersion</c> at 0 and re-ran the migration).</summary>
    private static AppSettings Fresh()
    {
        var s = new AppSettings();
        s.Normalize();
        return s;
    }

    public static void Save(AppSettings settings)
    {
        if (SaveBlocked)
        {
            Log.Info("settings: not saved - settings.json could not be read at start, so it is left as it is");
            return;
        }
        string path = FilePath;
        string tmp = path + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            byte[] data = new System.Text.UTF8Encoding(false).GetBytes(JsonSerializer.Serialize(settings,
                new JsonSerializerOptions { WriteIndented = true }));
            using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                fs.Write(data, 0, data.Length);
                fs.Flush(flushToDisk: true);   // on disk before the rename: a power loss must not leave an empty file in place
            }

            // Swap the temp file in atomically so a crash/power loss mid-write
            // can never leave settings.json half-written. File.Replace (and plain
            // File.Move onto a nonexistent target) are atomic renames on NTFS.
            // The version being replaced is kept as settings.json.bak (Load falls back to it).
            if (File.Exists(path))
                File.Replace(tmp, path, BackupPath, ignoreMetadataErrors: true);
            else
                File.Move(tmp, path);
            KeepGeneration(settings, data);
        }
        catch (Exception ex)
        {
            Log.Info("settings: save failed — " + ex.Message);
            try { if (File.Exists(tmp)) File.Delete(tmp); } catch { /* best effort */ }
        }
    }
}


/// <summary>
/// One per-source preset (プロファイル). Holds exactly the values that differ between sources:
/// capture mode, renderer and picture settings. Window placement, PiP, hotkeys, language and
/// the other app-wide options are deliberately not part of it.
/// </summary>
public sealed class VideoProfile
{
    public const int MaxNameLength = 32;

    public string Name { get; set; } = string.Empty;

    // Capture mode (null members => auto).
    public string? ModeCompression { get; set; }
    public int? ModeWidth { get; set; }
    public int? ModeHeight { get; set; }
    public int? ModeFps { get; set; }

    public string Renderer { get; set; } = "mf";
    public string ScalingQuality { get; set; } = "fsr";
    public int FsrSharpness { get; set; } = 50;
    public string NativeResScale { get; set; } = "off";
    public int DisplayMode { get; set; }
    public int AdjBrightness { get; set; }
    public int AdjContrast { get; set; } = 100;
    public int AdjSaturation { get; set; } = 100;
    public int AdjGamma { get; set; } = 100;
    public int ShadowBoost { get; set; }
    public int AvOffsetMs { get; set; }
    public bool AvAuto { get; set; }
    public int CropLeft { get; set; }
    public int CropTop { get; set; }
    public int CropRight { get; set; }
    public int CropBottom { get; set; }
    public bool LowLatency { get; set; }
    public bool Interpolation { get; set; }
    public bool SaveDisplaySize { get; set; }
    /// <summary>The input this profile was used with (for the automatic switch). Not one of the values: changing it never marks the profile as modified.</summary>
    public InputSignature? Signature { get; set; }

    public CaptureMode? ToMode() =>
        ModeCompression is { } c && ModeWidth is int w && ModeHeight is int h && ModeFps is int f
            ? new CaptureMode(c, w, h, f) : null;

    public void SetMode(CaptureMode? mode)
    {
        ModeCompression = mode?.Compression;
        ModeWidth = mode?.Width;
        ModeHeight = mode?.Height;
        ModeFps = mode?.Fps;
    }

    /// <summary>Same ranges as the top-level settings (see <see cref="AppSettings.Normalize"/>).</summary>
    public void Normalize()
    {
        string name = (Name ?? string.Empty).Trim();
        Name = name.Length > MaxNameLength ? name[..MaxNameLength].TrimEnd() : name;
        // A half-written mode (hand edit) is treated as auto rather than guessed at.
        if (ToMode() == null) SetMode(null);
        Signature = Signature?.Normalized();

        DisplayMode = Math.Clamp(DisplayMode, 0, 3);
        Renderer = AppSettings.NormalizeRenderer(Renderer);
        ScalingQuality = AppSettings.NormalizeQuality(ScalingQuality);
        FsrSharpness = Math.Clamp(FsrSharpness, 0, 100);
        NativeResScale = AppSettings.NormalizeNativeRes(NativeResScale);
        AdjBrightness = Math.Clamp(AdjBrightness, -100, 100);
        AdjContrast = Math.Clamp(AdjContrast, 0, 200);
        AdjSaturation = Math.Clamp(AdjSaturation, 0, 200);
        AdjGamma = Math.Clamp(AdjGamma, 50, 200);
        AvOffsetMs = AppSettings.SnapAvOffset(AvOffsetMs);
        ShadowBoost = Math.Clamp(ShadowBoost, 0, VideoAdjustments.MaxShadow);
        CropLeft = Math.Clamp(CropLeft, 0, AppSettings.MaxCrop);
        CropTop = Math.Clamp(CropTop, 0, AppSettings.MaxCrop);
        CropRight = Math.Clamp(CropRight, 0, AppSettings.MaxCrop);
        CropBottom = Math.Clamp(CropBottom, 0, AppSettings.MaxCrop);
    }

    /// <summary>True when every value (the name excluded) is the same.</summary>
    public bool SameValues(VideoProfile o) =>
        ToMode() == o.ToMode() && Renderer == o.Renderer && ScalingQuality == o.ScalingQuality
        && FsrSharpness == o.FsrSharpness && NativeResScale == o.NativeResScale && DisplayMode == o.DisplayMode
        && AdjBrightness == o.AdjBrightness && AdjContrast == o.AdjContrast
        && AdjSaturation == o.AdjSaturation && AdjGamma == o.AdjGamma && AvOffsetMs == o.AvOffsetMs
        && ShadowBoost == o.ShadowBoost && AvAuto == o.AvAuto
        && CropLeft == o.CropLeft && CropTop == o.CropTop && CropRight == o.CropRight && CropBottom == o.CropBottom
        && LowLatency == o.LowLatency && Interpolation == o.Interpolation && SaveDisplaySize == o.SaveDisplaySize;

    /// <summary>Copy of the values under a new name.</summary>
    public VideoProfile Clone(string name)
    {
        var c = (VideoProfile)MemberwiseClone();
        c.Name = name;
        return c;
    }
}
