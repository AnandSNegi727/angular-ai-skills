using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Data;
using System.Data.Common;

namespace ATI.Loyalty.WebApp.BUSINESS
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IGroupPermissionDAL" />
    public class GroupPermissionDAL : IGroupPermissionDAL
    {
        #region Private constants
        /// <summary>
        /// The report PBT trans audit log
        /// </summary>
        private const string REPORT_PBT_TRANS_AUDIT_LOG = "REPORTPBTTRANSAUDITLOG";
        /// <summary>
        /// The view PBT balances
        /// </summary>
        private const string VIEW_PBT_BALANCES = "VIEWPROMOBALANCES";
        /// <summary>
        /// The view PBT balances tab
        /// </summary>
        private const string VIEW_PBT_TRANSACTIONS_TAB = "VIEWPROMOTRANSACTIONSTAB";
        /// <summary>
        /// The sc view PBT balances
        /// </summary>
        private const string SC_VIEW_PBT_BALANCES = "SC_VIEWPROMOBALANCES";
        /// <summary>
        /// Unfreeze account
        /// </summary>
        private const string UNFREEZEACCOUNT = "UNFREEZEACCOUNT";
        /// <summary>
        /// The sc unfreeze account
        /// </summary>
        private const string SC_UNFREEZEACCOUNT = "SC_UNFREEZEACCOUNT";

        /// <summary>
        /// The configure promo expiration
        /// </summary>
        private const string CONFIGURE_PROMO_EXPIRATION = "CONFIGUREPROMOEXPIRATION";

        /// <summary>
        /// The function name
        /// </summary>
        private const string FUNCTION_NAME = "FunctionName";
        /// <summary>
        /// The edit adj expiration
        /// </summary>
        private const string EDIT_ADJ_EXPIRATION = "EDITADJEXPIRATION";

        /// <summary>
        /// The promo adj local
        /// </summary>
        private const string PROMO_ADJ_LOCAL = "PROMOADJLOCAL";
        /// <summary>
        /// The view report configuration
        /// </summary>
        private const string VIEW_REPORT_CONFIGURATION = "VIEWREPORTCONFIGURATION";
        /// <summary>
        /// The edit report configuration
        /// </summary>
        private const string EDIT_REPORT_CONFIGURATION = "EDITREPORTCONFIGURATION";

        /// <summary>
        /// The adjust reward matrix
        /// </summary>
        private const string ADJUST_REWARD_MATRIX = "ADJUSTREWARDMATRIX";

        /// <summary>
        /// The view contact information
        /// </summary>
        private const string VIEW_CONTACT_INFORMATION = "VIEWCONTACTINFORMATION";
        /// <summary>
        /// The inactive account authentication
        /// </summary>
        private const string INACTIVE_ACCOUNT_AUTH = "INACTIVEACCOUNTAUTH";

        /// <summary>
        /// The display eleven digit
        /// </summary>
        private const string DISPLAY_ELEVEN_DIGIT = "DISPLAYELEVENDIGIT";

        /// <summary>
        /// The view subbucket dropdown
        /// </summary>
        private const string ADJUST_SUBBUCKET_BALANCES = "ADJUSTSUBBUCKETBALANCES";
        #endregion

        #region GetGroupPermission
        /// <summary>
        /// Gets the group permission.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        public GroupPermissionInfo GetGroupPermission(string groupList)
        {
            GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
            setPermissionsDefault(objGroupPermissionInfo);
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_FunctionGroups_lst");
            db.AddInParameter(dbCommand, "UserGroupList", DbType.String, groupList);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    objGroupPermissionInfo = ReaderToList(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetGroupPermission", "GroupPermissionDAL", ex.Message);
            }
            return objGroupPermissionInfo;

        }

        public GroupPermissionInfo GetGroupPermissionRestricted(string groupList)
        {
            GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
            setPermissionsDefault(objGroupPermissionInfo);
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_FunctionGroups_Restrcitedlst");
            db.AddInParameter(dbCommand, "UserGroupList", DbType.String, groupList);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    objGroupPermissionInfo = ReaderToList(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetGroupPermissionRestricted", "GroupPermissionDAL", ex.Message);
            }
            return objGroupPermissionInfo;

        }
        #endregion

        #region READER TO GROUP PERMISSION OBJECT
        /// <summary>
        /// Readers to list.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        private GroupPermissionInfo ReaderToList(IDataReader dataReader)
        {
            GroupPermissionInfo ObjGroupPermissionInfo = null;

            try
            {
                if (dataReader != null)
                {
                    bool IsValidDataReader = true;

                    while (dataReader.Read())
                    {
                        if (IsValidDataReader)
                        {
                            ObjGroupPermissionInfo = new GroupPermissionInfo();
                            IsValidDataReader = false;
                        }
                        if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWTIERCONFIG")
                        {
                            ObjGroupPermissionInfo.VIEWTIERCONFIG = true;
                        }
                        if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDTIERCONFIG")
                        {
                            ObjGroupPermissionInfo.ADDTIERCONFIG = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITTIERCONFIG")
                        {
                            ObjGroupPermissionInfo.EDITTIERCONFIG = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETETIERCONFIG")
                        {
                            ObjGroupPermissionInfo.DELETETIERCONFIG = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDMENU")
                        {
                            ObjGroupPermissionInfo.ADDMENU = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETEMENU")
                        {
                            ObjGroupPermissionInfo.DELETEMENU = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITUNIVERSAL")
                        {
                            ObjGroupPermissionInfo.EDITUNIVERSAL = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDUNIVERSAL")
                        {
                            ObjGroupPermissionInfo.ADDUNIVERSAL = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETEUNIVERSAL")
                        {
                            ObjGroupPermissionInfo.DELETEUNIVERSAL = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDPROPCONFIG")
                        {
                            ObjGroupPermissionInfo.ADDPROPCONFIG = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITPROPCONFIG")
                        {
                            ObjGroupPermissionInfo.EDITPROPCONFIG = true;
                        }
                        else if (dataReader["FunctionName"].ToString().ToUpper() == "MODIFYPERMISSIONS")
                        {
                            ObjGroupPermissionInfo.MODIFYPERMISSIONS = true;
                        }
                        else if (dataReader["FunctionName"].ToString().ToUpper() == "ADDEXPIRATIONRULES")
                        {
                            ObjGroupPermissionInfo.ADDEXPIRATIONRULES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITEXPIRATIONRULES")
                        {
                            ObjGroupPermissionInfo.EDITEXPIRATIONRULES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDEARNINGRULES")
                        {
                            ObjGroupPermissionInfo.ADDEARNINGRULES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITEARNINGRULES")
                        {
                            ObjGroupPermissionInfo.EDITEARNINGRULES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "GIFTTIER")
                        {
                            ObjGroupPermissionInfo.GIFTTIER = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWTIEREXPIRATIONRULES")
                        {
                            ObjGroupPermissionInfo.VIEWTIEREXPIRATIONRULES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDTIEREXPIRATIONRULES")
                        {
                            ObjGroupPermissionInfo.ADDTIEREXPIRATIONRULES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITTIEREXPIRATIONRULES")
                        {
                            ObjGroupPermissionInfo.EDITTIEREXPIRATIONRULES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETETIEREXPIRATIONRULES")
                        {
                            ObjGroupPermissionInfo.DELETETIEREXPIRATIONRULES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWSOFTMESSAGES")
                        {
                            ObjGroupPermissionInfo.VIEWSOFTMESSAGES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDSOFTMESSAGES")
                        {
                            ObjGroupPermissionInfo.ADDSOFTMESSAGES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITSOFTMESSAGES")
                        {
                            ObjGroupPermissionInfo.EDITSOFTMESSAGES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MERGEINQUIRY")
                        {
                            ObjGroupPermissionInfo.MERGEINQUIRY = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MERGEACTION")
                        {
                            ObjGroupPermissionInfo.MERGEACTION = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWCASHBACKDETAIL")
                        {
                            ObjGroupPermissionInfo.CASHBACKEARNING = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETEDAPACCOUNT")
                        {
                            ObjGroupPermissionInfo.DELETEDAPACCOUNT = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PRINTCARD")
                        {
                            ObjGroupPermissionInfo.PRINTCARD = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "FNCAPTUREPLRIMAGE")
                        {
                            ObjGroupPermissionInfo.FNCAPTUREPLRIMAGE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "FNCAPTUREIDIMAGE")
                        {
                            ObjGroupPermissionInfo.FNCAPTUREIDIMAGE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ISSUECOMP")
                        {
                            ObjGroupPermissionInfo.ISSUECOMP = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "FNISSUEDISCRETIONARYCOMP")
                        {
                            ObjGroupPermissionInfo.FNISSUEDISCRETIONARYCOMP = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "FNISSUEEARNEDCOMPNEG")
                        {
                            ObjGroupPermissionInfo.FNISSUEEARNEDCOMPNEG = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "FNISSUEDISCOMPNEG")
                        {
                            ObjGroupPermissionInfo.FNISSUEDISCOMPNEG = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITDOORMANOVERRIDE")
                        {
                            ObjGroupPermissionInfo.EDITLOUNGEOVERRIDE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITDOORMANSCHEDULE")
                        {
                            ObjGroupPermissionInfo.EDITLOUNGESCHEDULE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITDOORMAN")
                        {
                            ObjGroupPermissionInfo.EDITLOUNGES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITDOORMANTIER")
                        {
                            ObjGroupPermissionInfo.EDITLOUNGETIER = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITDOORMANLIST")
                        {
                            ObjGroupPermissionInfo.EDITLOUNGELIST = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADJCHOICECREDIT")
                        {
                            ObjGroupPermissionInfo.ADJCHOICECREDIT = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REDEEMCHOICECREDIT")
                        {
                            ObjGroupPermissionInfo.REDEEMCHOICECREDIT = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UNLINKPLAYER")
                        {
                            ObjGroupPermissionInfo.UNLINKPLAYER = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "LINKPLAYER")
                        {
                            ObjGroupPermissionInfo.LINKPLAYER = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "BUILDRULES")
                        {
                            ObjGroupPermissionInfo.BUILDRULES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "APPROVERULE")
                        {
                            ObjGroupPermissionInfo.APPROVERULE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEACHIEVER")
                        {
                            ObjGroupPermissionInfo.MANAGEACHIEVER = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPATRONACHIEVER")
                        {
                            ObjGroupPermissionInfo.VIEWPATRONACHIEVER = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWCONTACTINFO")
                        {
                            ObjGroupPermissionInfo.VIEWCONTACTINFO = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "SHOWCHOICECREDITS")
                        {
                            ObjGroupPermissionInfo.SHOWCHOICECREDITS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "SHOWDISCRETIONARY")
                        {
                            ObjGroupPermissionInfo.SHOWDISCRETIONARY = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DISPLAYMEMBERSINCEDATE")
                        {
                            ObjGroupPermissionInfo.DISPLAYMEMBERSINCEDATE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWDISCREET")
                        {
                            ObjGroupPermissionInfo.VIEWDISCREET = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VOIDACHIEVER")
                        {
                            ObjGroupPermissionInfo.VOIDACHIEVER = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWACHIEVER")
                        {
                            ObjGroupPermissionInfo.VIEWACHIEVER = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PLAYERSEARCH")
                        {
                            ObjGroupPermissionInfo.PLAYERSEARCH = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PINRESET")
                        {
                            ObjGroupPermissionInfo.PINRESET = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PINADD")
                        {
                            ObjGroupPermissionInfo.PINADD = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEPLAYERINTEREST")
                        {
                            ObjGroupPermissionInfo.MANAGEPLAYERINTEREST = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "AWA_PRIZEDETIALDEFINITION")
                        {
                            ObjGroupPermissionInfo.PRIZEDETAILDEFINITION = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "AWA_MANAGEPRIZES")
                        {
                            ObjGroupPermissionInfo.AWA_MANAGEPRIZES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "AWA_PRIZEDETAILIMPORT")
                        {
                            ObjGroupPermissionInfo.AWA_PRIZEDETAILIMPORT = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "AWA_EVENTDEFINITION")
                        {
                            ObjGroupPermissionInfo.AWA_EVENTDEFINITION = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "AWA_EVENTSCHEDULE")
                        {
                            ObjGroupPermissionInfo.AWA_EVENTSCHEDULE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "AWA_EVENTPRIZEANDCRITERIA")
                        {
                            ObjGroupPermissionInfo.AWA_EVENTPRIZEANDCRITERIA = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "AWA_EVENTLISTUPLOAD")
                        {
                            ObjGroupPermissionInfo.AWA_EVENTLISTUPLOAD = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "AWA_UPDATESHIPPINGADDRESS")
                        {
                            ObjGroupPermissionInfo.AWA_UPDATESHIPPINGADDRESS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "AWA_ADDSHIPPINGADDRESS")
                        {
                            ObjGroupPermissionInfo.AWA_ADDSHIPPINGADDRESS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "AWA_SPLITAWARD")
                        {
                            ObjGroupPermissionInfo.AWA_SPLITAWARD = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "AWA_REDEEMNOCHARGE")
                        {
                            ObjGroupPermissionInfo.AWA_REDEEMNOCHARGE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "AWA_REDEEMPRIZES")
                        {
                            ObjGroupPermissionInfo.AWA_REDEEMPRIZES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "AWA_CONFIGUREEVENT")
                        {
                            ObjGroupPermissionInfo.AWA_CONFIGUREEVENT = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "AWA_RETURNPRIZE")
                        {
                            ObjGroupPermissionInfo.AWA_RETURNPRIZE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "AWA_ADJUSTINVENTORY")
                        {
                            ObjGroupPermissionInfo.AWA_ADJUSTINVENTORY = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "AWA_REPORT_EVENTREDEMPTIONHIST")
                        {
                            ObjGroupPermissionInfo.AWA_REPORT_EVENTREDEMPTIONHIST = true;
                        }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDCOMMENT")
                        {
                            ObjGroupPermissionInfo.ADDCOMMENT = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDDEPARTMENTCOMMENT")
                        {
                            ObjGroupPermissionInfo.ADDDEPARTMENTCOMMENT = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDPROPERTYCOMMENT")
                        {
                            ObjGroupPermissionInfo.ADDPROPERTYCOMMENT = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REPLYTOCOMMENT")
                        {
                            ObjGroupPermissionInfo.REPLYTOCOMMENT = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWCOMMENTS")
                        {
                            ObjGroupPermissionInfo.VIEWCOMMENTS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEINTERESTCATEGORY")
                        {
                            ObjGroupPermissionInfo.MANAGEINTERESTCATEGORY = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEINTERESTS")
                        {
                            ObjGroupPermissionInfo.MANAGEINTERESTS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEDEPARTMENTS")
                        {
                            ObjGroupPermissionInfo.MANAGEDEPARTMENTS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITCOMMENTFLAGS")
                        {
                            ObjGroupPermissionInfo.EDITCOMMENTFLAGS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITCOMMENTTEXT")
                        {
                            ObjGroupPermissionInfo.EDITCOMMENTTEXT = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETECOMMENT")
                        {
                            ObjGroupPermissionInfo.DELETECOMMENT = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETECOMMENTENTRY")
                        {
                            ObjGroupPermissionInfo.DELETECOMMENTENTRY = true;
                        }

                        //Host Module
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEHOSTPROGRAM")
                        {
                            ObjGroupPermissionInfo.MANAGEHOSTPROGRAM = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPLAYERHOST")
                        {
                            ObjGroupPermissionInfo.VIEWPLAYERHOST = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDPLAYERHOST")
                        {
                            ObjGroupPermissionInfo.ADDPLAYERHOST = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDPLAYERHOSTDETAIL")
                        {
                            ObjGroupPermissionInfo.ADDPLAYERHOSTDETAIL = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETEPLAYERHOSTDETAIL")
                        {
                            ObjGroupPermissionInfo.DELETEPLAYERHOSTDETAIL = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPLAYERHOSTDETAILHISTORY")
                        {
                            ObjGroupPermissionInfo.VIEWPLAYERHOSTDETAILHISTORY = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWHOSTTYPE")
                        {
                            ObjGroupPermissionInfo.VIEWHOSTTYPE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDHOSTTYPE")
                        {
                            ObjGroupPermissionInfo.ADDHOSTTYPE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETEHOSTTYPE")
                        {
                            ObjGroupPermissionInfo.DELETEHOSTTYPE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEHOSTTYPE")
                        {
                            ObjGroupPermissionInfo.UPDATEHOSTTYPE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPLAYERTYPE")
                        {
                            ObjGroupPermissionInfo.VIEWPLAYERTYPE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDPLAYERTYPE")
                        {
                            ObjGroupPermissionInfo.ADDPLAYERTYPE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETEPLAYERTYPE")
                        {
                            ObjGroupPermissionInfo.DELETEPLAYERTYPE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEPLAYERTYPE")
                        {
                            ObjGroupPermissionInfo.UPDATEPLAYERTYPE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWHOSTFLAG")
                        {
                            ObjGroupPermissionInfo.VIEWHOSTFLAG = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDHOSTFLAG")
                        {
                            ObjGroupPermissionInfo.ADDHOSTFLAG = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETEHOSTFLAG")
                        {
                            ObjGroupPermissionInfo.DELETEHOSTFLAG = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEHOSTFLAG")
                        {
                            ObjGroupPermissionInfo.UPDATEHOSTFLAG = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWHOSTPLAYERDETAIL")
                        {
                            ObjGroupPermissionInfo.VIEWHOSTPLAYERDETAIL = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EXPORTHOSTPLAYERDETAIL")
                        {
                            ObjGroupPermissionInfo.EXPORTHOSTPLAYERDETAIL = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPLOADASSIGNMENTLIST")
                        {
                            ObjGroupPermissionInfo.UPLOADASSIGNMENTLIST = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REPROCESSASSIGNMENTLIST")
                        {
                            ObjGroupPermissionInfo.REPROCESSASSIGNMENTLIST = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWHOSTS")
                        {
                            ObjGroupPermissionInfo.VIEWHOSTS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDHOST")
                        {
                            ObjGroupPermissionInfo.ADDHOST = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETEHOST")
                        {
                            ObjGroupPermissionInfo.DELETEHOST = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEHOST")
                        {
                            ObjGroupPermissionInfo.UPDATEHOST = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWHOSTLOCATION")
                        {
                            ObjGroupPermissionInfo.VIEWHOSTLOCATION = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDHOSTLOCATION")
                        {
                            ObjGroupPermissionInfo.ADDHOSTLOCATION = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEHOSTLOCATION")
                        {
                            ObjGroupPermissionInfo.UPDATEHOSTLOCATION = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETEHOSTLOCATION")
                        {
                            ObjGroupPermissionInfo.DELETEHOSTLOCATION = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWHOSTLOCATIONS")
                        {
                            ObjGroupPermissionInfo.VIEWHOSTLOCATIONS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEHOSTLOCATIONS")
                        {
                            ObjGroupPermissionInfo.UPDATEHOSTLOCATIONS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWHOSTFLAGS")
                        {
                            ObjGroupPermissionInfo.VIEWHOSTFLAGS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "FNCOMPINGGROUPPERMISSIONS")
                        {
                            ObjGroupPermissionInfo.FNCOMPINGGROUPPERMISSIONS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "FNTIERADJUSTLIMIT")
                        {
                            ObjGroupPermissionInfo.FNTIERADJUSTLIMIT = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "FNBUCKETADJUSTLIMIT")
                        {
                            ObjGroupPermissionInfo.FNBUCKETADJUSTLIMIT = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEHOSTFLAGS")
                        {
                            ObjGroupPermissionInfo.UPDATEHOSTFLAGS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPROMOTIONS")
                        {
                            ObjGroupPermissionInfo.VIEWPROMOTIONS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPROMOTIONSTAB")
                        {
                            ObjGroupPermissionInfo.VIEWPROMOTIONSTAB = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "QUALIFYAWARD")
                        {
                            ObjGroupPermissionInfo.QUALIFYAWARD = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDPLAYEROPTINS")
                        {
                            ObjGroupPermissionInfo.ADDPLAYEROPTINS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPLAYEROPTINS")
                        {
                            ObjGroupPermissionInfo.VIEWPLAYEROPTINS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ACTIVATEENTRIES")
                        {
                            ObjGroupPermissionInfo.ACTIVATEENTRIES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADJUSTENTRIES")
                        {
                            ObjGroupPermissionInfo.ADJUSTENTRIES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWINVITED")
                        {
                            ObjGroupPermissionInfo.VIEWINVITED = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDINVITED")
                        {
                            ObjGroupPermissionInfo.ADDINVITED = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEROLLOVER")
                        {
                            ObjGroupPermissionInfo.UPDATEROLLOVER = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWMANAGECOMP")
                        {
                            ObjGroupPermissionInfo.VIEWMANAGECOMP = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWMANAGEOUTLETTYPES")
                        {
                            ObjGroupPermissionInfo.VIEWMANAGEOUTLETTYPES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWMANAGEOUTLET")
                        {
                            ObjGroupPermissionInfo.VIEWMANAGEOUTLET = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWMANAGECOMPITEMS")
                        {
                            ObjGroupPermissionInfo.VIEWMANAGECOMPITEMS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEMANAGECOMP")
                        {
                            ObjGroupPermissionInfo.UPDATEMANAGECOMP = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEMANAGEOUTLETTYPES")
                        {
                            ObjGroupPermissionInfo.UPDATEMANAGEOUTLETTYPES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEMANAGEOUTLET")
                        {
                            ObjGroupPermissionInfo.UPDATEMANAGEOUTLET = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEMANAGECOMPITEMS")
                        {
                            ObjGroupPermissionInfo.UPDATEMANAGECOMPITEMS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETEMANAGECOMP")
                        {
                            ObjGroupPermissionInfo.DELETEMANAGECOMP = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETEMANAGEOUTLETTYPES")
                        {
                            ObjGroupPermissionInfo.DELETEMANAGEOUTLETTYPES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETEMANAGEOUTLET")
                        {
                            ObjGroupPermissionInfo.DELETEMANAGEOUTLET = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETEMANAGECOMPITEMS")
                        {
                            ObjGroupPermissionInfo.DELETEMANAGECOMPITEMS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VOIDCOMP")
                        {
                            ObjGroupPermissionInfo.VOIDCOMP = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REDEEMCOMP")
                        {
                            ObjGroupPermissionInfo.REDEEMCOMP = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VOIDDISCRETIONARYCOMP")
                        {
                            ObjGroupPermissionInfo.VOIDDISCRETIONARYCOMP = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPLAYEROFFERS")
                        {
                            ObjGroupPermissionInfo.VIEWPLAYEROFFERS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWOFFERSTAB")
                        {
                            ObjGroupPermissionInfo.VIEWOFFERSTAB = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWALLOFFERS")
                        {
                            ObjGroupPermissionInfo.VIEWALLOFFERS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDPLAYERTOOFFER")
                        {
                            ObjGroupPermissionInfo.ADDPLAYERTOOFFER = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETEPLAYEROFFER")
                        {
                            ObjGroupPermissionInfo.DELETEPLAYEROFFER = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETEOFFER")
                        {
                            ObjGroupPermissionInfo.DELETEOFFER = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEPLAYERLINKTYPE")
                        {
                            ObjGroupPermissionInfo.MANAGEPLAYERLINKTYPE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PLAYERARCHIVECONFIGURATION")
                        {
                            ObjGroupPermissionInfo.PLAYERARCHIVECONFIGURATION = true;

                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ARCHIVEPLAYER")
                        {
                            ObjGroupPermissionInfo.ARCHIVEPLAYER = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DONOTARCHIVE")
                        {
                            ObjGroupPermissionInfo.DONOTARCHIVE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "RECOVERARCHIVEDPLAYER")
                        {
                            ObjGroupPermissionInfo.RECOVERARCHIVEDPLAYER = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PLAYERBULKARCHIVE")
                        {
                            ObjGroupPermissionInfo.PLAYERBULKARCHIVE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEMOBILEDEVICES")
                        {
                            ObjGroupPermissionInfo.MANAGEMOBILEDEVICES = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWTODAYSTIERPOINTS")
                        {
                            ObjGroupPermissionInfo.VIEWTODAYSTIERPOINTS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWTODAYSCOMP")
                        {
                            ObjGroupPermissionInfo.VIEWTODAYSCOMP = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWHOTELRESERVATION")
                        {
                            ObjGroupPermissionInfo.VIEWHOTELRESERVATION = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ENROLLPLAYER")
                        {
                            ObjGroupPermissionInfo.ENROLLPLAYER = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEPLAYERPRIMARYINFORMATION")
                        {
                            ObjGroupPermissionInfo.UPDATEPLAYERPRIMARYINFORMATION = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEPLAYERADDRESS")
                        {
                            ObjGroupPermissionInfo.UPDATEPLAYERADDRESS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEPLAYEREMAIL")
                        {
                            ObjGroupPermissionInfo.UPDATEPLAYEREMAIL = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEPLAYERPHONE")
                        {
                            ObjGroupPermissionInfo.UPDATEPLAYERPHONE = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEPLAYERIDENTIFICATION")
                        {
                            ObjGroupPermissionInfo.UPDATEPLAYERIDENTIFICATION = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEPLAYEROTHERINFORMATION")
                        {
                            ObjGroupPermissionInfo.UPDATEPLAYEROTHERINFORMATION = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDDAPSTATUS")
                        {
                            ObjGroupPermissionInfo.ADDDAPSTATUS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADJUSTADGROUPENTRYLIMITS")
                        {
                            ObjGroupPermissionInfo.ADJUSTADGROUPENTRYLIMITS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWAWARDSTAB")
                        {
                            ObjGroupPermissionInfo.VIEWAWARDSTAB = true;

                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ASSIGNAWARD")
                        {
                            ObjGroupPermissionInfo.ASSIGNAWARD = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VOIDAWARD")
                        {
                            ObjGroupPermissionInfo.VOIDAWARD = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VOIDAWARDBATCH")
                        {
                            ObjGroupPermissionInfo.VOIDAWARDBATCH = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWOVERFLOWRATINGS")
                        {
                            ObjGroupPermissionInfo.VIEWOVERFLOWRATINGS = true;

                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REINSTATEOVERFLOWRATINGS")
                        {
                            ObjGroupPermissionInfo.REINSTATEOVERFLOWRATINGS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REASSIGNOVERFLOWRATING")
                        {
                            ObjGroupPermissionInfo.REASSIGNOVERFLOWRATING = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEOVERFLOWEARN")
                        {
                            ObjGroupPermissionInfo.MANAGEOVERFLOWEARN = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "VIEWPLAYPLUS")
                        {
                            ObjGroupPermissionInfo.VIEWPLAYPLUS = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "VIEWTRIPSUMMARY")
                        {
                            ObjGroupPermissionInfo.VIEWTRIPSUMMARY = true;
                        }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWRUNNINGBALANCESTAB") { ObjGroupPermissionInfo.VIEWRUNNINGBALANCESTAB = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWCOMPEARNINGSTAB") { ObjGroupPermissionInfo.VIEWCOMPEARNINGSTAB = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWTIERPOINTEARNINGSTAB") { ObjGroupPermissionInfo.VIEWTIERPOINTEARNINGSTAB = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWTIERHISTORYTAB") { ObjGroupPermissionInfo.VIEWTIERHISTORYTAB = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWTRIPSTAB") { ObjGroupPermissionInfo.VIEWTRIPSTAB = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPLOADPROPERTYIMAGE") { ObjGroupPermissionInfo.UPLOADPROPERTYIMAGE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MOB_UPLOADMOBILEIMAGES") { ObjGroupPermissionInfo.MOB_UPLOADMOBILEIMAGES = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PURGEEXCEPTIONVIEW") { ObjGroupPermissionInfo.PURGEEXCEPTIONVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PURGEEXCEPTIONDELETE") { ObjGroupPermissionInfo.PURGEEXCEPTIONDELETE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PURGEEXCEPTIONADD") { ObjGroupPermissionInfo.PURGEEXCEPTIONADD = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "FLEXRULELISTVIEW") { ObjGroupPermissionInfo.REWARDSRULELISTVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "FLEXRULELISTADD") { ObjGroupPermissionInfo.REWARDSRULELISTADD = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "FLEXRULELISTEDIT") { ObjGroupPermissionInfo.REWARDSRULELISTEDIT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "FLEXRULELISTINACTIVE") { ObjGroupPermissionInfo.REWARDSRULELISTINACTIVE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "FLEXRULELISTINDADD") { ObjGroupPermissionInfo.REWARDSRULELISTINDADD = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "FLEXRULELISTINDREMOVE") { ObjGroupPermissionInfo.REWARDSRULELISTINDREMOVE = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "OVERRIDEREDEEMPLAYERVALUE") { ObjGroupPermissionInfo.OVERRIDEREDEEMPLAYERVALUE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITREDEEMPLAYEROFFERVALUE") { ObjGroupPermissionInfo.EDITREDEEMPLAYEROFFERVALUE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REDEEMPLAYEROFFER") { ObjGroupPermissionInfo.REDEEMPLAYEROFFER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "RESERVEPLAYEROFFER") { ObjGroupPermissionInfo.RESERVEPLAYEROFFER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "OFFERPLAYERSCANBARCODE") { ObjGroupPermissionInfo.OFFERPLAYERSCANBARCODE = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REVENUECENTERVIEW") { ObjGroupPermissionInfo.REVENUECENTERVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REVENUECENTEREDIT") { ObjGroupPermissionInfo.REVENUECENTEREDIT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REVENUECENTERGROUPVIEW") { ObjGroupPermissionInfo.REVENUECENTERGROUPVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REVENUECENTERGROUPEDIT") { ObjGroupPermissionInfo.REVENUECENTERGROUPEDIT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REVENUECENTERGROUPMAPVIEW") { ObjGroupPermissionInfo.REVENUECENTERGROUPMAPVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REVENUECENTERGROUPMAPEDIT") { ObjGroupPermissionInfo.REVENUECENTERGROUPMAPEDIT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWACTIVEOFFERS") { ObjGroupPermissionInfo.VIEWACTIVEOFFERS = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWCAMPAIGN") { ObjGroupPermissionInfo.VIEWCAMPAIGN = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATECAMPAIGN") { ObjGroupPermissionInfo.UPDATECAMPAIGN = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWCAMPAIGNSEGMENT") { ObjGroupPermissionInfo.VIEWCAMPAIGNSEGMENT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATECAMPAIGNSEGMENT") { ObjGroupPermissionInfo.UPDATECAMPAIGNSEGMENT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWSEGMENTPLAYER") { ObjGroupPermissionInfo.VIEWSEGMENTPLAYER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATESEGMENTPLAYER") { ObjGroupPermissionInfo.UPDATESEGMENTPLAYER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWOFFEREXCLUDEDTIMEPERIOD") { ObjGroupPermissionInfo.VIEWOFFEREXCLUDEDTIMEPERIOD = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEOFFEREXCLUDEDTIMEPERIOD") { ObjGroupPermissionInfo.UPDATEOFFEREXCLUDEDTIMEPERIOD = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWCAMPAIGNEXCLUDEDTIMEPERIOD") { ObjGroupPermissionInfo.VIEWCAMPAIGNEXCLUDEDTIMEPERIOD = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATECAMPAIGNEXCLUDEDTIMEPERIOD") { ObjGroupPermissionInfo.UPDATECAMPAIGNEXCLUDEDTIMEPERIOD = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ECMGMTDEPLOY") { ObjGroupPermissionInfo.ECMGMTDEPLOY = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VW_MANAGEPLAYERMESSAGE") { ObjGroupPermissionInfo.VW_MANAGEPLAYERMESSAGE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VW_MESSAGEDETAIL") { ObjGroupPermissionInfo.VW_MESSAGEDETAIL = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VW_MANAGEMESSAGE") { ObjGroupPermissionInfo.VW_MANAGEMESSAGE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADD_MESSAGEDETAIL") { ObjGroupPermissionInfo.ADD_MESSAGEDETAIL = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "LINK_MANAGEMESSAGE") { ObjGroupPermissionInfo.LINK_MANAGEMESSAGE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPENDINGEARN") { ObjGroupPermissionInfo.VIEWPENDINGEARN = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PROCESSPENDINGEARN") { ObjGroupPermissionInfo.PROCESSPENDINGEARN = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VOIDPENDINGEARN") { ObjGroupPermissionInfo.VOIDPENDINGEARN = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWGIFTTAB") { ObjGroupPermissionInfo.VIEWGIFTTAB = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWOFFERTYPE") { ObjGroupPermissionInfo.VIEWOFFERTYPE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDEDITOFFERTYPE") { ObjGroupPermissionInfo.ADDEDITOFFERTYPE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITCONTACTINFORMATION") { ObjGroupPermissionInfo.EDITCONTACTINFORMATION = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWALLTRIPHISTORYGRAPH") { ObjGroupPermissionInfo.VIEWALLTRIPHISTORYGRAPH = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWBUCKETVIEW") { ObjGroupPermissionInfo.VIEWBUCKETVIEW = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REISSUECARD") { ObjGroupPermissionInfo.REISSUECARD = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADJUSTPROPERTYSELECT") { ObjGroupPermissionInfo.ADJUSTPROPERTYSELECT = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "COMPDATEMODIFYPRE") { ObjGroupPermissionInfo.COMPDATEMODIFYPRE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "COMPDATEMODIFYPOST") { ObjGroupPermissionInfo.COMPDATEMODIFYPOST = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DISCCOMPDATEMODIFYPRE") { ObjGroupPermissionInfo.DISCCOMPDATEMODIFYPRE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DISCCOMPDATEMODIFYPOST") { ObjGroupPermissionInfo.DISCCOMPDATEMODIFYPOST = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGECOMPACCTG") { ObjGroupPermissionInfo.MANAGECOMPACCTG = true; }
                        // For PreferenceCategory
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PREFERENCEVIEWALL") { ObjGroupPermissionInfo.PREFERENCEVIEWALL = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PREFERENCEVIEWDEFAULTPROP") { ObjGroupPermissionInfo.PREFERENCEVIEWDEFAULTPROP = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PREFERENCEADDALL") { ObjGroupPermissionInfo.PREFERENCEADDALL = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PREFERENCEADDDEFAULT") { ObjGroupPermissionInfo.PREFERENCEADDDEFAULT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PREFERENCEEDITALL") { ObjGroupPermissionInfo.PREFERENCEEDITALL = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PREFERENCEEDITDEFAULT") { ObjGroupPermissionInfo.PREFERENCEEDITDEFAULT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PREFERENCEREPLYTOALL") { ObjGroupPermissionInfo.PREFERENCEREPLYTOALL = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PREFERENCEREPLYTODEFAULT") { ObjGroupPermissionInfo.PREFERENCEREPLYTODEFAULT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PREFERENCEDELETEOTHERALL") { ObjGroupPermissionInfo.PREFERENCEDELETEOTHERALL = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PREFERENCEDELETEOTHERDEFAULT") { ObjGroupPermissionInfo.PREFERENCEDELETEOTHERDEFAULT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEPREFERENCES") { ObjGroupPermissionInfo.MANAGEPREFERENCES = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWEARNINGDETAIL") { ObjGroupPermissionInfo.VIEWEARNINGDETAIL = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEPLAYERINTERESTPREFERENCES") { ObjGroupPermissionInfo.MANAGEPLAYERINTERESTPREFERENCES = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWDISCRETIONARYCOMPTAB") { ObjGroupPermissionInfo.VIEWDISCRETIONARYCOMPTAB = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWCONTACTINFOTAB") { ObjGroupPermissionInfo.VIEWCONTACTINFOTAB = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGESOCIALTYPES") { ObjGroupPermissionInfo.MANAGESOCIALTYPES = true; }
                        //Entity for Flex rule
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWREWARDRULES") { ObjGroupPermissionInfo.VIEWREWARDSRULES = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPROPFLEXRULES") { ObjGroupPermissionInfo.VIEWPROPREWARDSRULES = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "BUILDPROPRULES") { ObjGroupPermissionInfo.BUILDPROPRULES = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "APPROVEPROPRULE") { ObjGroupPermissionInfo.APPROVEPROPRULE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "INACTIVATERULES") { ObjGroupPermissionInfo.INACTIVATERULES = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "INACTIVATEPROPRULES") { ObjGroupPermissionInfo.INACTIVATEPROPRULES = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "COPYFLEXRULES") { ObjGroupPermissionInfo.COPYREWARDSRULES = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "SHOWBUCKETAWARDS") { ObjGroupPermissionInfo.SHOWBUCKETAWARDS = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DATADISPLAYVIEW") { ObjGroupPermissionInfo.DATADISPLAYVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DATADISPLAYCUSTOMVIEW") { ObjGroupPermissionInfo.DATADISPLAYCUSTOMVIEW = true; }

                        // For Player Enrollment
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITENROLLMENTTYPETAB") { ObjGroupPermissionInfo.EDITENROLLMENTTYPETAB = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITIDENTIFICATIONTAB") { ObjGroupPermissionInfo.EDITIDENTIFICATIONTAB = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITDUPLICATETAB") { ObjGroupPermissionInfo.EDITDUPLICATETAB = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITOTHERTAB") { ObjGroupPermissionInfo.EDITOTHERTAB = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ENROLLCREDITACCOUNT") { ObjGroupPermissionInfo.ENROLLCREDITACCOUNT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ENROLLSTANDARDACCOUNT") { ObjGroupPermissionInfo.ENROLLSTANDARDACCOUNT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITSSNOPTIONTAB") { ObjGroupPermissionInfo.EDITSSNOPTIONTAB = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITSTANDARDACCOUNT") { ObjGroupPermissionInfo.EDITSTANDARDACCOUNT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITCREDITACCOUNT") { ObjGroupPermissionInfo.EDITCREDITACCOUNT = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEOFFERPROPERTIES") { ObjGroupPermissionInfo.MANAGEOFFERPROPERTIES = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWOFFERPROPERTIES") { ObjGroupPermissionInfo.VIEWOFFERPROPERTIES = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEOFFERPROGRAMS") { ObjGroupPermissionInfo.MANAGEOFFERPROGRAMS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWOFFERPROGRAMS") { ObjGroupPermissionInfo.VIEWOFFERPROGRAMS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEOFFERDISCLAIMERS") { ObjGroupPermissionInfo.MANAGEOFFERDISCLAIMERS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWOFFERDISCLAIMERS") { ObjGroupPermissionInfo.VIEWOFFERDISCLAIMERS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWSSN") { ObjGroupPermissionInfo.VIEWSSN = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "SSNREQUIRED") { ObjGroupPermissionInfo.SSNREQUIRED = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_OVERRIDEREMOVEPATRON") { ObjGroupPermissionInfo.TM_OVERRIDEREMOVEPATRON = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_VIEWSCHEDULE") { ObjGroupPermissionInfo.TM_VIEWSCHEDULE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_EDITTOUR") { ObjGroupPermissionInfo.TM_EDITTOUR = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_OVERRIDEEDITTOUR") { ObjGroupPermissionInfo.TM_OVERRIDEEDITTOUR = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_MANAGECARRIER") { ObjGroupPermissionInfo.TM_MANAGECARRIER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_MANAGEOPERATOR") { ObjGroupPermissionInfo.TM_MANAGEOPERATOR = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_MANAGEAGREEMENT") { ObjGroupPermissionInfo.TM_MANAGEAGREEMENT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_VIEWAGREEMENT") { ObjGroupPermissionInfo.TM_VIEWAGREEMENT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_ADDAGREEMENT") { ObjGroupPermissionInfo.TM_ADDAGREEMENT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_TRANMGMTADMINISTRATION") { ObjGroupPermissionInfo.TM_TRANMGMTADMINISTRATION = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_OVERRIDEEXPIREDINSURANCE") { ObjGroupPermissionInfo.TM_OVERRIDEEXPIREDINSURANCE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_TRANPROFITABILITY") { ObjGroupPermissionInfo.TM_TRANPROFITABILITY = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_VIEWTRANSPORTATIONMGMT") { ObjGroupPermissionInfo.TM_VIEWTRANSPORTATIONMGMT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_TRANMGMTREPORTS") { ObjGroupPermissionInfo.TM_TRANMGMTREPORTS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_COMMISSIONREPORT") { ObjGroupPermissionInfo.TM_COMMISSIONREPORT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_TOURANALYSISREPORT") { ObjGroupPermissionInfo.TM_TOURANALYSISREPORT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_PROFITABILITYREPORT") { ObjGroupPermissionInfo.TM_PROFITABILITYREPORT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_INSURANCEREPORT") { ObjGroupPermissionInfo.TM_INSURANCEREPORT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_CARRIERLISTREPORT") { ObjGroupPermissionInfo.TM_CARRIERLISTREPORT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_OPERATORLISTREPORT") { ObjGroupPermissionInfo.TM_OPERATORLISTREPORT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_AGREEMENTLISTREPORT") { ObjGroupPermissionInfo.TM_AGREEMENTLISTREPORT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_TOURLISTREPORT") { ObjGroupPermissionInfo.TM_TOURLISTREPORT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "TM_MANIFESTLISTREPORT") { ObjGroupPermissionInfo.TM_MANIFESTLISTREPORT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "GROUPSMANAGE") { ObjGroupPermissionInfo.GROUPSMANAGE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "GROUPSVIEW") { ObjGroupPermissionInfo.GROUPSVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "GROUPSEDIT") { ObjGroupPermissionInfo.GROUPSEDIT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWBCOBOOKINGTYPE") { ObjGroupPermissionInfo.VIEWBCOBOOKINGTYPE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEBCOBOOKINGTYPE") { ObjGroupPermissionInfo.MANAGEBCOBOOKINGTYPE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ECMGMTVIEW") { ObjGroupPermissionInfo.ECMGMTVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ECMGMTEDIT") { ObjGroupPermissionInfo.ECMGMTEDIT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "CAMPAIGNACTIVATE") { ObjGroupPermissionInfo.CAMPAIGNACTIVATE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "CAMPAIGNAPPROVE") { ObjGroupPermissionInfo.CAMPAIGNAPPROVE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "CAMPAIGNSUSPEND") { ObjGroupPermissionInfo.CAMPAIGNSUSPEND = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "CAMPAIGNNOTAPPROVE") { ObjGroupPermissionInfo.CAMPAIGNNOTAPPROVE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWBCOPROGRAMTYPE") { ObjGroupPermissionInfo.VIEWBCOPROGRAMTYPE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEBCOPROGRAMTYPE") { ObjGroupPermissionInfo.MANAGEBCOPROGRAMTYPE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "COPYNEWCAMPAIGN") { ObjGroupPermissionInfo.COPYNEWCAMPAIGN = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Trim().ToUpper() == "COPYEXISTINGCAMPAIGN") { ObjGroupPermissionInfo.COPYEXISTINGCAMPAIGN = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWBUCKETAWARDEXCLUDEDTIMEPERIOD") { ObjGroupPermissionInfo.VIEWBUCKETAWARDEXCLUDEDTIMEPERIOD = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEBUCKETAWARDEXCLUDEDTIMEPERIOD") { ObjGroupPermissionInfo.MANAGEBUCKETAWARDEXCLUDEDTIMEPERIOD = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EBM_MASTEREVENTTABVIEW") { ObjGroupPermissionInfo.EBM_MASTEREVENTTABVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EBM_MASTEREVENTTABEDIT") { ObjGroupPermissionInfo.EBM_MASTEREVENTTABEDIT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EBM_EVENTTYPETABEDIT") { ObjGroupPermissionInfo.EBM_EVENTTYPETABEDIT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EBM_EVENTTYPETABVIEW") { ObjGroupPermissionInfo.EBM_EVENTTYPETABVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EBM_MASTEREVENTVIEW") { ObjGroupPermissionInfo.EBM_MASTEREVENTVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EBM_MASTEREVENTEDIT") { ObjGroupPermissionInfo.EBM_MASTEREVENTEDIT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EBM_EVENTPHOTOSTABEDIT") { ObjGroupPermissionInfo.EBM_EVENTPHOTOSTABEDIT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EBM_EVENTPHOTOSTABVIEW") { ObjGroupPermissionInfo.EBM_EVENTPHOTOSTABVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EBM_SCHEDULETABVIEW") { ObjGroupPermissionInfo.EBM_SCHEDULETABVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EBM_EVENTSCHEDULEVIEW") { ObjGroupPermissionInfo.EBM_EVENTSCHEDULEVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EBM_EVENTSCHEDULEEDIT") { ObjGroupPermissionInfo.EBM_EVENTSCHEDULEEDIT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EBM_EVENTSERIESEDIT") { ObjGroupPermissionInfo.EBM_EVENTSERIESEDIT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EBM_DELETEBLOCK") { ObjGroupPermissionInfo.EBM_DELETEBLOCK = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EBM_EVENTBLOCKEDIT") { ObjGroupPermissionInfo.EBM_EVENTBLOCKEDIT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EBM_EVENTBLOCKVIEW") { ObjGroupPermissionInfo.EBM_EVENTBLOCKVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EBM_EVENTBLOCKOVERAGE") { ObjGroupPermissionInfo.EBM_EVENTBLOCKOVERAGE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EVENTBLOCKEDIT_PATRONTICKETSTATUS") { ObjGroupPermissionInfo.EVENTBLOCKEDIT_PATRONTICKETSTATUS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DAPOVERRIDE") { ObjGroupPermissionInfo.DAPOVERRIDE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REMOVEDECEASEDFLAG") { ObjGroupPermissionInfo.REMOVEDECEASEDFLAG = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEPLAYERPREFERENCE") { ObjGroupPermissionInfo.MANAGEPLAYERPREFEERENCE = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "CAMPAIGNDOCUMENTEDIT") { ObjGroupPermissionInfo.CAMPAIGNDOCUMENTEDIT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "CAMPAIGNDOCUMENTVIEW") { ObjGroupPermissionInfo.CAMPAIGNDOCUMENTVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "CAMPAIGNIMAGEEDIT") { ObjGroupPermissionInfo.CAMPAIGNIMAGEEDIT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "CAMPAIGNIMAGEVIEW")
                        {
                            ObjGroupPermissionInfo.CAMPAIGNIMAGEVIEW = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REMOVEPLAYER") { ObjGroupPermissionInfo.REMOVEPLAYER = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGETRIPDEFINITION") { ObjGroupPermissionInfo.MANAGETRIPDEFINITION = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITCAMPAIGNSTATUS") { ObjGroupPermissionInfo.EDITCAMPAIGNSTATUS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PLAYERREBUILD") { ObjGroupPermissionInfo.PLAYERREBUILD = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MODIFYOFFERS") { ObjGroupPermissionInfo.MODIFYOFFERS = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITCMSCREDITACCOUNT") { ObjGroupPermissionInfo.EDITCMSCREDITACCOUNT = true; }

                        // Corporate Reward
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWCORPREWARD") { ObjGroupPermissionInfo.VIEWCORPREWARD = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGECORPREWARD") { ObjGroupPermissionInfo.MANAGECORPREWARD = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADJUSTCORPREWARDBALANCE") { ObjGroupPermissionInfo.ADJUSTCORPREWARDBALANCE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITEMAILNOTIFICATIONS") { ObjGroupPermissionInfo.EDITEMAILNOTIFICATIONS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWEMAILNOTIFICATIONS") { ObjGroupPermissionInfo.VIEWEMAILNOTIFICATIONS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEEMAILNOTIFICATIONS") { ObjGroupPermissionInfo.MANAGEEMAILNOTIFICATIONS = true; }

                        // Discounts
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWDISCOUNTS") { ObjGroupPermissionInfo.VIEWDISCOUNTS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEDISCOUNTS") { ObjGroupPermissionInfo.MANAGEDISCOUNTS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPLAYERDISCOUNTS") { ObjGroupPermissionInfo.VIEWPLAYERDISCOUNTS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REVENUECENTERGROUPDISCMAPVIEW") { ObjGroupPermissionInfo.REVENUECENTERGROUPDISCMAPVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REVENUECENTERGROUPDISCMAPEDIT") { ObjGroupPermissionInfo.REVENUECENTERGROUPDISCMAPEDIT = true; }

                        //Transaction Log
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPLAYERTRANSACTIONLOG") { ObjGroupPermissionInfo.VIEWPLAYERTRANSACTIONLOG = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWUSERTRANSACTIONLOG") { ObjGroupPermissionInfo.VIEWUSERTRANSACTIONLOG = true; }

                        //Property DAP
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDPROPDAP") { ObjGroupPermissionInfo.ADDPROPDAP = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETEPROPDAP") { ObjGroupPermissionInfo.DELETEPROPDAP = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "CONFIGUREPROPDAP") { ObjGroupPermissionInfo.CONFIGUREPROPDAP = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPROPDAP") { ObjGroupPermissionInfo.VIEWPROPDAP = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "DAPPROPOVERRIDE") { ObjGroupPermissionInfo.DAPPROPOVERRIDE = true; }
                        //BalanceTransfer Log
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "RECONCILEPLAYERBALANCE") { ObjGroupPermissionInfo.RECONCILEPLAYERBALANCE = true; }
                        //Account Type
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ALLOWPLAYERACCOUNTTYPEUPDATE") { ObjGroupPermissionInfo.ALLOWPLAYERACCOUNTTYPEUPDATE = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITPERIODICAWARD") { ObjGroupPermissionInfo.EDITPERIODICAWARD = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPERIODICAWARD") { ObjGroupPermissionInfo.VIEWPERIODICAWARD = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper() == "VIEWNETWORKSUBNETCONFIG") { ObjGroupPermissionInfo.VIEWNETWORKSUBNETCONFIG = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper() == "ADDNETWORKSUBNETCONFIG") { ObjGroupPermissionInfo.ADDNETWORKSUBNETCONFIG = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper() == "DELETENETWORKSUBNETCONFIG") { ObjGroupPermissionInfo.DELETENETWORKSUBNETCONFIG = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWMANAGEASSETGROUP") { ObjGroupPermissionInfo.VIEWMANAGEASSETGROUP = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPOINTMULTIPLIER") { ObjGroupPermissionInfo.VIEWPOINTMULTIPLIER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "REPROCESSMULTIPLIER") { ObjGroupPermissionInfo.REPROCESSPOINTMULTIPLIER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "POINTMULTIPLIERINDEVELOPMENT") { ObjGroupPermissionInfo.POINTMULTIPLIERINDEVELOPMENT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "POINTMULTIPLIERINAWAITINGAPPROVAL") { ObjGroupPermissionInfo.POINTMULTIPLIERINAWAITINGAPPROVAL = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "POINTMULTIPLIERACTIVE") { ObjGroupPermissionInfo.POINTMULTIPLIERACTIVE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "POINTMULTIPLIERINACTIVE") { ObjGroupPermissionInfo.POINTMULTIPLIERINACTIVE = true; }

                        //Rating Exception
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PROCESSRATINGEXCEPTIONS") { ObjGroupPermissionInfo.PROCESSRATINGEXCEPTIONS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "IGNORERATINGEXCEPTIONS") { ObjGroupPermissionInfo.IGNORERATINGEXCEPTIONS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWRATINGEXCEPTIONS") { ObjGroupPermissionInfo.VIEWRATINGEXCEPTIONS = true; }
                        //VOID PLAYER RATINGS 
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "VIEWPLAYERVOIDRATING") { ObjGroupPermissionInfo.VPR_VIEWVOIDPLAYERRATING = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "ADDVOIDPLAYERRATING") { ObjGroupPermissionInfo.VPR_ADDVOIDPLAYERRATING = true; }


                        //Loyalty Pay Plus
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "PP_VIEWPAYPLUSTAB") { ObjGroupPermissionInfo.PP_VIEWPAYPLUSTAB = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "PP_VIEWLOGS") { ObjGroupPermissionInfo.PP_VIEWLOGS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "PP_VIEWPAYPLUSFLAG") { ObjGroupPermissionInfo.PP_VIEWPAYPLUSFLAG = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "PP_EDITCONFIGURATION")
                        {
                            ObjGroupPermissionInfo.PP_EDITCONFIGURATION = true;
                        }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "PP_VIEWCONFIGURATION")
                        {
                            ObjGroupPermissionInfo.PP_VIEWCONFIGURATION = true;
                        }

                        //Custom Content
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "VIEW_CUSTOMCONTENT1") { ObjGroupPermissionInfo.VIEW_CUSTOMCONTENT1 = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "VIEW_CUSTOMCONTENT2") { ObjGroupPermissionInfo.VIEW_CUSTOMCONTENT2 = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "VIEW_CUSTOMCONTENT3") { ObjGroupPermissionInfo.VIEW_CUSTOMCONTENT3 = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "VIEW_CUSTOMCONTENT4") { ObjGroupPermissionInfo.VIEW_CUSTOMCONTENT4 = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "VIEW_CUSTOMCONTENT5") { ObjGroupPermissionInfo.VIEW_CUSTOMCONTENT5 = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "VIEW_CUSTOMCONTENT6") { ObjGroupPermissionInfo.VIEW_CUSTOMCONTENT6 = true; }

                        // Rain Maker
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "RAINMAKER_UPDATEPROPERTY") { ObjGroupPermissionInfo.RAINMAKER_UPDATEPROPERTY = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "RAINMAKER_UPDATEPROPERTYGROUP") { ObjGroupPermissionInfo.RAINMAKER_UPDATEPROPERTYGROUP = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "RAINMAKER_VIEWPROPERTY") { ObjGroupPermissionInfo.RAINMAKER_VIEWPROPERTY = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "RAINMAKER_VIEWPROPERTYGROUP") { ObjGroupPermissionInfo.RAINMAKER_VIEWPROPERTYGROUP = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == CONFIGURE_PROMO_EXPIRATION) { ObjGroupPermissionInfo.CONFIGUREPROMOEXPIRATION = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITCONFIGUREPROMOEXPIRATION") { ObjGroupPermissionInfo.EDITCONFIGUREPROMOEXPIRATION = true; }

                        //Exclusion Plan
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "EXCLUSIONALERTCREATE") { ObjGroupPermissionInfo.EXCLUSIONALERTCREATE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "EXCLUSIONALERTUPDATE") { ObjGroupPermissionInfo.EXCLUSIONALERTUPDATE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "EXCLUSIONALERTVIEW") { ObjGroupPermissionInfo.EXCLUSIONALERTVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "EXCLUSIONPLANCREATE") { ObjGroupPermissionInfo.EXCLUSIONPLANCREATE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "EXCLUSIONPLANDELETE") { ObjGroupPermissionInfo.EXCLUSIONPLANDELETE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "EXCLUSIONPLANUPDATE") { ObjGroupPermissionInfo.EXCLUSIONPLANUPDATE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "EXCLUSIONPLANVIEW") { ObjGroupPermissionInfo.EXCLUSIONPLANVIEW = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "EXCLUSIONPLANADDPLAYER") { ObjGroupPermissionInfo.EXCLUSIONPLANADDPLAYER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "EXCLUSIONPLANREMOVEPLAYER") { ObjGroupPermissionInfo.EXCLUSIONPLANREMOVEPLAYER = true; }

                        //Parq Enrollment
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "ASSOCIATE_ALTERNATE_CARD") { ObjGroupPermissionInfo.ASSOCIATE_ALTERNATE_CARD = true; }

                        ////Balance permission
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "VIEWTIERPOINTS") { ObjGroupPermissionInfo.VIEWTIERPOINTS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "VIEWCOMPS") { ObjGroupPermissionInfo.VIEWCOMPS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "VIEWCASHBACKPOINTS") { ObjGroupPermissionInfo.VIEWCASHBACKPOINTS = true; }

                        //Achiever Redeem
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "UNIVERSALACHIEVERREDEEM") { ObjGroupPermissionInfo.UNIVERSALACHIEVERREDEEM = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "VIEWPROMOTIONANALYSIS") { ObjGroupPermissionInfo.VIEWPROMOTIONANALYSIS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "EXPORTPLAYERSTATS") { ObjGroupPermissionInfo.EXPORTPLAYERSTATS = true; }

                        //AccountType
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "VIEWPLAYERACCOUNTTYPE") { ObjGroupPermissionInfo.VIEWPLAYERACCOUNTTYPE = true; }

                        //Manage Exclusion 
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "ADDPROPEXCLUSIONPLAYER") { ObjGroupPermissionInfo.ADDPROPEXCLUSIONPLAYER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "DELETEPROPEXCLUSIONPLAYER") { ObjGroupPermissionInfo.DELETEPROPEXCLUSIONPLAYER = true; }

                        //Report Configuration
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == VIEW_REPORT_CONFIGURATION) { ObjGroupPermissionInfo.VIEWREPORTCONFIGURATION = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == EDIT_REPORT_CONFIGURATION) { ObjGroupPermissionInfo.EDITREPORTCONFIGURATION = true; }

                        //PBT Configuration
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == REPORT_PBT_TRANS_AUDIT_LOG) { ObjGroupPermissionInfo.REPORTPROMOTRANSAUDITLOG = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == VIEW_PBT_BALANCES) { ObjGroupPermissionInfo.VIEWPROMOBALANCES = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == VIEW_PBT_TRANSACTIONS_TAB) { ObjGroupPermissionInfo.VIEWPROMOTRANSACTIONSTAB = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == SC_VIEW_PBT_BALANCES) { ObjGroupPermissionInfo.SC_VIEWPROMOBALANCES = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == EDIT_ADJ_EXPIRATION) { ObjGroupPermissionInfo.EDITADJEXPIRATION = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == PROMO_ADJ_LOCAL) { ObjGroupPermissionInfo.PROMOADJLOCAL = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == UNFREEZEACCOUNT) { ObjGroupPermissionInfo.UNFREEZEACCOUNT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == SC_UNFREEZEACCOUNT) { ObjGroupPermissionInfo.SC_UNFREEZEACCOUNT = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == ADJUST_REWARD_MATRIX) { ObjGroupPermissionInfo.ADJUSTREWARDMATRIX = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == VIEW_CONTACT_INFORMATION) { ObjGroupPermissionInfo.VIEWCONTACTINFORMATION = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == INACTIVE_ACCOUNT_AUTH) { ObjGroupPermissionInfo.INACTIVEACCOUNTAUTH = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "BUCKETAWARDSTABDISPLAYEXPORT") { ObjGroupPermissionInfo.BUCKETAWARDSTABDISPLAYEXPORT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "ALLOWBASERULEOPTION") { ObjGroupPermissionInfo.ALLOWBASERULEOPTION = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "VIEWKIOSKPROMOTIONSTAB") { ObjGroupPermissionInfo.VIEWKIOSKPROMOTIONSTAB = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "EDITOTHERPROMOEXPIRATION") { ObjGroupPermissionInfo.EDITOTHERPROMOEXPIRATION = true; }

                        //View SubBucket on DashBoard
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "VIEWCOMPSSUBBUCKET") { ObjGroupPermissionInfo.VIEWCOMPSSUBBUCKET = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "VIEWCASHBACKPOINTSSUBBUCKET") { ObjGroupPermissionInfo.VIEWCASHBACKPOINTSSUBBUCKET = true; }

                        //Display Eleven Digit Universal Player Id
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == DISPLAY_ELEVEN_DIGIT) { ObjGroupPermissionInfo.DISPLAYELEVENDIGIT = true; }

                        // Show/hide subbucket dropdown on Adjust Balance page
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == ADJUST_SUBBUCKET_BALANCES) { ObjGroupPermissionInfo.ADJUSTSUBBUCKETBALANCES = true; }

                        //Nine Digit External ID
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "VIEWNINEDIGITEXTERNALID") { ObjGroupPermissionInfo.VIEWNINEDIGITEXTERNALID = true; }

                        //Managed Restricted Permission
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "VIEWRESTRICTEDPERMISSIONS") { ObjGroupPermissionInfo.VIEWRESTRICTEDPERMISSIONS = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "SAVERESTRICTEDPERMISSIONS") { ObjGroupPermissionInfo.SAVERESTRICTEDPERMISSIONS = true; }

                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "SC_VIEWHOTELRESERVATION") { ObjGroupPermissionInfo.SC_VIEWHOTELRESERVATION = true; }

                        //Permisson for assigning primary host to player 
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "ASSIGNPRIMARYHOST") { ObjGroupPermissionInfo.ASSIGNPRIMARYHOST = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "ASSIGNPRIMARYHOSTBULK") { ObjGroupPermissionInfo.ASSIGNPRIMARYHOSTBULK = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "SC_ASSIGNPRIMARYHOST") { ObjGroupPermissionInfo.SC_ASSIGNPRIMARYHOST = true; }

                        //Permission for Pin Add/Reset
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "SC_PINADD") { ObjGroupPermissionInfo.SC_PINADD = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "SC_PINRESET") { ObjGroupPermissionInfo.SC_PINRESET = true; }


                        //Profitability Permission
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "CONFIGUREPROFITABILITY") { ObjGroupPermissionInfo.CONFIGUREPROFITABILITY = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "VIEWPROFITABILITYTAB") { ObjGroupPermissionInfo.VIEWPROFITABILITYTAB = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "SC_VIEWPROFITABILITYTAB") { ObjGroupPermissionInfo.SC_VIEWPROFITABILITYTAB = true; }

                        //Configurable Exclusion
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "CONFIGURABLEEXCLUSIONVIEW") { ObjGroupPermissionInfo.CONFIGURABLEEXCLUSIONVIEW = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "CONFIGURABLEEXCLUSIONADDEDIT") { ObjGroupPermissionInfo.CONFIGURABLEEXCLUSIONADDEDIT = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "VIEWCONFIGUREDEXCLUSIONPLAYER") { ObjGroupPermissionInfo.VIEWCONFIGUREDEXCLUSIONPLAYER = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "ADDCONFIGUREDEXCLUSIONPLAYER") { ObjGroupPermissionInfo.ADDCONFIGUREDEXCLUSIONPLAYER = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "REMOVECONFIGUREDEXCLUSIONPLAYER") { ObjGroupPermissionInfo.REMOVECONFIGUREDEXCLUSIONPLAYER = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "MASSADDCONFIGUREDEXCLUSIONPLAYER") { ObjGroupPermissionInfo.MASSADDCONFIGUREDEXCLUSIONPLAYER = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "MASSREMOVECONFIGUREDEXCLUSIONPLAYER") { ObjGroupPermissionInfo.MASSREMOVECONFIGUREDEXCLUSIONPLAYER = true; }

                        // Bucket type transaction tab permission                        
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "EXCLUSIONMODIFYDATES") { ObjGroupPermissionInfo.EXCLUSIONMODIFYDATES = true; }

                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "ADDEDITBUCKETVIEW") { ObjGroupPermissionInfo.ADDEDITBUCKETVIEW = true; }
                        else if (dataReader["FunctionName"].ToString().ToUpper().Trim() == "ADDEDITBUCKET") { ObjGroupPermissionInfo.ADDEDITBUCKET = true; }
                        //For viewing player transaction tab
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "VIEWPLAYERBUCKETTRANSACTION") { ObjGroupPermissionInfo.VIEWPLAYERBUCKETTRANSACTION = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Equals("VIEWEDITPAYMENTMAPPING", StringComparison.InvariantCultureIgnoreCase)) { ObjGroupPermissionInfo.VIEWEDITPAYMENTMAPPING = true; }

                        //For viewing player earning tab
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "VIEWPLAYERBUCKETEARNING") { ObjGroupPermissionInfo.VIEWPLAYERBUCKETEARNING = true; }

                        //GameParPercent and CalTheoPct
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "GAMEPARPERCENTAGE") { ObjGroupPermissionInfo.GAMEPARPERCENTAGE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "CALCTHEOPCT") { ObjGroupPermissionInfo.CALCTHEOPCT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "SC_GAMEPARPERCENTAGE") { ObjGroupPermissionInfo.SC_GAMEPARPERCENTAGE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "SC_CALCTHEOPCT") { ObjGroupPermissionInfo.SC_CALCTHEOPCT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "MANAGEPRIVATEOFFER") { ObjGroupPermissionInfo.MANAGEPRIVATEOFFER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "MASSRECOVERARCHIVEDACCOUNTS") { ObjGroupPermissionInfo.MASSRECOVERARCHIVEDACCOUNTS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "SEARCHADDPLAYERPRIVATEOFFER") { ObjGroupPermissionInfo.SEARCHADDPLAYERPRIVATEOFFER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "VIEWASSIGNPLAYERPRIVATEOFFER") { ObjGroupPermissionInfo.VIEWASSIGNPLAYERPRIVATEOFFER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "VIEWASSIGNPRIVATEAWARD") { ObjGroupPermissionInfo.VIEWASSIGNPRIVATEAWARD = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "DELETEPLAYERPRIVATEOFFER") { ObjGroupPermissionInfo.DELETEPLAYERPRIVATEOFFER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "DELETEPRIVATEOFFER") { ObjGroupPermissionInfo.DELETEPRIVATEOFFER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "VOIDPRIVATEAWARD") { ObjGroupPermissionInfo.VOIDPRIVATEAWARD = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "VOIDPRIVATEAWARDBATCHUPLOAD") { ObjGroupPermissionInfo.VOIDPRIVATEAWARDBATCHUPLOAD = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "REDEEMPLAYERPRIVATEOFFER") { ObjGroupPermissionInfo.REDEEMPLAYERPRIVATEOFFER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "RESERVEPLAYERPRIVATEOFFER") { ObjGroupPermissionInfo.RESERVEPLAYERPRIVATEOFFER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "VIEWCURRENTCALENDERYEARACTIVITYREPORT") { ObjGroupPermissionInfo.VIEWCURRENTCALENDERYEARACTIVITYREPORT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper().Trim() == "GROUPMANAGEMENT") { ObjGroupPermissionInfo.GROUPMANAGEMENT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().Equals("VIEWGROUPMANAGEMENT", StringComparison.InvariantCultureIgnoreCase)) { ObjGroupPermissionInfo.VIEWGROUPMANAGEMENT = true; }

                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPLAYERGROUPSTAB") { ObjGroupPermissionInfo.VIEWPLAYERGROUPSTAB = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ISSUECASHLESSCOMP") { ObjGroupPermissionInfo.ISSUECASHLESSCOMP = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DEACTIVATEGROUP") { ObjGroupPermissionInfo.DEACTIVATEGROUP = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADDPLAYERTOGROUP") { ObjGroupPermissionInfo.ADDPLAYERTOGROUP = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "DELETEPLAYERGROUP") { ObjGroupPermissionInfo.DELETEPLAYERGROUP = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEADGROUPS") { ObjGroupPermissionInfo.MANAGEADGROUPS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEW_CUSTOMBUTTONCONFIGURATION") { ObjGroupPermissionInfo.VIEW_CUSTOMBUTTONCONFIGURATION = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWMENU") { ObjGroupPermissionInfo.VIEWMENU = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "CONFIGURECOMPEXPIRATION") { ObjGroupPermissionInfo.CONFIGURECOMPEXPIRATION = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEFUNCTIONAUTHORIZATION") { ObjGroupPermissionInfo.MANAGEFUNCTIONAUTHORIZATION = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPERMISSIONS") { ObjGroupPermissionInfo.VIEWPERMISSIONS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEAUTHORIZEDNETWORKS") { ObjGroupPermissionInfo.MANAGEAUTHORIZEDNETWORKS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGETRANSACTIONDETAIL") { ObjGroupPermissionInfo.MANAGETRANSACTIONDETAIL = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWSOFTWAREVERSIONS") { ObjGroupPermissionInfo.VIEWSOFTWAREVERSIONS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWALERTS") { ObjGroupPermissionInfo.VIEWALERTS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "CONFIGUREENROLLMENT") { ObjGroupPermissionInfo.CONFIGUREENROLLMENT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWREPORTS") { ObjGroupPermissionInfo.VIEWREPORTS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADJUSTBUCKETBALANCE") { ObjGroupPermissionInfo.ADJUSTBUCKETBALANCE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ADJUSTPLAYERTIER") { ObjGroupPermissionInfo.ADJUSTPLAYERTIER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "BALANCEEXPIRATIONFLAG") { ObjGroupPermissionInfo.BALANCEEXPIRATIONFLAG = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWBALANCES") { ObjGroupPermissionInfo.VIEWBALANCES = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "ENROLLNEWPLAYER") { ObjGroupPermissionInfo.ENROLLNEWPLAYER = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEPLAYERPREFERENCE") { ObjGroupPermissionInfo.MANAGEPLAYERPREFERENCE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITPATRONDATA") { ObjGroupPermissionInfo.EDITPATRONDATA = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PLAYERINFOSYNC") { ObjGroupPermissionInfo.PLAYERINFOSYNC = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPROPPLAY") { ObjGroupPermissionInfo.VIEWPROPPLAY = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "PUSHPLAYERENROLLMT") { ObjGroupPermissionInfo.PUSHPLAYERENROLLMT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "AWA_EVENTPRIZEREDEMPTION") { ObjGroupPermissionInfo.AWA_EVENTPRIZEREDEMPTION = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWTIERHISTORY") { ObjGroupPermissionInfo.VIEWTIERHISTORY = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWBUCKET") { ObjGroupPermissionInfo.VIEWBUCKET = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWSERVICEMONITOR") { ObjGroupPermissionInfo.VIEWSERVICEMONITOR = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWHEALTHMONITOR") { ObjGroupPermissionInfo.VIEWHEALTHMONITOR = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWPROPCONFIG") { ObjGroupPermissionInfo.VIEWPROPCONFIG = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWVARIABLEDETAILS") { ObjGroupPermissionInfo.VIEWVARIABLEDETAILS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EVENTBLOCKMANAGEMENT") { ObjGroupPermissionInfo.EVENTBLOCKMANAGEMENT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEDISCRETIONARYCOMP") { ObjGroupPermissionInfo.MANAGEDISCRETIONARYCOMP = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGECOUNTDOWN") { ObjGroupPermissionInfo.MANAGECOUNTDOWN = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEACTIVEOFFERS") { ObjGroupPermissionInfo.MANAGEACTIVEOFFERS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGECAMPAIGN") { ObjGroupPermissionInfo.MANAGECAMPAIGN = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "UPDATEOFFERSTATUS") { ObjGroupPermissionInfo.UPDATEOFFERSTATUS = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "CONFIGURETIEREXPIRATION") { ObjGroupPermissionInfo.CONFIGURETIEREXPIRATION = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWCCONFIGURATIONPROPERTY") { ObjGroupPermissionInfo.VIEWCCONFIGURATIONPROPERTY = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITBASEREINVESTMENT") { ObjGroupPermissionInfo.EDITBASEREINVESTMENT = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "MANAGEDOORMAN") { ObjGroupPermissionInfo.MANAGEDOORMAN = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "RAINMAKERPROPERTYCONFIGURATIONMENU") { ObjGroupPermissionInfo.RAINMAKERPROPERTYCONFIGURATIONMENU = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "BALANCEEXPIRATIONBULKFLAG") { ObjGroupPermissionInfo.BALANCEEXPIRATIONBULKFLAG = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "VIEWEXPIRATIONRULES") { ObjGroupPermissionInfo.VIEWEXPIRATIONRULES = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "EDITTHEOWINRANGE") { ObjGroupPermissionInfo.EDITTHEOWINRANGE = true; }
                        else if (dataReader[FUNCTION_NAME].ToString().ToUpper() == "TRANSACTIONARCHIVECONFIGURATION") { ObjGroupPermissionInfo.TRANSACTIONARCHIVECONFIGURATION = true; }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReaderToList", "GroupPermissionDAL", ex.Message);
            }
            return ObjGroupPermissionInfo;
        }
        #endregion

        #region SET PERMISSIONS TO DEFAULT
        /// <summary>
        /// Sets the permissions default.
        /// </summary>
        /// <param name="objGroupPermissionInfo">The object group permission information.</param>
        private void setPermissionsDefault(GroupPermissionInfo objGroupPermissionInfo)
        {
            objGroupPermissionInfo.ADDTIERCONFIG = false;
            objGroupPermissionInfo.EDITTIERCONFIG = false;
            objGroupPermissionInfo.VIEWTIERCONFIG = false;
            objGroupPermissionInfo.VIEWGROUPMANAGEMENT = false;
            objGroupPermissionInfo.DELETETIERCONFIG = false;
            objGroupPermissionInfo.ADDMENU = false;
            objGroupPermissionInfo.DELETEMENU = false;
            objGroupPermissionInfo.EDITUNIVERSAL = false;
            objGroupPermissionInfo.ADDUNIVERSAL = false;
            objGroupPermissionInfo.DELETEUNIVERSAL = false;
            objGroupPermissionInfo.ADDPROPCONFIG = false;
            objGroupPermissionInfo.EDITPROPCONFIG = false;
            objGroupPermissionInfo.MODIFYPERMISSIONS = false;
            objGroupPermissionInfo.ADDEXPIRATIONRULES = false;
            objGroupPermissionInfo.EDITEXPIRATIONRULES = false;
            objGroupPermissionInfo.ADDEARNINGRULES = false;
            objGroupPermissionInfo.EDITEARNINGRULES = false;
            objGroupPermissionInfo.VIEWTIEREXPIRATIONRULES = false;
            objGroupPermissionInfo.ADDTIEREXPIRATIONRULES = false;
            objGroupPermissionInfo.EDITTIEREXPIRATIONRULES = false;
            objGroupPermissionInfo.DELETETIEREXPIRATIONRULES = false;
            objGroupPermissionInfo.VIEWSOFTMESSAGES = false;
            objGroupPermissionInfo.ADDSOFTMESSAGES = false;
            objGroupPermissionInfo.EDITSOFTMESSAGES = false;
            objGroupPermissionInfo.MERGEINQUIRY = false;
            objGroupPermissionInfo.MERGEACTION = false;
            objGroupPermissionInfo.CASHBACKEARNING = false;
            objGroupPermissionInfo.MANAGEPRIZES = false;
            objGroupPermissionInfo.PRIZEDETAILDEFINITION = false;

            objGroupPermissionInfo.AWA_PRIZEDETAILIMPORT = false;
            objGroupPermissionInfo.AWA_EVENTDEFINITION = false;
            objGroupPermissionInfo.AWA_EVENTSCHEDULE = false;
            objGroupPermissionInfo.AWA_EVENTPRIZEANDCRITERIA = false;
            objGroupPermissionInfo.AWA_EVENTLISTUPLOAD = false;
            objGroupPermissionInfo.AWA_UPDATESHIPPINGADDRESS = false;
            objGroupPermissionInfo.AWA_ADDSHIPPINGADDRESS = false;
            objGroupPermissionInfo.AWA_SPLITAWARD = false;
            objGroupPermissionInfo.AWA_REDEEMNOCHARGE = false;
            objGroupPermissionInfo.AWA_REDEEMPRIZES = false;
            objGroupPermissionInfo.AWA_CONFIGUREEVENT = false;
            objGroupPermissionInfo.AWA_RETURNPRIZE = false;
            objGroupPermissionInfo.AWA_ADJUSTINVENTORY = false;
            objGroupPermissionInfo.AWA_REPORT_EVENTREDEMPTIONHIST = false;
            objGroupPermissionInfo.AWA_MANAGEPRIZES=false;

            objGroupPermissionInfo.ADDCOMMENT = false;
            objGroupPermissionInfo.ADDDEPARTMENTCOMMENT = false;
            objGroupPermissionInfo.ADDPROPERTYCOMMENT = false;
            objGroupPermissionInfo.REPLYTOCOMMENT = false;
            objGroupPermissionInfo.VIEWCOMMENTS = false;
            objGroupPermissionInfo.MANAGEINTERESTCATEGORY = false;
            objGroupPermissionInfo.MANAGEINTERESTS = false;
            objGroupPermissionInfo.MANAGEPLAYERINTEREST = false;
            objGroupPermissionInfo.MANAGEDEPARTMENTS = false;
            objGroupPermissionInfo.EDITCOMMENTFLAGS = false;
            objGroupPermissionInfo.EDITCOMMENTTEXT = false;
            objGroupPermissionInfo.DELETECOMMENT = false;
            objGroupPermissionInfo.DELETECOMMENTENTRY = false;

            //Host Module Application
            objGroupPermissionInfo.MANAGEHOSTPROGRAM = false;
            objGroupPermissionInfo.VIEWPLAYERHOST = false;
            objGroupPermissionInfo.ADDPLAYERHOST = false;
            objGroupPermissionInfo.ADDPLAYERHOSTDETAIL = false;
            objGroupPermissionInfo.DELETEPLAYERHOSTDETAIL = false;
            objGroupPermissionInfo.VIEWPLAYERHOSTDETAILHISTORY = false;
            objGroupPermissionInfo.VIEWHOSTTYPE = false;
            objGroupPermissionInfo.ADDHOSTTYPE = false;
            objGroupPermissionInfo.DELETEHOSTTYPE = false;
            objGroupPermissionInfo.UPDATEHOSTTYPE = false;
            objGroupPermissionInfo.VIEWPLAYERTYPE = false;
            objGroupPermissionInfo.ADDPLAYERTYPE = false;
            objGroupPermissionInfo.DELETEPLAYERTYPE = false;
            objGroupPermissionInfo.UPDATEPLAYERTYPE = false;
            objGroupPermissionInfo.VIEWHOSTFLAG = false;
            objGroupPermissionInfo.ADDHOSTFLAG = false;
            objGroupPermissionInfo.DELETEHOSTFLAG = false;
            objGroupPermissionInfo.UPDATEHOSTFLAG = false;
            objGroupPermissionInfo.VIEWHOSTPLAYERDETAIL = false;
            objGroupPermissionInfo.EXPORTHOSTPLAYERDETAIL = false;
            objGroupPermissionInfo.UPLOADASSIGNMENTLIST = false;
            objGroupPermissionInfo.REPROCESSASSIGNMENTLIST = false;
            objGroupPermissionInfo.VIEWHOSTS = false;
            objGroupPermissionInfo.ADDHOST = false;
            objGroupPermissionInfo.DELETEHOST = false;
            objGroupPermissionInfo.UPDATEHOST = false;
            objGroupPermissionInfo.VIEWHOSTLOCATION = false;
            objGroupPermissionInfo.ADDHOSTLOCATION = false;
            objGroupPermissionInfo.UPDATEHOSTLOCATION = false;
            objGroupPermissionInfo.DELETEHOSTLOCATION = false;
            objGroupPermissionInfo.VIEWHOSTLOCATIONS = false;
            objGroupPermissionInfo.UPDATEHOSTLOCATIONS = false;
            objGroupPermissionInfo.VIEWHOSTFLAGS = false;
            objGroupPermissionInfo.UPDATEHOSTFLAGS = false;
            objGroupPermissionInfo.VIEWPLAYEROFFERS = false;
            objGroupPermissionInfo.VIEWALLOFFERS = false;
            objGroupPermissionInfo.ADDPLAYERTOOFFER = false;
            objGroupPermissionInfo.DELETEPLAYEROFFER = false;
            objGroupPermissionInfo.DELETEOFFER = false;
            objGroupPermissionInfo.MANAGEPLAYERLINKTYPE = false;

            objGroupPermissionInfo.VIEWAWARDSTAB = false;
            objGroupPermissionInfo.ASSIGNAWARD = false;
            objGroupPermissionInfo.VOIDAWARD = false;
            objGroupPermissionInfo.VOIDAWARDBATCH = false;

            objGroupPermissionInfo.VIEWOVERFLOWRATINGS = false;
            objGroupPermissionInfo.REINSTATEOVERFLOWRATINGS = false;
            objGroupPermissionInfo.REASSIGNOVERFLOWRATING = false;
            objGroupPermissionInfo.MANAGEOVERFLOWEARN = false;

            objGroupPermissionInfo.VIEWTODAYSTIERPOINTS = false;
            objGroupPermissionInfo.VIEWTODAYSCOMP = false;
            objGroupPermissionInfo.VIEWHOTELRESERVATION = false;
            objGroupPermissionInfo.UPDATEPLAYERPRIMARYINFORMATION = false;
            objGroupPermissionInfo.UPDATEPLAYERADDRESS = false;
            objGroupPermissionInfo.UPDATEPLAYEREMAIL = false;
            objGroupPermissionInfo.UPDATEPLAYERPHONE = false;
            objGroupPermissionInfo.UPDATEPLAYERIDENTIFICATION = false;
            objGroupPermissionInfo.UPDATEPLAYEROTHERINFORMATION = false;
            objGroupPermissionInfo.ENROLLPLAYER = false;
            objGroupPermissionInfo.ADJUSTADGROUPENTRYLIMITS = false;

            objGroupPermissionInfo.VIEWPROMOTIONSTAB = false;
            objGroupPermissionInfo.VIEWRUNNINGBALANCESTAB = false;
            objGroupPermissionInfo.VIEWCOMPEARNINGSTAB = false;
            objGroupPermissionInfo.VIEWOFFERSTAB = false;
            objGroupPermissionInfo.VIEWTIERPOINTEARNINGSTAB = false;
            objGroupPermissionInfo.VIEWTIERHISTORYTAB = false;
            objGroupPermissionInfo.VIEWTRIPSTAB = false;
            objGroupPermissionInfo.VIEWPLAYEROPTINS = false;
            objGroupPermissionInfo.ADDPLAYEROPTINS = false;
            objGroupPermissionInfo.MANAGEMOBILEDEVICES = false;
            objGroupPermissionInfo.UPLOADPROPERTYIMAGE = false;
            objGroupPermissionInfo.MOB_UPLOADMOBILEIMAGES = false;
            objGroupPermissionInfo.PURGEEXCEPTIONVIEW = false;
            objGroupPermissionInfo.PURGEEXCEPTIONADD = false;
            objGroupPermissionInfo.PURGEEXCEPTIONDELETE = false;
            objGroupPermissionInfo.ARCHIVEPLAYER = false;
            objGroupPermissionInfo.DONOTARCHIVE = false;
            objGroupPermissionInfo.RECOVERARCHIVEDPLAYER = false;
            objGroupPermissionInfo.REWARDSRULELISTVIEW = false;
            objGroupPermissionInfo.REWARDSRULELISTADD = false;
            objGroupPermissionInfo.REWARDSRULELISTEDIT = false;
            objGroupPermissionInfo.REWARDSRULELISTINACTIVE = false;
            objGroupPermissionInfo.REWARDSRULELISTINDADD = false;
            objGroupPermissionInfo.REWARDSRULELISTINDREMOVE = false;
            objGroupPermissionInfo.VIEWCAMPAIGN = false;
            objGroupPermissionInfo.UPDATECAMPAIGN = false;
            objGroupPermissionInfo.VIEWCAMPAIGNSEGMENT = false;
            objGroupPermissionInfo.UPDATECAMPAIGNSEGMENT = false;
            objGroupPermissionInfo.VIEWSEGMENTPLAYER = false;
            objGroupPermissionInfo.UPDATESEGMENTPLAYER = false;
            objGroupPermissionInfo.VIEWOFFEREXCLUDEDTIMEPERIOD = false;
            objGroupPermissionInfo.UPDATEOFFEREXCLUDEDTIMEPERIOD = false;
            objGroupPermissionInfo.VIEWCAMPAIGNEXCLUDEDTIMEPERIOD = false;
            objGroupPermissionInfo.UPDATECAMPAIGNEXCLUDEDTIMEPERIOD = false;
            objGroupPermissionInfo.VIEWPENDINGEARN = false;
            objGroupPermissionInfo.PROCESSPENDINGEARN = false;
            objGroupPermissionInfo.VOIDPENDINGEARN = false;
            objGroupPermissionInfo.EDITCONTACTINFORMATION = false;
            objGroupPermissionInfo.VIEWALLTRIPHISTORYGRAPH = false;
            objGroupPermissionInfo.VIEWBUCKETVIEW = false;
            objGroupPermissionInfo.REISSUECARD = false;
            objGroupPermissionInfo.ADJUSTPROPERTYSELECT = false;

            objGroupPermissionInfo.COMPDATEMODIFYPRE = false;
            objGroupPermissionInfo.COMPDATEMODIFYPOST = false;
            objGroupPermissionInfo.DISCCOMPDATEMODIFYPRE = false;
            objGroupPermissionInfo.DISCCOMPDATEMODIFYPOST = false;
            objGroupPermissionInfo.MANAGECOMPACCTG = false;

            objGroupPermissionInfo.PREFERENCEVIEWALL = false;
            objGroupPermissionInfo.PREFERENCEVIEWDEFAULTPROP = false;
            objGroupPermissionInfo.PREFERENCEADDALL = false;
            objGroupPermissionInfo.PREFERENCEADDDEFAULT = false;
            objGroupPermissionInfo.PREFERENCEEDITALL = false;
            objGroupPermissionInfo.PREFERENCEEDITDEFAULT = false;
            objGroupPermissionInfo.PREFERENCEREPLYTOALL = false;
            objGroupPermissionInfo.PREFERENCEREPLYTODEFAULT = false;
            objGroupPermissionInfo.PREFERENCEDELETEOTHERALL = false;
            objGroupPermissionInfo.PREFERENCEDELETEOTHERDEFAULT = false;
            objGroupPermissionInfo.MANAGEPREFERENCES = false;
            objGroupPermissionInfo.MANAGEPLAYERINTERESTPREFERENCES = false;
            objGroupPermissionInfo.VIEWDISCRETIONARYCOMPTAB = false;

            objGroupPermissionInfo.VIEWCONTACTINFOTAB = false;
            objGroupPermissionInfo.VIEWCONTACTINFO = false;
            objGroupPermissionInfo.MANAGESOCIALTYPES = false;
            objGroupPermissionInfo.SHOWBUCKETAWARDS = false;

            objGroupPermissionInfo.DATADISPLAYVIEW = false;
            objGroupPermissionInfo.DATADISPLAYCUSTOMVIEW = false;
            objGroupPermissionInfo.GROUPSMANAGE = false;
            objGroupPermissionInfo.GROUPSVIEW = false;
            objGroupPermissionInfo.GROUPSEDIT = false;

            objGroupPermissionInfo.VIEWBCOBOOKINGTYPE = false;
            objGroupPermissionInfo.MANAGEBCOBOOKINGTYPE = false;

            objGroupPermissionInfo.CAMPAIGNAPPROVE = false;
            objGroupPermissionInfo.CAMPAIGNACTIVATE = false;
            objGroupPermissionInfo.CAMPAIGNSUSPEND = false;
            objGroupPermissionInfo.ECMGMTEDIT = false;
            objGroupPermissionInfo.ECMGMTVIEW = false;
            objGroupPermissionInfo.CAMPAIGNNOTAPPROVE = false;
            objGroupPermissionInfo.VIEWBCOPROGRAMTYPE = false;
            objGroupPermissionInfo.MANAGEBCOPROGRAMTYPE = false;
            objGroupPermissionInfo.VIEWBUCKETAWARDEXCLUDEDTIMEPERIOD = false;
            objGroupPermissionInfo.MANAGEBUCKETAWARDEXCLUDEDTIMEPERIOD = false;

            objGroupPermissionInfo.EBM_MASTEREVENTTABVIEW = false;
            objGroupPermissionInfo.EBM_MASTEREVENTTABEDIT = false;
            objGroupPermissionInfo.EBM_EVENTTYPETABEDIT = false;
            objGroupPermissionInfo.EBM_EVENTTYPETABVIEW = false;
            objGroupPermissionInfo.EBM_MASTEREVENTVIEW = false;
            objGroupPermissionInfo.EBM_MASTEREVENTEDIT = false;
            objGroupPermissionInfo.EBM_EVENTPHOTOSTABEDIT = false;
            objGroupPermissionInfo.EBM_EVENTPHOTOSTABVIEW = false;
            objGroupPermissionInfo.EBM_SCHEDULETABVIEW = false;
            objGroupPermissionInfo.EBM_EVENTSCHEDULEVIEW = false;
            objGroupPermissionInfo.EBM_EVENTSCHEDULEEDIT = false;
            objGroupPermissionInfo.EBM_EVENTSERIESEDIT = false;
            objGroupPermissionInfo.EBM_DELETEBLOCK = false;
            objGroupPermissionInfo.EBM_EVENTBLOCKEDIT = false;
            objGroupPermissionInfo.EBM_EVENTBLOCKVIEW = false;
            objGroupPermissionInfo.EBM_EVENTBLOCKOVERAGE = false;
            objGroupPermissionInfo.EVENTBLOCKEDIT_PATRONTICKETSTATUS = false;
            objGroupPermissionInfo.DAPOVERRIDE = false;
            objGroupPermissionInfo.MANAGEPLAYERPREFEERENCE = false;
            objGroupPermissionInfo.VIEWPLAYPLUS = false;
            objGroupPermissionInfo.REMOVEPLAYER = false;
            objGroupPermissionInfo.EDITCAMPAIGNSTATUS = false;
            objGroupPermissionInfo.MODIFYOFFERS = false;
            objGroupPermissionInfo.COPYREWARDSRULES = false;

            objGroupPermissionInfo.EDITCMSCREDITACCOUNT = false;

            objGroupPermissionInfo.REVENUECENTERVIEW = false;
            objGroupPermissionInfo.REVENUECENTEREDIT = false;
            objGroupPermissionInfo.REVENUECENTERGROUPVIEW = false;
            objGroupPermissionInfo.REVENUECENTERGROUPEDIT = false;
            objGroupPermissionInfo.REVENUECENTERGROUPMAPVIEW = false;
            objGroupPermissionInfo.REVENUECENTERGROUPMAPEDIT = false;

            objGroupPermissionInfo.VIEWCORPREWARD = false;
            objGroupPermissionInfo.MANAGECORPREWARD = false;
            objGroupPermissionInfo.ADJUSTCORPREWARDBALANCE = false;
            objGroupPermissionInfo.EDITEMAILNOTIFICATIONS = false;
            objGroupPermissionInfo.VIEWEMAILNOTIFICATIONS = false;
            objGroupPermissionInfo.MANAGEEMAILNOTIFICATIONS = false;

            objGroupPermissionInfo.VIEWPLAYERTRANSACTIONLOG = false;
            objGroupPermissionInfo.VIEWUSERTRANSACTIONLOG = false;

            objGroupPermissionInfo.ADDPROPDAP = false;
            objGroupPermissionInfo.DELETEPROPDAP = false;
            objGroupPermissionInfo.CONFIGUREPROPDAP = false;
            objGroupPermissionInfo.VIEWPROPDAP = false;
            objGroupPermissionInfo.DAPPROPOVERRIDE = false;
            objGroupPermissionInfo.RECONCILEPLAYERBALANCE = false;
            objGroupPermissionInfo.ALLOWPLAYERACCOUNTTYPEUPDATE = false;

            objGroupPermissionInfo.VIEWNETWORKSUBNETCONFIG = false;
            objGroupPermissionInfo.ADDNETWORKSUBNETCONFIG = false;
            objGroupPermissionInfo.DELETENETWORKSUBNETCONFIG = false;

            objGroupPermissionInfo.VIEWPERIODICAWARD = false;
            objGroupPermissionInfo.EDITPERIODICAWARD = false;

            objGroupPermissionInfo.VIEWPOINTMULTIPLIER = false;
            objGroupPermissionInfo.REPROCESSPOINTMULTIPLIER = false;
            objGroupPermissionInfo.VIEWMANAGEASSETGROUP = false;
            objGroupPermissionInfo.POINTMULTIPLIERACTIVE = false;
            objGroupPermissionInfo.POINTMULTIPLIERINACTIVE = false;
            objGroupPermissionInfo.POINTMULTIPLIERINAWAITINGAPPROVAL = false;
            objGroupPermissionInfo.POINTMULTIPLIERINDEVELOPMENT = false;

            objGroupPermissionInfo.PP_VIEWPAYPLUSTAB = false;
            objGroupPermissionInfo.PP_EDITCONFIGURATION = false;
            objGroupPermissionInfo.PP_VIEWPAYPLUSTAB = false;
            objGroupPermissionInfo.PP_VIEWLOGS = false;
            objGroupPermissionInfo.PP_VIEWPAYPLUSFLAG = false;
            objGroupPermissionInfo.VPR_VIEWVOIDPLAYERRATING = false;
            objGroupPermissionInfo.VPR_ADDVOIDPLAYERRATING = false;

            //Custom Content
            objGroupPermissionInfo.VIEW_CUSTOMCONTENT1 = false;
            objGroupPermissionInfo.VIEW_CUSTOMCONTENT2 = false;
            objGroupPermissionInfo.VIEW_CUSTOMCONTENT3 = false;
            objGroupPermissionInfo.VIEW_CUSTOMCONTENT4 = false;
            objGroupPermissionInfo.VIEW_CUSTOMCONTENT5 = false;
            objGroupPermissionInfo.VIEW_CUSTOMCONTENT6 = false;

            //Rain Maker
            objGroupPermissionInfo.RAINMAKER_UPDATEPROPERTY = false;
            objGroupPermissionInfo.RAINMAKER_UPDATEPROPERTYGROUP = false;
            objGroupPermissionInfo.RAINMAKER_VIEWPROPERTY = false;
            objGroupPermissionInfo.RAINMAKER_VIEWPROPERTYGROUP = false;

            //Exclusion Plan
            objGroupPermissionInfo.EXCLUSIONPLANADDPLAYER = false;
            objGroupPermissionInfo.EXCLUSIONPLANREMOVEPLAYER = false;

            //Balance permission
            objGroupPermissionInfo.VIEWTIERPOINTS = false;
            objGroupPermissionInfo.VIEWCOMPS = false;
            objGroupPermissionInfo.VIEWCASHBACKPOINTS = false;

            //Achiever Redeem
            objGroupPermissionInfo.UNIVERSALACHIEVERREDEEM = false;
            objGroupPermissionInfo.VIEWPROMOTIONANALYSIS = false;
            objGroupPermissionInfo.EXPORTPLAYERSTATS = false;

            //AccountType
            objGroupPermissionInfo.VIEWPLAYERACCOUNTTYPE = false;

            //Report Configuration
            objGroupPermissionInfo.VIEWREPORTCONFIGURATION = false;
            objGroupPermissionInfo.EDITREPORTCONFIGURATION = false;


            //PBT Configuration
            objGroupPermissionInfo.REPORTPROMOTRANSAUDITLOG = false;
            objGroupPermissionInfo.VIEWPROMOBALANCES = false;
            objGroupPermissionInfo.SC_VIEWPROMOBALANCES = false;
            objGroupPermissionInfo.EDITADJEXPIRATION = false;
            objGroupPermissionInfo.PROMOADJLOCAL = false;
            objGroupPermissionInfo.UNFREEZEACCOUNT = false;
            objGroupPermissionInfo.SC_UNFREEZEACCOUNT = false;

            objGroupPermissionInfo.ADJUSTREWARDMATRIX = false;
            objGroupPermissionInfo.VIEWCONTACTINFORMATION = false;
            objGroupPermissionInfo.INACTIVEACCOUNTAUTH = false;

            //Manage Exclusion 
            objGroupPermissionInfo.ADDPROPEXCLUSIONPLAYER = false;
            objGroupPermissionInfo.DELETEPROPEXCLUSIONPLAYER = false;

            objGroupPermissionInfo.BUCKETAWARDSTABDISPLAYEXPORT = false;
            objGroupPermissionInfo.ALLOWBASERULEOPTION = false;
            objGroupPermissionInfo.VIEWKIOSKPROMOTIONSTAB = false;
            objGroupPermissionInfo.EDITOTHERPROMOEXPIRATION = false;

            // View SubBucket on DashBoard
            objGroupPermissionInfo.VIEWCOMPSSUBBUCKET = false;
            objGroupPermissionInfo.VIEWCASHBACKPOINTSSUBBUCKET = false;

            // Display Eleven Digit Universal Player Id
            objGroupPermissionInfo.DISPLAYELEVENDIGIT = false;

            //Managed Restricted Permission
            objGroupPermissionInfo.VIEWRESTRICTEDPERMISSIONS = false;
            objGroupPermissionInfo.SAVERESTRICTEDPERMISSIONS = false;

            // Show/hide subbucket dropdown on Adjust Balance page
            objGroupPermissionInfo.ADJUSTSUBBUCKETBALANCES = false;
            objGroupPermissionInfo.SC_VIEWHOTELRESERVATION = false;

            //Permisson for assigning primary host to player 
            objGroupPermissionInfo.ASSIGNPRIMARYHOST = false;
            objGroupPermissionInfo.ASSIGNPRIMARYHOSTBULK = false;
            objGroupPermissionInfo.SC_ASSIGNPRIMARYHOST = false;

            //Permission for Add/Reset Pin
            objGroupPermissionInfo.SC_PINADD = false;
            objGroupPermissionInfo.SC_PINRESET = false;

            //Profitability Permissions
            objGroupPermissionInfo.CONFIGUREPROFITABILITY = false;
            objGroupPermissionInfo.VIEWPROFITABILITYTAB = false;
            objGroupPermissionInfo.SC_VIEWPROFITABILITYTAB = false;

            //Configurable Exclusion
            objGroupPermissionInfo.CONFIGURABLEEXCLUSIONVIEW = false;
            objGroupPermissionInfo.CONFIGURABLEEXCLUSIONADDEDIT = false;
            objGroupPermissionInfo.VIEWCONFIGUREDEXCLUSIONPLAYER = false;
            objGroupPermissionInfo.REMOVECONFIGUREDEXCLUSIONPLAYER = false;
            objGroupPermissionInfo.ADDCONFIGUREDEXCLUSIONPLAYER = false;
            objGroupPermissionInfo.MASSADDCONFIGUREDEXCLUSIONPLAYER = false;
            objGroupPermissionInfo.MASSREMOVECONFIGUREDEXCLUSIONPLAYER = false;
            objGroupPermissionInfo.EXCLUSIONMODIFYDATES = false;

            objGroupPermissionInfo.VIEWPLAYERBUCKETTRANSACTION = false;
            objGroupPermissionInfo.VIEWEDITPAYMENTMAPPING = false;

            //Permission for Player Earning Tab
            objGroupPermissionInfo.VIEWPLAYERBUCKETEARNING = false;

            objGroupPermissionInfo.MASSRECOVERARCHIVEDACCOUNTS = false;

            // Permission for Private Offer
            objGroupPermissionInfo.VIEWASSIGNPLAYERPRIVATEOFFER = false;

            objGroupPermissionInfo.VIEWASSIGNPRIVATEAWARD = false;
            objGroupPermissionInfo.DELETEPRIVATEOFFER = false;
            objGroupPermissionInfo.DELETEPLAYERPRIVATEOFFER = false;
            objGroupPermissionInfo.MANAGEPRIVATEOFFER = false;
            objGroupPermissionInfo.VOIDPRIVATEAWARD = false;
            objGroupPermissionInfo.VOIDPRIVATEAWARDBATCHUPLOAD = false;

            objGroupPermissionInfo.VIEWTRIPSUMMARY = false;
            objGroupPermissionInfo.REDEEMPLAYERPRIVATEOFFER = false;
            objGroupPermissionInfo.RESERVEPLAYERPRIVATEOFFER = false;

            objGroupPermissionInfo.GROUPMANAGEMENT = false;
            objGroupPermissionInfo.VIEWPLAYERGROUPSTAB = false;
            objGroupPermissionInfo.ISSUECASHLESSCOMP = false;
            objGroupPermissionInfo.DEACTIVATEGROUP = false;
            objGroupPermissionInfo.ADDPLAYERTOGROUP = false;
            objGroupPermissionInfo.DELETEPLAYERGROUP = false;
            objGroupPermissionInfo.MANAGEADGROUPS = false;
            objGroupPermissionInfo.VIEW_CUSTOMBUTTONCONFIGURATION = false;
            objGroupPermissionInfo.VIEWMENU = false;
            objGroupPermissionInfo.CONFIGURECOMPEXPIRATION = false;
            objGroupPermissionInfo.MANAGEFUNCTIONAUTHORIZATION = false;
            objGroupPermissionInfo.VIEWPERMISSIONS = false;
            objGroupPermissionInfo.MANAGEAUTHORIZEDNETWORKS = false;
            objGroupPermissionInfo.MANAGETRANSACTIONDETAIL = false;
            objGroupPermissionInfo.VIEWSOFTWAREVERSIONS = false;
            objGroupPermissionInfo.VIEWALERTS = false;
            objGroupPermissionInfo.CONFIGUREENROLLMENT = false;
            objGroupPermissionInfo.VIEWREPORTS = false;
            objGroupPermissionInfo.ADJUSTBUCKETBALANCE = false;
            objGroupPermissionInfo.ADJUSTPLAYERTIER = false;
            objGroupPermissionInfo.BALANCEEXPIRATIONFLAG = false;
            objGroupPermissionInfo.VIEWBALANCES = false;
            objGroupPermissionInfo.ENROLLNEWPLAYER = false;
            objGroupPermissionInfo.EDITPATRONDATA = false;
            objGroupPermissionInfo.MANAGEPLAYERPREFERENCE = false;
            objGroupPermissionInfo.PLAYERINFOSYNC = false;
            objGroupPermissionInfo.VIEWPROPPLAY = false;
            objGroupPermissionInfo.PUSHPLAYERENROLLMT = false;
            objGroupPermissionInfo.AWA_EVENTPRIZEREDEMPTION = false;
            objGroupPermissionInfo.VIEWTIERHISTORY = false;
            objGroupPermissionInfo.VIEWBUCKET = false;
            objGroupPermissionInfo.VIEWSERVICEMONITOR = false;
            objGroupPermissionInfo.VIEWHEALTHMONITOR = false;
            objGroupPermissionInfo.VIEWVARIABLEDETAILS = false;
            objGroupPermissionInfo.VIEWPROPCONFIG = false;
            objGroupPermissionInfo.VIEWCCONFIGURATIONPROPERTY = false;
            objGroupPermissionInfo.MANAGEDOORMAN = false;
            objGroupPermissionInfo.EDITBASEREINVESTMENT = false;
            objGroupPermissionInfo.EVENTBLOCKMANAGEMENT = false;
            objGroupPermissionInfo.MANAGEDISCRETIONARYCOMP = false;
            objGroupPermissionInfo.MANAGECOUNTDOWN = false;
            objGroupPermissionInfo.MANAGEACTIVEOFFERS = false;
            objGroupPermissionInfo.MANAGECAMPAIGN = false;
            objGroupPermissionInfo.UPDATEOFFERSTATUS = false;
            objGroupPermissionInfo.CONFIGURETIEREXPIRATION = false;
            objGroupPermissionInfo.RAINMAKERPROPERTYCONFIGURATIONMENU = false;
            objGroupPermissionInfo.BALANCEEXPIRATIONBULKFLAG = false;
            objGroupPermissionInfo.TRANSACTIONARCHIVECONFIGURATION = false;
        }
        #endregion

        #region functionsforcomments
        /// <summary>
        /// Gets the function permissionswith password comments.
        /// </summary>
        /// <param name="adgroups">The adgroups.</param>
        /// <returns></returns>
        public DataSet GetFunctionPermissionswithPwdComments(string adgroups)
        {
            DataSet dspermissions = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_FunctionGroups_Authorisation");

            db.AddInParameter(dbCommand, "@UserGroupList", DbType.String, adgroups);


            try
            {
                dspermissions = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetFunctionPermissionswithPwdComments", "GroupPermissionDAL", ex.Message);
            }
            return dspermissions;
        }
        #endregion

    }
}