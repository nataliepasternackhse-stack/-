namespace ᗜˬᗜ;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        var processPath = Environment.ProcessPath ?? string.Empty;
        if (processPath.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
        {
            var dir = Path.GetDirectoryName(processPath) ?? string.Empty;
            foreach (var exeName in new[] { "ZashitaLaunch.exe", "Zashita.exe", "ᗜˬᗜ.exe" })
            {
                var exe = Path.Combine(dir, exeName);
                if (!File.Exists(exe))
                {
                    continue;
                }

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(exe)
                {
                    UseShellExecute = true,
                    WorkingDirectory = dir
                });
                return;
            }
        }

        ApplicationHost.Run(args);
    }
}
