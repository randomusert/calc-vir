using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Diagnostics;

namespace suprise.system
{
    public partial class SysMain
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);


        public static void msgSend()
        {
            MessageBox(IntPtr.Zero, "Suprise MotherF***", "suprise", 0x00000040);
        }

        public static void InstallService()
        {
            string servicePath = Path.GetFullPath("calc.service.exe");

            Run("sc", $"create calcservice binPath= \"{servicePath}\"");
            Run("sc", "failure calcservice reset= 0 actions= restart/2000/restart/2000/restart/2000");
            Run("net", "start calcservice");
            MessageBox(IntPtr.Zero, "Service Setup Complete", "calc.service setup completed", 0x00000040);
        }

        private static void Run(string file, string args)
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = file,
                Arguments = args,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using (Process p = Process.Start(psi))
            {
                string output = p.StandardOutput.ReadToEnd();
                string error = p.StandardError.ReadToEnd();
                p.WaitForExit();

                Console.WriteLine(output);
                if (!string.IsNullOrWhiteSpace(error))
                    Console.WriteLine("ERROR: " + error);
            }
        }
    }
}
