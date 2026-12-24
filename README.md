# PulseBar

A lightweight, hardware-accelerated Windows 10/11 desktop app (C# / WPF / .NET 10) combining two sleek, always-on-top overlays:

1. **Taskbar Music Bar Overlay** — Click-through (`WS_EX_TRANSPARENT | WS_EX_LAYERED`), DPI-aware, multi-monitor audio visualizer anchored along the Windows taskbar with adaptive album art colors, beat-reactive effects, optional lyrics/ticker, and fullscreen auto-hide.
2. **Dynamic Island Floating Top Pill** — Matte-dark floating pill centered at the top of your screen with **spring-physics morphing**, live music controls & scrubber, system HUD alerts (Volume, Mute, Caps Lock, Battery/Charging, Clipboard), and a built-in Pomodoro countdown timer.

## Tech Stack
- **C# / .NET 11 (`net11.0-windows10.0.19041.0`) + WPF** (60fps+ hardware-accelerated rendering via `CompositionTarget.Rendering`, low RAM/CPU footprint)
- **NAudio 3.0.1** (WASAPI Loopback audio capture + volume endpoint monitoring)
- **Windows SMTC (`GlobalSystemMediaTransportControls`)** (built-in WinRT media metadata, album art, and playback controls)
- **Win32 Interop** (click-through layered windows, multi-monitor taskbar positioning, DPI scaling, fullscreen detection, clipboard listener, startup registry key)

## Requirements
- Windows 10 (19041+) or Windows 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or newer)

## Run & Build

From the project folder (`PulseBar`):

```powershell
# Restore & build
dotnet restore
dotnet build

# Run
dotnet run

# Publish a self-contained single-file release executable
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

## Configuration

All settings are persisted automatically to:
```
%AppData%\PulseBar\settings.json
```

Double-click the **PulseBar** system tray icon (or right-click → **PulseBar — Open Settings**) to adjust themes, sensitivity, smoothing, opacity, LED speed, adaptive colors, monitor selection, and Dynamic Island offsets.

## Project Structure

```
PulseBar/
├── Models/          # AppSettings, MediaInfo, AccentPalette, SystemAlert, VisualizerFrame
├── Services/        # AudioCaptureService (WASAPI+FFT), MediaService (SMTC), ColorExtractor,
│                    # TaskbarHelper, FullscreenDetector, SystemMonitorService, StartupService, SettingsService
├── Themes/          # ITaskbarTheme, ThemeRegistry, SpectrumTheme, LedStripTheme, ProgressBarTheme, AuroraOverflowTheme
├── Overlays/        # TaskbarOverlayWindow (click-through), DynamicIslandWindow (spring-physics pill)
└── UI/              # TrayManager, SettingsWindow
```

## Adding a Custom Taskbar Theme

1. Create a new class in `Themes/` implementing `ITaskbarTheme`:
   ```csharp
   using System.Windows.Media;

   namespace PulseBar.Themes;

   public sealed class MyCustomTheme : ITaskbarTheme
   {
       public string Id => "my-custom";
       public string Name => "My Custom Theme";
       public string Description => "Short description shown in Settings and tray.";
       public bool UsesOverflowSpace => false; // set true to draw above the taskbar

       public void Render(in ThemeRenderContext ctx)
       {
           // Use ctx.Dc (DrawingContext), ctx.Audio (FFT bands, peaks, waveform, beatPulse),
           // ctx.Media (metadata & progress), ctx.ActivePalette (adaptive or custom colors),
           // ctx.Width, ctx.Height, ctx.TaskbarHeight, ctx.TimeSeconds, etc.
       }
   }
   ```
2. Register it in `Themes/ThemeRegistry.cs`:
   ```csharp
   new MyCustomTheme()
   ```
3. Rebuild and select it from the system tray menu or Settings window.

## Built-in Themes
- **Spectrum Visualizer** (`spectrum`) — Smooth rounded frequency bars with peak caps and beat glow.
- **LED Strip** (`led`) — Flowing RGB / album-colored neon chase strip along the taskbar edge.
- **Progress Bar** (`progress`) — Sleek song progress line with comet glow and audio waveform pulse.
- **Aurora Overflow** (`aurora`) — Layered glowing aurora ribbons and rising beat particles spilling above the taskbar.

## Supported Music Streaming Platforms
Works automatically via Windows SMTC (`GlobalSystemMediaTransportControls`) multi-session priority scoring with:
- **Desktop Apps:** Spotify, Apple Music, Tidal, Deezer, Amazon Music, Qobuz, Plexamp, VLC, foobar2000, MusicBee, Windows Media Player
- **Browsers & Web Players:** YouTube Music, YouTube, SoundCloud, Pandora, and web players running in Chrome, Edge, Firefox, Brave, Opera, Vivaldi, or Arc

## License
Released under the [MIT License](LICENSE).
