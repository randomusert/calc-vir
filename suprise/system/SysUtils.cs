using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Toolkit.Uwp.Notifications;

namespace suprise.system
{
    public class SysUtils
    {
        public static void SendToastNotifications(String msg)
        {
            new ToastContentBuilder()
                .AddText("calc.service")
                .AddText(msg);
        }
    }
}
