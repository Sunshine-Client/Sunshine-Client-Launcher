using System;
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

        Closed += (_, _) =>
        {
            _discordTimer.Stop();
            NativeBackend.StopDiscordPresence();
        };
    }

    private static bool IsGameRunning()
    {
        return Process.GetProcessesByName("Minecraft.Windows").Length > 0;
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