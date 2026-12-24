using System.IO;
using System.Windows;
using System.Windows.Threading;
using PulseBar.Overlays;
using PulseBar.Services;
using PulseBar.UI;

namespace PulseBar;

public partial class App : Application
{
    private SettingsService? _settings;
    private AudioCaptureService? _audio;
    private MediaService? _media;
    private SystemMonitorService? _systemMonitor;
    private TaskbarOverlayWindow? _taskbarOverlay;
    private DynamicIslandWindow? _dynamicIsland;
    private TrayManager? _tray;
    private SettingsWindow? _settingsWindow;

    private static readonly string LogPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "PulseBar",
        "pulsebar.log");

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;

        try
        {
            Log("PulseBar starting...");
            _settings = new SettingsService();
            _audio = new AudioCaptureService();
            _media = new MediaService();
            _systemMonitor = new SystemMonitorService();

            // Start real-time audio loopback capture
            _audio.Start();
            if (!string.IsNullOrEmpty(_audio.LastError))
                Log($"Audio warning: {_audio.LastError}");

            // Create overlays
            _taskbarOverlay = new TaskbarOverlayWindow(_settings, _audio, _media);
            _dynamicIsland = new DynamicIslandWindow(_settings, _audio, _media, _systemMonitor);

            if (_settings.Current.TaskbarBarEnabled)
            {
                _taskbarOverlay.Show();
                Log("TaskbarOverlayWindow shown.");
            }

            if (_settings.Current.DynamicIslandEnabled)
            {
                _dynamicIsland.Show();
                Log("DynamicIslandWindow shown.");
            }

            // System tray icon & quick toggles
            _tray = new TrayManager(_settings, OpenSettings, ExitApplication);

            // Show Control Center on launch unless started hidden via --background flag
            bool startHidden = e.Args.Any(a => string.Equals(a, "--background", StringComparison.OrdinalIgnoreCase));
            if (!startHidden && _settings.Current.ShowControlCenterOnStartup)
            {
                OpenSettings();
            }

            // Initialize Windows SMTC media listener asynchronously
            await _media.InitializeAsync();
            Log("PulseBar initialized successfully.");
        }
        catch (Exception ex)
        {
            Log($"Startup exception: {ex}");
            MessageBox.Show(
                $"PulseBar encountered an error during startup:\n\n{ex.Message}\n\nLog: {LogPath}",
                "PulseBar",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Log($"UI exception: {e.Exception}");
        e.Handled = true;
    }

    private void OnDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        Log($"Fatal exception: {e.ExceptionObject}");
    }

    private static void Log(string message)
    {
        try
        {
            var dir = Path.GetDirectoryName(LogPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.AppendAllText(LogPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
        }
        catch { }
    }

    private void OpenSettings()
    {
        if (_settings is null) return;

        if (_settingsWindow is not null && _settingsWindow.IsLoaded)
        {
            if (_settingsWindow.WindowState == WindowState.Minimized)
                _settingsWindow.WindowState = WindowState.Normal;
            _settingsWindow.Activate();
            return;
        }

        _settingsWindow = new SettingsWindow(_settings);
        _settingsWindow.Closed += (_, _) => _settingsWindow = null;
        _settingsWindow.Show();
        _settingsWindow.Activate();
    }

    private void ExitApplication()
    {
        Log("PulseBar exiting.");
        _tray?.Dispose();
        _systemMonitor?.Dispose();
        _media?.Dispose();
        _audio?.Dispose();

        _taskbarOverlay?.Close();
        _dynamicIsland?.Close();
        _settingsWindow?.Close();

        Shutdown(0);
    }
}
