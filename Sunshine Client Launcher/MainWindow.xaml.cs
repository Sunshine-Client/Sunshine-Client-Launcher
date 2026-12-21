using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace Sunshine_Client_Launcher;

public partial class MainWindow : Window
{
    private const ulong DiscordAppId = 1570882126889353287;
    private const string LeviLauncherPath = @"C:\Program Files\LeviLauncher\LeviLauncher.exe";
    private const string VersionName = "Sunshine";
    private const string RealmLink = "minecraft://acceptRealmInvite?inviteID=cjvsgtgPV64";

    private readonly DispatcherTimer _discordTimer;
    private readonly DispatcherTimer _presenceTimer;
    private bool _lastPresenceMinecraftRunning;
    private bool _lastPresenceEmpirecraft;

    public MainWindow()
    {
        InitializeComponent();

        NativeBackend.StartDiscordPresence(DiscordAppId);

        _discordTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(100)
        };
        _discordTimer.Tick += (_, _) => NativeBackend.TickDiscordPresence();
        _discordTimer.Start();

        _presenceTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(3)
        };
        _presenceTimer.Tick += (_, _) => UpdateGamePresence();
        _presenceTimer.Start();

        Closed += (_, _) =>
        {
            _discordTimer.Stop();
            _presenceTimer.Stop();
            NativeBackend.StopDiscordPresence();
        };
    }

    private static bool IsGameRunning()
    {
        var processes = Process.GetProcessesByName("Minecraft.Windows");
        foreach (var process in processes)
        {
            process.Dispose();
        }

        return processes.Length > 0;
    }

    private static DateTime? GetGameStartedAtUtc()
    {
        var processes = Process.GetProcessesByName("Minecraft.Windows");
        try
        {
            foreach (var process in processes)
            {
                try
                {
                    return process.StartTime.ToUniversalTime();
                }
                catch (InvalidOperationException)
                {
                    Trace.WriteLine("Minecraft exited before its start time could be read.");
                }
                catch (Win32Exception ex)
                {
                    Trace.WriteLine($"Could not read Minecraft process start time: {ex.Message}");
                }
            }
        }
        finally
        {
            foreach (var process in processes)
            {
                process.Dispose();
            }
        }

        return null;
    }

    private void UpdateGamePresence()
    {
        var isMinecraftRunning = IsGameRunning();
        var gameStartedAtUtc = isMinecraftRunning ? GetGameStartedAtUtc() : null;
        var isEmpirecraft = gameStartedAtUtc.HasValue
            && MinecraftRealmDetector.IsEmpirecraftActive(gameStartedAtUtc.Value);

        if (isMinecraftRunning == _lastPresenceMinecraftRunning
            && isEmpirecraft == _lastPresenceEmpirecraft)
        {
            return;
        }

        _lastPresenceMinecraftRunning = isMinecraftRunning;
        _lastPresenceEmpirecraft = isEmpirecraft;
        NativeBackend.UpdateDiscordPresence(isMinecraftRunning, isEmpirecraft);
    }

    private async Task<bool> EnsureGameWithModsAsync()
    {
        if (IsGameRunning())
        {
            return true;
        }

        if (!File.Exists(LeviLauncherPath))
        {
            MessageBox.Show($"LeviLauncher was not found at:\n{LeviLauncherPath}",
                            "Launch Failed",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
            return false;
        }

        Process.Start(new ProcessStartInfo
        {
            FileName = LeviLauncherPath,
            Arguments = $"--launch={VersionName}",
            UseShellExecute = true
        });

        for (int i = 0; i < 60 && !IsGameRunning(); i++)
        {
            await Task.Delay(1000);
        }

        if (!IsGameRunning())
        {
            MessageBox.Show("Minecraft did not start in time.",
                            "Launch Failed",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
            return false;
        }

        await Task.Delay(15000);
        return true;
    }

    private async void launch_button_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await EnsureGameWithModsAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not launch Minecraft Bedrock. Make sure it is installed.\n\nError: {ex.Message}",
                            "Launch Failed",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
        }
    }

    private async void empirecraft_button_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!await EnsureGameWithModsAsync())
            {
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = RealmLink,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not launch Minecraft Bedrock. Make sure it is installed.\n\nError: {ex.Message}",
                            "Launch Failed",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
        }
    }
}