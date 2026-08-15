namespace SnapShelf;

static class Program
{
    [STAThread]
    static void Main()
    {
        // Single instance: a second launch just exits quietly.
        using var mutex = new Mutex(true, "SnapShelfWindowsSingleInstance", out bool createdNew);
        if (!createdNew) return;

        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new TrayApp());
    }
}
