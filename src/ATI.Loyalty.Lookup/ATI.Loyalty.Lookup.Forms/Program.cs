using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Threading;

namespace BalanceLookupWidgetForms
{
    static class Program
    {
        private static Mutex _mutex = null;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool created = false;
            _mutex = new Mutex(true, "BalanceLookupWidget-HA", out created);
            if (!created)
                MessageBox.Show("Another instance is already running.");
            else
                Application.Run(new BalanceLookupWidget());
        }
    }
}
