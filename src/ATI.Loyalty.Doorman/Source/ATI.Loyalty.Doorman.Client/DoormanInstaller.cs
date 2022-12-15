using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.Linq;
using System.Configuration;
using System.Diagnostics;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.Doorman.Client
{
    [RunInstaller(true)]
    public partial class DoormanInstaller : System.Configuration.Install.Installer
    {
        private const string serviceURL_Key = "SERVICEURL";
        private const string TargetDir_Dep_Key = "targetDir";
        private const string trackNumber_Key = "TRACKNUMBER";
        private const string swipeMode_key = "SWIPEMODE";
        private const string comPort_Key = "COMPORT";
        private const string useLegacyCard_Key = "USELEGACYCARD";
        private const string legacyLookupDB_Key = "OasisLoyaltyDB";
        private const string ColorTheme_Key = "ColorTheme";

        public DoormanInstaller()
        {
            InitializeComponent();
        }
        public override void Install(System.Collections.IDictionary stateSaver)
        {
            base.Install(stateSaver);

            string targetdir = this.Context.Parameters[TargetDir_Dep_Key];
            string serviceURL = this.Context.Parameters[serviceURL_Key];
            string trackNumber = this.Context.Parameters[trackNumber_Key];
            string swipeMode = this.Context.Parameters[swipeMode_key];
            string comPort = this.Context.Parameters[comPort_Key];
            string useLegacyCard = this.Context.Parameters[useLegacyCard_Key];
            string legacyLookup = this.Context.Parameters[legacyLookupDB_Key];
            string ColorTheme = this.Context.Parameters[ColorTheme_Key];

            if (string.IsNullOrEmpty(serviceURL))
            {
                throw new Exception("Cannot Proceed with Installation. Service URL should be defined.");
            }

            if(string.IsNullOrEmpty(trackNumber))
            {
                throw new Exception("Cannon Proceed with Installation. Track Number should be defined.");
            }

            if(string.IsNullOrEmpty(swipeMode))
            {
                throw new Exception("Cannon Proceed with Installation. Swipe Mode should be defined.");
            }

            if (string.IsNullOrEmpty(comPort))
            {
                throw new Exception("Cannon Proceed with Installation. Com Port should be defined.");
            }

            if (string.IsNullOrEmpty(useLegacyCard))
            {
                throw new Exception("Cannon Proceed with Installation. Use Legacy Card should be defined.");
            }

            if (string.IsNullOrEmpty(ColorTheme))
            {
                throw new Exception("Cannon Proceed with Installation. Color Theme should be defined.");
            }

            try
            {
                string path = targetdir + "ATI.Loyalty.Doorman.Client.exe";
                Configuration config = ConfigurationManager.OpenExeConfiguration(path);

                string rawXML = config.SectionGroups["system.serviceModel"].Sections["client"].SectionInformation.GetRawXml();

                rawXML = rawXML.Replace("http://localhost:8080/DoormanService", serviceURL);

                config.SectionGroups["system.serviceModel"].Sections["client"].SectionInformation.SetRawXml(rawXML);

                config.ConnectionStrings.ConnectionStrings[GlobalConstants.OasisLoyaltyDB].ConnectionString = legacyLookup;

                //config.SectionGroups["applicationSettings"].SectionGroups["ATI.Loyalty.Doorman.Client.Properties.Settings"].Sections["Setting"].

                System.Text.StringBuilder updatedXml = new System.Text.StringBuilder();
                updatedXml.Append("<ATI.Loyalty.Doorman.Client.Properties.Settings>");
                updatedXml.Append("<setting name=\"TrackNumber\" serializeAs=\"String\">");
                updatedXml.Append(" <value>" + trackNumber + "</value> ");
                updatedXml.Append("</setting>");
                updatedXml.Append("<setting name=\"SwipeMode\" serializeAs=\"String\">");
                updatedXml.Append(" <value>" + swipeMode + "</value> ");
                updatedXml.Append("</setting>");
                updatedXml.Append("<setting name=\"ComPort\" serializeAs=\"String\">");
                updatedXml.Append(" <value>" + comPort + "</value> ");
                updatedXml.Append("</setting>");
                updatedXml.Append("<setting name=\"UseLegacyCard\" serializeAs=\"String\">");
                updatedXml.Append(" <value>" + useLegacyCard + "</value> ");
                updatedXml.Append("</setting>");
                updatedXml.Append("<setting name=\"ColorTheme\" serializeAs=\"String\">");
                updatedXml.Append(" <value>" + ColorTheme + "</value> ");
                updatedXml.Append("</setting>");
                updatedXml.Append("</ATI.Loyalty.Doorman.Client.Properties.Settings>");

                config.SectionGroups["applicationSettings"].Sections["ATI.Loyalty.Doorman.Client.Properties.Settings"].SectionInformation.SetRawXml(updatedXml.ToString());

                config.Save();
            }
            catch (Exception ex)
            {
                throw new Exception("Unable to set configuration settings.", ex);
            }
        }
    }
}
