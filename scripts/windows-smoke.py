"""Launch the internal Windows player and save an image of its game window."""

import base64
from pathlib import Path
import subprocess
import sys

from unity import PROJECT_ROOT, windows_path


POWERSHELL_CAPTURE = r'''
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @"
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

public static class StatueWindowCapture
{
    [StructLayout(LayoutKind.Sequential)]
    private struct Rect
    {
        public int Left, Top, Right, Bottom;
    }

    [DllImport("user32.dll")]
    private static extern bool GetClientRect(IntPtr window, out Rect bounds);

    [DllImport("user32.dll")]
    private static extern bool PrintWindow(IntPtr window, IntPtr target, uint flags);

    public static string SaveClientFrame(IntPtr window, string destination)
    {
        var capture = Task.Run(() => Capture(window, destination));
        if (!capture.Wait(TimeSpan.FromSeconds(5)))
            throw new TimeoutException("The game window did not return a frame.");

        return capture.Result;
    }

    private static string Capture(IntPtr window, string destination)
    {
        Rect bounds;
        if (!GetClientRect(window, out bounds) || bounds.Right <= 0 || bounds.Bottom <= 0)
            throw new InvalidOperationException("The game window has no client area.");

        using (var frame = new Bitmap(bounds.Right, bounds.Bottom, PixelFormat.Format24bppRgb))
        {
            using (var graphics = Graphics.FromImage(frame))
            {
                var target = graphics.GetHdc();
                try
                {
                    const uint ClientOnly = 1;
                    const uint RenderFullContent = 2;
                    if (!PrintWindow(window, target, ClientOnly | RenderFullContent))
                        throw new InvalidOperationException("Windows could not capture the game client area.");
                }
                finally { graphics.ReleaseHdc(target); }
            }

            var colors = new HashSet<int>();
            for (int y = 0; y < frame.Height; y += Math.Max(1, frame.Height / 24))
            for (int x = 0; x < frame.Width; x += Math.Max(1, frame.Width / 24))
                colors.Add(frame.GetPixel(x, y).ToArgb());

            if (colors.Count < 2)
                throw new InvalidOperationException("Windows captured a blank game frame.");

            frame.Save(destination, ImageFormat.Png);
            return frame.Width + "x" + frame.Height;
        }
    }
}
"@

$runLabel = (Get-Date -Format yyyyMMdd-HHmmss) + '-' + $PID
$playerPath = Join-Path $smokeDirectory 'ProjectStatue.exe'
$logPath = Join-Path $smokeDirectory "smoke-$runLabel.log"
$imagePath = Join-Path $smokeDirectory "smoke-$runLabel.png"
$quotedLogPath = '"' + $logPath + '"'
$timer = [System.Diagnostics.Stopwatch]::StartNew()
$player = Start-Process -FilePath $playerPath -WorkingDirectory $smokeDirectory -PassThru -ArgumentList @('-logFile', $quotedLogPath)
Write-Output "Windows player PID $($player.Id). Log: $logPath"

try {
    $deadline = [DateTime]::UtcNow.AddSeconds(20)
    do {
        if ($player.HasExited) { throw "Windows player exited before showing a window ($($player.ExitCode))." }
        $player.Refresh()
        $gameWindow = $player.MainWindowHandle
        if ($gameWindow -ne [IntPtr]::Zero) { break }
        Start-Sleep -Milliseconds 200
    } while ([DateTime]::UtcNow -lt $deadline)

    if ($gameWindow -eq [IntPtr]::Zero) { throw 'Windows player did not show a window within twenty seconds.' }
    Write-Output "Game window available after $($timer.ElapsedMilliseconds) ms."
    Start-Sleep -Seconds 5
    $player.Refresh()
    if ($player.HasExited) { throw "Windows player exited before capture ($($player.ExitCode))." }
    $dimensions = [StatueWindowCapture]::SaveClientFrame($player.MainWindowHandle, $imagePath)
    $player.Refresh()
    Write-Output "Saved $dimensions game client frame to $imagePath"
    Write-Output "Player working set $($player.WorkingSet64) bytes and private memory $($player.PrivateMemorySize64) bytes at capture."
}
finally {
    if (-not $player.HasExited) {
        if (-not $player.CloseMainWindow() -or -not $player.WaitForExit(5000)) {
            $player.Kill()
            throw 'The smoke player had to be terminated after the close request.'
        }
    }
}
if ($player.ExitCode -ne 0) { throw "Windows player exited with code $($player.ExitCode)." }
'''


def main():
    smoke = PROJECT_ROOT / "Builds" / "WindowsSmoke"
    if not (smoke / "ProjectStatue.exe").is_file():
        raise SystemExit("Build the local Windows smoke player with scripts/unity.py windows first.")

    if sys.platform == "win32":
        powershell = "powershell.exe"
        windows_directory = str(smoke)
    elif sys.platform == "linux":
        powershell = "/mnt/c/Windows/System32/WindowsPowerShell/v1.0/powershell.exe"
        if not Path(powershell).is_file():
            raise SystemExit("Run this smoke check on Windows or from its WSL shell.")
        windows_directory = windows_path(smoke)
    else:
        raise SystemExit("Run this smoke check on Windows or from its WSL shell.")

    quoted_directory = "'" + windows_directory.replace("'", "''") + "'"
    command = f"$smokeDirectory = {quoted_directory}\n{POWERSHELL_CAPTURE}"
    encoded = base64.b64encode(command.encode("utf-16-le")).decode("ascii")
    process = subprocess.run([powershell, "-NoLogo", "-NoProfile", "-NonInteractive", "-EncodedCommand", encoded])
    return process.returncode


if __name__ == "__main__":
    sys.exit(main())
