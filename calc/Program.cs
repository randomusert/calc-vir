using suprise.system;

namespace calc
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            SysMain.msgSend();
            SysMain.InstallService();
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
            
        }
    }
}