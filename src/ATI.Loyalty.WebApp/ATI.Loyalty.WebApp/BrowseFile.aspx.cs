using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Infragistics.WebUI.Shared;
using System.IO;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Business.System.Configuration;
using BUSINESS.DAL;
using System.Data;
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.WebApp
{
    public partial class BrowseFile : System.Web.UI.Page
    {
        #region Variables
        GroupPermissionInfo _groupPermission;
        long _propertyId = 0;
        #endregion
        #region Private Constants
        private const string USER_SESSION_DATA = "UserSessionData";
        private const string CORPORATE_REWARD_ID = "CorporateRewardID";
        private const string CONTENT_NOT_VALID = "The file content is not valid.";
        private const string DV_BROWSEPROGRESS_HIDE = "dvBrowseProgressHide";
        private const string DV_BROWSEPROGRESS_HIDE_FUNCTION = "dvBrowseProgressHide();";
        private const string DEFAULT_PROPERTY = "DefaultProp";
        private const string GROUP_PERMISSION = "GROUPPERMISSIONS";
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;

        }


        private bool ValidateFileExtension(string strFileType)
        {
            string[] validFileTypes = { "csv" };
            bool isValidFile = false;
            for (int i = 0; i < validFileTypes.Length; i++)
            {
                if (strFileType == "." + validFileTypes[i].ToLower())
                {
                    isValidFile = true;
                    break;
                }
            }
            return isValidFile;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["Parent"] != null)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('CORPORATEREWARD');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('TOUR');", true);
            }
        }

        private int GetColumnIndex(string firstLine, string columnName)
        {
            int index = -1;
            try
            {
                if (string.IsNullOrEmpty(firstLine) == false)
                {
                    string[] columnHeaders = firstLine.Split(',');
                    int columnPosition = -1;
                    foreach (string header in columnHeaders)
                    {
                        columnPosition = columnPosition + 1;
                        if (string.Compare(header.Trim().ToLower(), columnName.ToLower()) == 0)
                        {
                            index = columnPosition;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetColumnIndex", "BrowseFile", ex.Message);
            }
            return index;
        }

        List<PlayerInfo> FailedToUploadIDs = new List<PlayerInfo>();


        private List<string> ProcessCSVFile(List<string> fileData)
        {
            List<string> stArray = null;
            try
            {
                stArray = new List<string>();
                stArray.Add(CONTENT_NOT_VALID);
                if ((fileData != null) && (fileData.Count > 1))
                {
                    int universalPlayerIdColumnIndex = GetColumnIndex(fileData[0], "Patron Universal ID");
                    if (universalPlayerIdColumnIndex >= 0)
                    {
                        stArray.Clear();
                        for (int columnPosition = 1; columnPosition < fileData.Count; columnPosition++)
                        {
                            string[] line = fileData[columnPosition].Split(',');
                            stArray.Add(line[universalPlayerIdColumnIndex].Trim());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (stArray != null)
                {
                    stArray.Clear();
                    stArray.Add(CONTENT_NOT_VALID);
                }
                ErrorLoggerDAL.ErrorLog("ProcessCSVFile", "BrowseFile", ex.Message);
            }
            return stArray;
        }

        private List<string> ReadFileData(string filePath)
        {
            List<string> fileData = null;
            try
            {
                if (File.Exists(filePath) && new FileInfo(filePath).Length > 0)
                {
                    fileData = File.ReadAllLines(filePath).ToList();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadFileData", "BrowseFile" + System.IO.Path.GetFileName(filePath) + "", ex.Message);
            }
            return fileData;
        }

        /// <summary>
        /// Handles the Click1 event of the btnOK control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnOK_Click1(object sender, EventArgs e)
        {
            try
            {
                if (Session[GROUP_PERMISSION] != null)
                {
                    _groupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSION];
                }
                if (Session[DEFAULT_PROPERTY] != null)
                {
                    _propertyId = Convert.ToInt64(Session[DEFAULT_PROPERTY]);
                }

                string strFileType = Path.GetExtension(FileuploadPlayer.FileName).ToLower();
                if (!ValidateFileExtension(strFileType))
                {
                    lblError.Text = "Choose valid csv file.";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), DV_BROWSEPROGRESS_HIDE, DV_BROWSEPROGRESS_HIDE_FUNCTION, true);
                    return;
                }
                else
                {
                    lblError.Text = string.Empty;
                }
                string path = Server.MapPath(".") + "\\" + Convert.ToString(System.Guid.NewGuid());
                FileuploadPlayer.SaveAs(path);
                List<string> fileData = ReadFileData(path);
                
                if (Request.QueryString["Parent"] != null)
                {
                    PlayerManager playerManager = new PlayerManager();
                    CorporateRewardInfo _corporateRewardInfo = playerManager.GetPlayerCorporateRewardInfo(fileData, FailedToUploadIDs, _propertyId, _groupPermission.DAPOVERRIDE);

                    if (_corporateRewardInfo != null)
                    {
                        if (Session[CORPORATE_REWARD_ID] != null && !_corporateRewardInfo.AssociatedPlayers.IsNullOrEmpty<PlayerInfo>())
                        {                            
                            var RewardID = Convert.ToInt64(Session[CORPORATE_REWARD_ID].ToString());
                            _corporateRewardInfo.CorporateRewardID = RewardID;
                            

                            if (Session[USER_SESSION_DATA] != null)
                            {
                                SessionInfo sessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                                _corporateRewardInfo.UserName = sessionInfo.LoginName;
                            }

                            CorporateRewardManager _corporateRewardManager = new CorporateRewardManager();
                            _corporateRewardManager.PlayerBulkInsert(_corporateRewardInfo);
                        }

                        if (!FailedToUploadIDs.IsNullOrEmpty<PlayerInfo>())
                        {
                            List<string> tempFailed = FailedToUploadIDs.Select(x => x.UniversalPlayerId).ToList<string>();
                            Session["Failed_Player_IDs"] = string.Join(",", tempFailed);
                        }

                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('CORPORATEREWARD');", true);
                    }
                    else
                    {
                        lblError.Text = CONTENT_NOT_VALID;// Will be shown when file formatting error occurred while parsing file.
                    }
                }
                else
                {
                    List<string> universalIDList = ProcessCSVFile(fileData);
                    var duplicateKeys = universalIDList.GroupBy(x => x)
                              .Where(group => group.Count() > 1)
                              .Select(group => group.Key).ToList();
                    foreach (string duplicate in duplicateKeys)
                    {
                        universalIDList.Remove(duplicate);
                    }
                    if (universalIDList[0] == CONTENT_NOT_VALID)
                    {
                        lblError.Text = universalIDList[0];
                    }
                    else
                    {
                        Session["Selected_Tour_Player"] = universalIDList;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('TOUR');", true);
                    }
                }

                File.Delete(path);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), DV_BROWSEPROGRESS_HIDE, DV_BROWSEPROGRESS_HIDE_FUNCTION, true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnOK_Click1", "BrowseFile", ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), DV_BROWSEPROGRESS_HIDE, DV_BROWSEPROGRESS_HIDE_FUNCTION, true);
            }
        }
    }
}