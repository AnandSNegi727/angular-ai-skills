using System;
using System.Windows.Forms;

namespace ATI.Loyalty.OfferImport.ApplicationMode
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmApplicationMode());
        }
    }
}
