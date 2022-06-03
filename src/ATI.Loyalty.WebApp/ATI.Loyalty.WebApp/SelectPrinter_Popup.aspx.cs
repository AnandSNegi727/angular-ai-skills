using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Drawing.Printing;
using System.Management;

namespace ATI.Loyalty.WebApp
{
    public partial class SelectPrinter_Popup : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPrinters();
            }

        }
        private void LoadPrinters()
        {
           ManagementObjectSearcher searcher = new  ManagementObjectSearcher("SELECT * FROM Win32_Printer");

            string printerName = "";
            foreach (ManagementObject printer in searcher.Get())
            {
            printerName = printer["Name"].ToString().ToLower();
                  
            ddlPrinterName.Items.Add(printer["Name"].ToString ());

                      //Console.WriteLine("Printer =  " + printer["Name"]);
                      //if (printer["WorkOffline"].ToString().ToLower().Equals
                      //  ("true"))
                      //  {
                      //// printer is offline by user
                      //Console.WriteLine("Printer is Off");
                      //  }
                      //else
                      //  {
                      //// printer is online
                      //Console.WriteLine("Printer is On");
                      //  }
                   
             }
        }
    }
}
