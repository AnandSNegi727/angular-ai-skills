using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
//using System.Configuration.Install;
using System.Linq;
using System.Configuration;
using System.ServiceProcess;
using ATI.Loyalty.Doorman.Common.Constants;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.Doorman.Service
{
    //[RunInstaller(true)]
    //public partial class ProjectInstaller : System.Configuration.Install.Installer
    //{
    //    private const string server_Key = "DBSERVER";
    //    private const string database_Key = "DBNAME";
    //    private const string username_Key = "DBUSERNAME";
    //    private const string password_Key = "DBPASSWORD";
    //    private const string TargetDir_Dep_Key = "targetDir";
    //    private const string corpProp_Key = "CORPPROP";

    //    public ProjectInstaller()
    //    {
    //        InitializeComponent();
    //    }

    //    public override void Install(System.Collections.IDictionary stateSaver)
    //    {
    //        base.Install(stateSaver);
    //        string server = this.Context.Parameters[server_Key];
    //        string database = this.Context.Parameters[database_Key];
    //        string userName = this.Context.Parameters[username_Key];
    //        string password = this.Context.Parameters[password_Key];
    //        string targetdir = this.Context.Parameters[TargetDir_Dep_Key];
    //        string corpProp = this.Context.Parameters[corpProp_Key];

    //        if (string.IsNullOrEmpty(server))
    //        {
    //            throw new Exception("Cannot Proceed with Installation. Server should be defined.");
    //        }

    //        if (string.IsNullOrEmpty(database))
    //        {
    //            throw new Exception("Cannot Proceed with Installation. Database should be defined.");
    //        }

    //        if (string.IsNullOrEmpty(userName))
    //        {
    //            throw new Exception("Cannot Proceed with Installation. User name should be defined.");
    //        }

    //        if (string.IsNullOrEmpty(password))
    //        {
    //            throw new Exception("Cannot Proceed with Installation. Password should be defined.");
    //        }

    //        if (string.IsNullOrEmpty(corpProp))
    //        {
    //            throw new Exception("Cannot Proceed with Installation. Corp Prop should be defined.");
    //        }

    //        try
    //        {
    //            string path = targetdir + "ATI.Loyalty.Doorman.Service.exe";
    //            Configuration config = ConfigurationManager.OpenExeConfiguration(path);

    //            string connectionString = "data source=" + server + ";initial catalog=" + database + ";user id=" + userName + ";password=" + password + ";";

    //            string connectionsection = config.ConnectionStrings.ConnectionStrings[GlobalConstants.OasisLoyaltyDB].ConnectionString;
    //            //Removing Existing Connection string if available Adding new one
    //            ConnectionStringSettings connectionSetting = null;
    //            if (connectionsection != null)
    //            {
    //                config.ConnectionStrings.ConnectionStrings.Remove(GlobalConstants.OasisLoyaltyDB);
    //            }
    //            connectionSetting = new ConnectionStringSettings(GlobalConstants.OasisLoyaltyDB, connectionString, "System.Data.SqlClient");
    //            config.ConnectionStrings.ConnectionStrings.Add(connectionSetting);

    //            //Updating CorpProp
    //            config.AppSettings.Settings["CorpProp"].Value = corpProp;


    //            config.Save(ConfigurationSaveMode.Modified, true);
    //            ConfigurationManager.RefreshSection("connectionStrings");
    //        }
    //        catch (Exception ex)
    //        {
    //            throw new Exception("Unable to set configuration settings.", ex);
    //        }
    //    }

    //    private void DoormanServiceInstaller_Committed(object sender, InstallEventArgs e)
    //    {
    //        ServiceController sc = new ServiceController(DoormanServiceInstaller.ServiceName);
    //        if (sc.Status == ServiceControllerStatus.Stopped)
    //        {
    //            sc.Start();
    //        }
    //    }

    //    public override void Uninstall(System.Collections.IDictionary savedState)
    //    {
    //        try
    //        {
    //            ServiceController cs = new ServiceController(DoormanServiceInstaller.ServiceName);

    //            if (cs.Status == ServiceControllerStatus.Running | cs.Status == ServiceControllerStatus.Paused)
    //            {
    //                cs.Stop();
    //                cs.WaitForStatus(ServiceControllerStatus.Stopped, new TimeSpan(0, 0, 0, 30));
    //                cs.Close();
    //            }
    //        }
    //        catch { }
    //        finally
    //        {
    //            base.Uninstall(savedState);
    //        }
    //    }
       
    //}
}
