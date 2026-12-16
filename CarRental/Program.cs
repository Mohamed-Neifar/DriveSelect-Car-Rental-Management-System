namespace CarRental;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        if (Environment.OSVersion.Version.Major >= 6)
            SetProcessDPIAware();

        frmLogin login = new frmLogin();

        if (login.ShowDialog() == DialogResult.OK)
        {
            Application.Run(new frmMain());
        }
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool SetProcessDPIAware();
    
}