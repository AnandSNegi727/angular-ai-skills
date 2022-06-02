using System;
using System.Data;
using System.Web.UI;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Business.Manager.Class;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System.Web;

namespace ATI.Loyalty.WebApp
{
    public partial class CustomContent : System.Web.UI.Page
    {
        #region Variables, Properties & Objects
        public static string CustomURL { get; set; } = null;
        public static bool IsOpenInChrome { get; set; } = false;

        public Boolean isMenuOption = false;

        ICustomContentExclusionManager _exclusionManager;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            Uri myUri = new Uri(Request.Url.ToString());

            string menuOption = HttpUtility.ParseQueryString(myUri.Query).Get("IsMenuOption");
            string contentID = HttpUtility.ParseQueryString(myUri.Query).Get("ContentID");
            if (!string.IsNullOrEmpty(menuOption))
            {
                isMenuOption = Convert.ToBoolean(menuOption);
            }
            PreviewURL(Convert.ToInt64(contentID));
        }

        public void PreviewURL(long ContentID)
        {
            var _customButtonConfigEntity = new CustomButtonConfigurationEntity();
            try
            {
                var _CustomButtonConfigManager = new CustomButtonConfigurationManager();
                _customButtonConfigEntity.ID = ContentID;
                _customButtonConfigEntity = _CustomButtonConfigManager.GetCustomButtonDetail(_customButtonConfigEntity)[0];


                string Url = string.Empty;
                string propertyIds = string.Empty;
                string SelectedcorpProp = string.Empty;
                string groupName = string.Empty;

                if (!string.IsNullOrEmpty(_customButtonConfigEntity.URL))
                    Url = _customButtonConfigEntity.URL;

                if (Session["ADGroupList"] != null)
                {
                    groupName = Convert.ToString(Session["ADGroupList"]);
                }

                if (_customButtonConfigEntity.UniversalPlayerID == true)
                {
                    bool universalDap = false;
                    if (Session["str_UniversalPlayerID"] != null)
                    {
                        _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
                        universalDap = _exclusionManager.IsPlayerDap(Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]), Session["str_UniversalPlayerID"].ToString());

                        Url = Url + "?UID=" + Session["str_UniversalPlayerID"].ToString() + "&dap=" + universalDap;
                    }
                    else
                    {
                        Url = Url + "?UID=" + "&dap=false";
                    }

                }

                if (_customButtonConfigEntity.UserDefaultProperty == true)
                {
                    if (Session["DefaultProp"] != null)
                    {
                        string defaultProp = Session["DefaultProp"].ToString();
                        SelectedcorpProp = _CustomButtonConfigManager.GetCorpProp(defaultProp);
                        SelectedcorpProp = SelectedcorpProp.Replace(" ", "");
                        if (Url.IndexOf('?') > 0)
                        {
                            Url = Url + "&PProp=" + SelectedcorpProp.Trim();
                        }
                        else
                        {
                            Url = Url + "?PProp=" + SelectedcorpProp.Trim();
                        }
                    }

                }

                if (!string.IsNullOrEmpty(_customButtonConfigEntity.SelectedProperties))
                {
                    SelectedcorpProp = "";
                    if (!string.IsNullOrEmpty(Convert.ToString(_customButtonConfigEntity.SelectedProperties)))
                    {
                        SelectedcorpProp = _CustomButtonConfigManager.GetCorpProp(_customButtonConfigEntity.SelectedProperties);
                        SelectedcorpProp = SelectedcorpProp.Replace(" ", "");
                        if (Url.IndexOf('?') > 0)
                        {
                            Url = Url + "&DProp=" + SelectedcorpProp.Trim();
                        }
                        else
                        {
                            Url = Url + "?DProp=" + SelectedcorpProp.Trim();
                        }
                    }

                }

                if (_customButtonConfigEntity.UserProperties == true)
                {
                    if (Session["ADGroupList"] != null)
                    {
                        AccessControlManager objAccessControlManager = new AccessControlManager();
                        SelectedcorpProp = "";
                        string userGroup = Convert.ToString(Session["ADGroupList"]);
                        userGroup = userGroup.Replace(",", "");
                        if (userGroup.EndsWith(","))
                            userGroup = userGroup.Remove(userGroup.Length - 1);
                        SelectedcorpProp = _CustomButtonConfigManager.GetADGroupCorpProp(userGroup);
                        SelectedcorpProp = SelectedcorpProp.Replace(" ", "");
                        if (Url.IndexOf('?') > 0)
                        {
                            Url = Url + "&OProp=" + SelectedcorpProp;
                        }
                        else
                        {
                            Url = Url + "?OProp=" + SelectedcorpProp;
                        }
                    }

                }

                if (_customButtonConfigEntity.UserID == true)
                {
                    if (Session["username"] != null)
                    {
                        string ActivedirUsers = Session["username"].ToString();
                        var _objSessionInfo = new SessionInfo();
                        if (Session["UserSessionData"] != null)
                            _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                        string Domain = _objSessionInfo.ADGroupName; //Naming conversation is quite confusing but in the login page, we are setting domain name in this key only.
                        if (Url.IndexOf('?') > 0)
                        {
                            Url = Url + "&Domain=" + Domain + "&UserID=" + ActivedirUsers;
                        }
                        else
                        {
                            Url = Url + "?Domain=" + Domain + "&UserID=" + ActivedirUsers;
                        }
                    }

                }

                if (_customButtonConfigEntity.UserSecurityGroups == true)
                {
                    if (groupName.EndsWith(","))
                        groupName = groupName.Remove(groupName.Length - 1);
                    if (Url.IndexOf('?') > 0)
                    {
                        Url = Url + "&userSecurityGroups=" + groupName;
                    }
                    else
                    {
                        Url = Url + "?userSecurityGroups=" + groupName;
                    }
                }

                ConfigInfo ConfigValue = ConfigDetailsDAL.Get("CUSTOM_CONTENT_SECURITY");
                if (ConfigValue.CustomContentSecurity)
                {
                    _customButtonConfigEntity.URL = "https://" + Url;
                }
                else
                {
                    _customButtonConfigEntity.URL = "http://" + Url;
                }
                CustomURL = _customButtonConfigEntity.URL;
                IsOpenInChrome = _customButtonConfigEntity.IsChrome ?? false;

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "OpenWindow", "OpenCustomContent('" + isMenuOption + "');", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PreviewURL", "CustomContent", ex.Message);
            }
        }

    }
}