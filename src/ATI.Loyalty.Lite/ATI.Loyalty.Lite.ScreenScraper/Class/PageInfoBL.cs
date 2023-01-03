using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.IO;
using System.Runtime.InteropServices;
using HALo.PersonalCommunications;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using System.Data;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.ScreenScraper
{
    public class ScreenScraperBL
    {
        public Ehllapi EhllapiFunc { get; set; } = new Ehllapi();

        private List<PageInfo> getPageInfo()
        {
            List<PageInfo> Pages = new List<PageInfo>();

            PageInfo Page = new PageInfo();
            Page.ScreenHandle = "CPSMR957";
            Page.ScreenHndRow = 1;
            Page.ScreenHndCol = 2;
            Page.ScreenDescription = "Special Sweepstakes Entries";
            Page.CaptionPositionRow = 2;
            Page.CaptionPositionCol = 27;
            Pages.Add(Page);

            Page = new PageInfo();
            Page.ScreenHandle = "NPNVR500";
            Page.ScreenHndRow = 1;
            Page.ScreenHndCol = 2;
            Page.ScreenDescription = "Patron Management Menu";
            Page.CaptionPositionRow = 2;
            Page.CaptionPositionCol = 30;
            Pages.Add(Page);

            Page = new PageInfo();
            Page.ScreenHandle = "NPNVR031";
            Page.ScreenHndRow = 6;
            Page.ScreenHndCol = 20;
            Page.ScreenDescription = "Enter Patron Information";
            Page.CaptionPositionRow = 6;
            Page.CaptionPositionCol = 33;
            Pages.Add(Page);

            Page = new PageInfo();
            Page.ScreenHandle = "UPUCB505";
            Page.ScreenHndRow = 1;
            Page.ScreenHndCol = 2;
            Page.ScreenDescription = "Patron Rating Summary";
            Page.CaptionPositionRow = 2;
            Page.CaptionPositionCol = 30;
            Pages.Add(Page);

            Page = new PageInfo();
            Page.ScreenHandle = "NPNVR500";
            Page.ScreenHndRow = 1;
            Page.ScreenHndCol = 2;
            Page.ScreenDescription = "House Advantage - Main Menu";
            Page.CaptionPositionRow = 2;
            Page.CaptionPositionCol = 27;
            Pages.Add(Page);

            Page = new PageInfo();
            Page.ScreenHandle = "CPSMR750";
            Page.ScreenHndRow = 1;
            Page.ScreenHndCol = 2;
            Page.ScreenDescription = "Player Card Registration";
            Page.CaptionPositionRow = 2;
            Page.CaptionPositionCol = 28;
            Pages.Add(Page);

            return Pages;
        }

        private string getCurrentPage()
        {
            string CurrentPage = "Error :: Page Not In List";
            uint textLen = 100;
            string ExePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            try
            {
                List<PageInfo> Pages = getPageInfo();
                foreach (PageInfo Page in Pages)
                {
                    string TittleText = EhllapiFunc.ReadText(Page.ScreenHndRow, Page.ScreenHndCol, textLen);
                    if (!string.IsNullOrEmpty(TittleText))
                    {
                        if (TittleText.Contains(Page.ScreenHandle))
                        {
                            string CaptionText = EhllapiFunc.ReadText(Page.CaptionPositionRow, Page.CaptionPositionCol, textLen);
                            if (!string.IsNullOrEmpty(CaptionText))
                            {
                                if (CaptionText.Contains(Page.ScreenDescription))
                                {
                                    CurrentPage = Page.ScreenHandle + " :: " + Page.ScreenDescription;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                CurrentPage = "Error :: No Connection";
            }


            return CurrentPage;
        }

        #region GETPAGEINFO BY SP NAME
        /// <summary>
        /// Retrieve Screen definitions like Screen-Handle-name,Field position etc. using SP Name
        /// </summary>
        public List<PageInfo> GetScreenDef(string storedProcedure)
        {
            List<PageInfo> Pages = new List<PageInfo>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create("WinOasisConnection");
                DbCommand dbCommand = db.GetStoredProcCommand(storedProcedure);


                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    Pages = ListScreenDef(dataReader);

                }
            }
            catch
            {

            }

            return Pages;
        }

        private List<PageInfo> ListScreenDef(IDataReader dataReader)
        {
            List<PageInfo> lstObjInfo = new List<PageInfo>();

            if (dataReader != null)
            {
                while (dataReader.Read())
                {
                    PageInfo objInfo = new PageInfo();

                    objInfo.ScreenDescription = Convert.ToString(dataReader["ScreenDescription"]);
                    objInfo.ScreenHandle = Convert.ToString(dataReader["ScreenHandle"]);
                    objInfo.ScreenHndRow = Convert.ToUInt32(dataReader["ScreenHndRow"]);
                    objInfo.ScreenHndCol = Convert.ToUInt32(dataReader["ScreenHndCol"]);
                    objInfo.ScreenHndlength = Convert.ToUInt32(dataReader["ScreenHndlength"]);
                    objInfo.FieldName = Convert.ToString(dataReader["FieldName"]);
                    objInfo.FieldRowPos = Convert.ToUInt32(dataReader["FieldRowPos"]);
                    objInfo.FieldColPos = Convert.ToUInt32(dataReader["FieldColPos"]);
                    objInfo.FieldLength = Convert.ToUInt32(dataReader["FieldLength"]);
                    objInfo.AutomaticScraping = Convert.ToBoolean(dataReader["Automatic"]);
                    lstObjInfo.Add(objInfo);
                }

            }
            return lstObjInfo;
        }

        #endregion

        /// <summary>
        /// Retrieve Screen data from a list of screens
        /// </summary>
        public string GetScreenData(List<PageInfo> Pages)
        {
            string Fieldvalue = "Error :: Page Not In List";
            string _Titles = string.Empty;
            bool TitleFound = false;
            try
            {
                foreach (PageInfo Page in Pages)
                {
                    string TittleText = EhllapiFunc.ReadText(Page.ScreenHndRow, Page.ScreenHndCol, Page.ScreenHndlength);
                    _Titles += TittleText + " , ";
                    if (!string.IsNullOrEmpty(TittleText))
                    {
                        if (TittleText.Contains(Page.ScreenHandle))
                        {
                            TitleFound = true;
                            Fieldvalue = EhllapiFunc.ReadText(Page.FieldRowPos, Page.FieldColPos, Page.FieldLength);

                        }
                    }
                    if (TitleFound == false)
                    {
                        Fieldvalue = "Error :: ScreenHandle not found. " + _Titles;
                    }
                }
            }
            catch (Exception)
            {
                Fieldvalue = "Error :: No Connection";
            }
            return Fieldvalue;
        }
        public string GetManualScreenData(PageInfo Page)
        {
            string Fieldvalue = "Error :: Page Not In List";
            try
            {

                string TittleText = EhllapiFunc.ReadText(Page.ScreenHndRow, Page.ScreenHndCol, Page.ScreenHndlength);
                if (!string.IsNullOrEmpty(TittleText))
                {
                    if (TittleText.Contains(Page.ScreenHandle))
                    {
                        Fieldvalue = EhllapiFunc.ReadText(Page.FieldRowPos, Page.FieldColPos, Page.FieldLength);

                    }
                }
            }
            catch (Exception)
            {
                Fieldvalue = "Error :: No Connection";
            }
            return Fieldvalue;
        }
        /// <summary>
        /// Retrieve Screen data from a list of screens, using Name of SP used to pull Screen Definitions
        /// </summary>
        public string GetScreenData(string SPName)
        {
            string Fieldvalue = "Error :: Page Not In List";
            List<PageInfo> Pages = GetScreenDef(SPName);
            try
            {
                foreach (PageInfo Page in Pages)
                {
                    string TittleText = EhllapiFunc.ReadText(Page.ScreenHndRow, Page.ScreenHndCol, Page.ScreenHndlength);
                    if (!string.IsNullOrEmpty(TittleText))
                    {
                        if (TittleText.Contains(Page.ScreenHandle))
                        {
                            Fieldvalue = EhllapiFunc.ReadText(Page.FieldRowPos, Page.FieldColPos, Page.FieldLength);

                        }
                    }
                }
            }
            catch (Exception)
            {
                Fieldvalue = "Error :: No Connection";
            }
            return Fieldvalue;
        }

        /// <summary>
        /// Connect to the IBM host
        /// </summary>
        public bool ConnectHost(string SessionId)
        {
            string ExePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            bool ReturnVal = false;
            ExePath = Path.GetDirectoryName(ExePath);
            if (EhllapiFunc.ConnectHost(ExePath, SessionId) == 0)
            {
                ReturnVal = true;
            }

            return ReturnVal;
        }

        /// <summary>
        /// DisConnect the IBM host
        /// </summary>
        public void DisConnectHost()
        {
            EhllapiFunc.DisconnectHost();
        }

        public uint getScreenWidth()
        {
            return EhllapiFunc.getScreenWidth();
        }

        public uint getScreenHeight()
        {
            return EhllapiFunc.getScreenHeight();
        }

        public class ProfileString
        {
            private string iniPath = "";

            [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
            static extern uint GetPrivateProfileString(
               string lpAppName,
               string lpKeyName,
               string lpDefault,
               StringBuilder lpReturnedString,
               uint nSize,
               string lpFileName);

            public ProfileString(string path)
            {
                this.iniPath = path;
            }

            public string IniReadValue(string Section, string Key)
            {
                StringBuilder temp = new StringBuilder(255);
                uint i = GetPrivateProfileString(Section, Key, "", temp,
                                                255, this.iniPath);
                return temp.ToString();

            }
        }
    }
}