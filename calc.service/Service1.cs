using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using calc.service;

namespace calc.service
{
    public partial class Service1 : ServiceBase
    {
        public Service1()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            if (!EventLog.SourceExists("calc.service"))
            {
                EventLog.CreateEventSource("calc.service", "Application");
            }

            EventLog.Source = "calc.service";
            EventLog.WriteEntry("Service started");

            Directory.CreateDirectory(@"C:\calc");

            File.WriteAllText(@"C:\calc\calcservice.txt", "started");
        }

        protected override void OnStop()
        {
            EventLog.Source = "calc.service";
            EventLog.WriteEntry("Service stopped");

            File.WriteAllText(@"C:\calc\calcservice.txt", "ended");
        }

    }


}
