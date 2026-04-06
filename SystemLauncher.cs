using System.Diagnostics;

namespace IronManMode;

public class SystemLauncher
{
    public static void OpenRiderWithProject(string solutionPath)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "rider64",
            Arguments = $"\"{solutionPath}\"",
            UseShellExecute = true
        });
    }

    public static void OpenClaude()
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://claude.ai",
            UseShellExecute = true
        });
    }
}