using WixToolset.BootstrapperApplicationApi;

namespace DS4Windows.Bootstrapper
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            if (System.Array.IndexOf(args, "--preview") >= 0)
            {
                // Layout preview only: no Burn engine, nothing is installed.
                var ui = new System.Threading.Thread(() =>
                {
                    var app = new System.Windows.Application();
                    app.Run(InstallerWindow.CreatePreview());
                });
                ui.SetApartmentState(System.Threading.ApartmentState.STA);
                ui.Start();
                ui.Join();
                return 0;
            }

            try
            {
                ManagedBootstrapperApplication.Run(new InstallerApplication());
                return 0;
            }
            catch (System.Exception ex)
            {
                try
                {
                    var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "DS4Windows.Bootstrapper.failure.log");
                    System.IO.File.WriteAllText(path, ex.ToString());
                }
                catch { }
                return ex.HResult;
            }
        }
    }
}
