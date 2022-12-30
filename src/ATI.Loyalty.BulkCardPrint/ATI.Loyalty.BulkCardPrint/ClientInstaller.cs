using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Configuration.Install;
using System.Linq;

namespace BulkCardPrintCardPrint
{
    [RunInstaller(true)]
    public partial class ClientInstaller : Installer
    {
        private const string DbConnString_Key = "CONNSTRING";
        private const string TargetDir_Dep_Key = "targetDir";

        public ClientInstaller()
        {
            InitializeComponent();
        }

        public override void Install(System.Collections.IDictionary stateSaver)
        {
            base.Install(stateSaver);

            string targetdir = this.Context.Parameters[TargetDir_Dep_Key];
            string connString = this.Context.Parameters[DbConnString_Key];

            try
            {
                string path = targetdir + "ATI.Loyalty.BulkCardPrint.exe";
                Configuration config = ConfigurationManager.OpenExeConfiguration(path);

                //Replace Connection String
                var conn = config.ConnectionStrings.ConnectionStrings["LoyaltyDB"];
                conn.ConnectionString = connString;

                var connPennDB = config.ConnectionStrings.ConnectionStrings["PennDB"];
                connPennDB.ConnectionString = connString;

                config.ConnectionStrings.ConnectionStrings.Clear();
                config.ConnectionStrings.ConnectionStrings.Add(conn);
                config.ConnectionStrings.ConnectionStrings.Add(connPennDB);

                config.Save();
            }
            catch (Exception ex)
            {
                throw new Exception("Unable to set configuration settings.", ex);
            }
        }
    }
}
