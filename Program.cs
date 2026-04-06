using Microsoft.Extensions.Configuration;

namespace IronManMode;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();
        
        var solutionPath = config["Project:SolutionPath"]!;
        var voiceMessage = config["Voice:Message"]!;
        var clapThreshold = config["ClapDetector:Threshold"]!;
        var clapWindowMs = config["ClapDetector:WindowMs"];

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        if (clapWindowMs != null)
            Application.Run(
                new TrayApp(solutionPath, voiceMessage, float.Parse(clapThreshold), int.Parse(clapWindowMs)));
    }
}