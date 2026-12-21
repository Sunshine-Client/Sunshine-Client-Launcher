using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace Sunshine_Client_Launcher;

internal static class MinecraftRealmDetector
{
    private const int MaxLogBytesToRead = 128 * 1024;
    private static readonly string[] EmpirecraftMarkers = ["Empirecraft", "cjvsgtgPV64"];

    internal static bool IsEmpirecraftActive(DateTime gameStartedAtUtc)
    {
        var packagesPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Packages");
        if (!Directory.Exists(packagesPath))
        {
            return false;
        }

        try
        {
            foreach (var packagePath in Directory.EnumerateDirectories(packagesPath, "Microsoft.Minecraft*"))
            {
                var logsPath = Path.Combine(packagePath, "LocalState", "logs");
                if (!Directory.Exists(logsPath))
                {
                    continue;
                }

                foreach (var pattern in new[] { "*.log", "*.txt" })
                {
                    foreach (var logPath in Directory.EnumerateFiles(logsPath, pattern))
                    {
                        if (LogContainsEmpirecraftMarker(logPath, gameStartedAtUtc))
                        {
                            return true;
                        }
                    }
                }
            }
        }
        catch (IOException ex)
        {
            Trace.WriteLine($"Could not enumerate Minecraft logs: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Trace.WriteLine($"Could not access Minecraft logs: {ex.Message}");
        }

        return false;
    }

    private static bool LogContainsEmpirecraftMarker(string logPath, DateTime gameStartedAtUtc)
    {
        try
        {
            if (File.GetLastWriteTimeUtc(logPath) < gameStartedAtUtc)
            {
                return false;
            }

            using var stream = new FileStream(
                logPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete);
            var byteCount = (int)Math.Min(stream.Length, MaxLogBytesToRead);
            stream.Seek(-byteCount, SeekOrigin.End);

            var buffer = new byte[byteCount];
            stream.ReadExactly(buffer);
            var contents = Encoding.UTF8.GetString(buffer);

            foreach (var marker in EmpirecraftMarkers)
            {
                if (contents.Contains(marker, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }
        catch (IOException ex)
        {
            Trace.WriteLine($"Could not read Minecraft log '{logPath}': {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Trace.WriteLine($"Could not access Minecraft log '{logPath}': {ex.Message}");
        }

        return false;
    }
}
