using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using System.Data;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.BUSINESS;

namespace ATI.Loyalty.WebApp
{
    public partial class BrowseFile : System.Web.UI.Page
    {
        #region Variables
        GroupPermissionInfo _groupPermission;
        ConfigADGroupManager adGroupManager;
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


        private bool ValidateFileExtension(string strFileType, string[] validFileTypes)
        {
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
            else if (Request.QueryString["adgroupid"] != null)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "HidePopUp", "HidePopUp();", true);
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
                SessionInfo sessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                string UserName = sessionInfo.LoginName;
                adGroupManager = new ConfigADGroupManager();

                string[] validFileTypes = { "xlsx" };

                if (Request.QueryString["adgroupid"] != null)
                {
                    HandlePermissionsBulkInsert(sessionInfo, UserName, validFileTypes);
                }
                else
                {
                    string strFileType = Path.GetExtension(FileuploadPlayer.FileName).ToLower();
                    validFileTypes = new string[] { "csv" };
                    if (!ValidateFileExtension(strFileType, validFileTypes))
                    {
                        lblError.Text = (string)GetLocalResourceObject("InvalidcsvError");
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
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnOK_Click1", "BrowseFile", ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), DV_BROWSEPROGRESS_HIDE, DV_BROWSEPROGRESS_HIDE_FUNCTION, true);
            }
        }

        private void HandlePermissionsBulkInsert(SessionInfo sessionInfo, string UserName, string[] validFileTypes)
        {
            string strExtension = Path.GetExtension(FileuploadPlayer.FileName).ToLower();

            string permissionFilePath = Server.MapPath(".") + "\\" + Convert.ToString(System.Guid.NewGuid());
            if (!ValidateFileExtension(strExtension, validFileTypes))
            {
                lblError.Text = (string)GetLocalResourceObject("InvalidxlsxError");
            }
            else
            {
                //validate and process 
                FileuploadPlayer.SaveAs(permissionFilePath);
                DataSet result = null;
                FileStream stream = File.Open(permissionFilePath, FileMode.Open, FileAccess.Read);
                Excel.IExcelDataReader excelReader = Excel.ExcelReaderFactory.CreateOpenXmlReader(stream);
                AccessControlManager objAccessControlManager = new AccessControlManager();

                if (excelReader != null)
                {
                    excelReader.IsFirstRowAsColumnNames = true;
                    result = excelReader.AsDataSet();

                    if (result != null && result.Tables.Count > 0 && result.Tables.Count < 3)
                    {
                        IEnumerable<DataRow> _ADGroups = null;
                        IEnumerable<DataRow> _GroupPemissions = null;

                        //if only one table that means one of the sheet only contains headers or no data
                        if (result.Tables.Count == 1)
                        {
                            if (result.Tables[0].TableName == "GroupPermissions")
                            {
                                //fill the permission dataset
                                _GroupPemissions = result.Tables[0].Rows.OfType<DataRow>();
                            }
                            else
                            {
                                //fill ADgroups
                                _ADGroups = result.Tables[0].Rows.OfType<DataRow>();
                            }
                        }
                        else
                        {
                            //fill both
                            _GroupPemissions = result.Tables[1].Rows.OfType<DataRow>();
                            _ADGroups = result.Tables[0].Rows.OfType<DataRow>();

                        }

                        if (!_ADGroups.IsNullOrEmpty())
                        {
                            _ADGroups = BulkInsertADGroups(UserName, _ADGroups, adGroupManager);

                        }
                        if (!_GroupPemissions.IsNullOrEmpty())
                        {
                            BulkUpdateGroupPermissions(sessionInfo, adGroupManager, objAccessControlManager, _GroupPemissions);
                        }
                    }
                    if (result != null && (result.Tables.Count == 0 || result.Tables.Count > 2))
                    {
                        lblError.Text = (string)GetLocalResourceObject("InvalidxlsxError");

                    }
                }

                //delete the file once data is processed
                File.Delete(permissionFilePath);
                ScriptManager.RegisterStartupScript(this, GetType(), "HidePopUp", "HidePopUp();", true);
            }
        }

        private void BulkUpdateGroupPermissions(SessionInfo sessionInfo, ConfigADGroupManager adGroupManager, AccessControlManager objAccessControlManager, IEnumerable<DataRow> _GroupPemissions)
        {
            DataTable dtPermissions = new DataTable();
            dtPermissions.Columns.Add("ADGroupId", typeof(long));
            dtPermissions.Columns.Add("FunctionId", typeof(long));
            dtPermissions.Columns.Add("GlobalFlag", typeof(bool));

            List<ADGroup> adGroupList = adGroupManager.GetADGroupList(null, null);
            DataSet ds = objAccessControlManager.getFunctionsForUSerGroupAll(Convert.ToInt64(Request.QueryString["adgroupid"]), sessionInfo.GlobalPrivilege, null, false);
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                Dictionary<string, long> dicPermissionFunction = new Dictionary<string, long>(StringComparer.InvariantCultureIgnoreCase);
                string functionCode = string.Empty;
                foreach (DataRow row in dt.Rows)
                {
                    functionCode = row["FunctionCode"].ToString();
                    if (!dicPermissionFunction.ContainsKey(functionCode))
                    {
                        dicPermissionFunction.Add(functionCode, SafeDataUtil.SafeLong(row["FunctionId"]));
                    }
                }
                string ADGroupName = string.Empty;
                ADGroup ADGroupRecord = null;
                string enable = string.Empty;
                foreach (DataRow dr in _GroupPemissions)
                {
                    ADGroupName = dr["User Group"].ToString();
                    functionCode = dr["Permission Name"].ToString();
                    enable = dr["Enable(Y/N)"].ToString();
                    ADGroupRecord = adGroupList.FirstOrDefault(a => a.Name.Equals(ADGroupName));
                    if (dicPermissionFunction.ContainsKey(functionCode) && ADGroupRecord != null)
                    {
                        dtPermissions.Rows.Add(ADGroupRecord.ID, dicPermissionFunction[functionCode], SafeDataUtil.SafeBool(enable));


                    }
                }
                if (dtPermissions != null && dtPermissions.Rows.Count > 0)
                {
                    objAccessControlManager.createFunctionGroup(dtPermissions, sessionInfo.LoginName);
                }
            }
        }

        private static IEnumerable<DataRow> BulkInsertADGroups(string UserName, IEnumerable<DataRow> _ADGroups, ConfigADGroupManager adGroupManager)
        {
            DataSet properties = adGroupManager.GetAllActiveProperties();
            DataTable dtADGroups = new DataTable();
            dtADGroups.Columns.Add("PropertyID", typeof(long));
            dtADGroups.Columns.Add("ADGroupName", typeof(string));
            dtADGroups.Columns.Add("GlobalFlag", typeof(bool));
            dtADGroups.Columns.Add("ADGroupId", typeof(long));
            dtADGroups.Columns.Add("IsDefaultProperty", typeof(bool));

            Dictionary<string, long> dicProperty = new Dictionary<string, long>(StringComparer.InvariantCultureIgnoreCase);
            foreach (DataRow row in properties.Tables[0].Rows)
            {
                if (!dicProperty.ContainsKey((string)row["PropertyName"]))
                    dicProperty.Add((string)row["PropertyName"], (long)row["PropertyID"]);

            }
            _ADGroups = _ADGroups.DistinctBy(x => x.Field<string>("User Group"));
            string propertyName = string.Empty;
            foreach (var row in _ADGroups)
            {
                propertyName = (string)row["property"];
                if (dicProperty.ContainsKey(propertyName))
                {
                    dtADGroups.Rows.Add(dicProperty[propertyName], row["User Group"], SafeDataUtil.SafeBool((string)row["Global(Y/N)"]), null);
                }

                if (dtADGroups != null && dtADGroups.Rows.Count > 0)
                {
                    adGroupManager.SaveADGroupPropertyList(dtADGroups, true, UserName, false, false);
                }
            }

            return _ADGroups;
        }
    }
}