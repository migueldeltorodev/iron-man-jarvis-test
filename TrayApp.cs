namespace IronManMode;

public class TrayApp : ApplicationContext
{
    private readonly NotifyIcon _tray;
    private readonly ClapDetector _detector;
    private readonly string _solutionPath;
    private readonly string _voiceMessage;
    private bool _active = true;
    private ToolStripMenuItem _toggleItem = null!;

    public TrayApp(string solutionPath, string voiceMessage, float clapThreshold, int clapWindowMs)
    {
        _solutionPath = solutionPath;
        _voiceMessage = voiceMessage;

        _detector = new ClapDetector(clapThreshold, clapWindowMs);
        _detector.OnDoubleClap += OnDoubleClap;
        _detector.Start();

        _toggleItem = new ToolStripMenuItem("✅ Activo — pausar", null, ToggleActive);

        var menu = new ContextMenuStrip();
        menu.Items.Add(_toggleItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Salir", null, (_, _) =>
        {
            _detector.Stop();
            _tray.Visible = false;
            Application.Exit();
        });

        _tray = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "Iron Man Mode — Activo",
            ContextMenuStrip = menu,
            Visible = true
        };
    }

    private void ToggleActive(object? sender, EventArgs e)
    {
        _active = !_active;

        if (_active)
        {
            _detector.Start();
            _toggleItem.Text = "✅ Activo — pausar";
            _tray.Text = "Iron Man Mode — Activo";
        }
        else
        {
            _detector.Stop();
            _toggleItem.Text = "⏸ Pausado — activar";
            _tray.Text = "Iron Man Mode — Pausado";
        }
    }

    private void OnDoubleClap()
    {
        _tray.ShowBalloonTip(2000, "Iron Man Mode", "¡Iniciando secuencia, señor David!", ToolTipIcon.Info);

        Parallel.Invoke(
            () => VoiceGreeter.SayWelcome(_voiceMessage),
            () => SystemLauncher.OpenRiderWithProject(_solutionPath),
            () => SystemLauncher.OpenClaude()
        );
    }
}