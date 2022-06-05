using System;
using System.Data;
using System.Web.UI;
using BUSINESS;
using ATI.Loyalty.WebApp.Business;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.WebApp.Entity;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.BUSINESS;
using Entity;
using ATI.Loyalty.Common.Shared;
using System.Reflection;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardPromotions : BasePage
    {
        #region Variable Declaration
        DashBoardPromotionsManager objPromotions = new DashBoardPromotionsManager();
        long playerId = 0;
        long SessionId = 0;
        string UniversalPlayerID = "";
        GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
        GroupPermissionInfo _objGroupPermission;
        public DataRow Promotions { get; set; }
        IExclusionManager _exclusionManager;
        LogDAL _logger = new LogDAL();
        OverrideDAL dal = new OverrideDAL();
        UC_X_OverrideType one;
        long _propertyId = 0;
        #endregion
        
        #region PageLoad
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            if (Session["DefaultProp"] != null)
            {
                _propertyId = Convert.ToInt64(Session["DefaultProp"]);
            }
            if (Session["PlayerId"] != null)
            {
                playerId = Convert.ToInt64(Session["PlayerId"].ToString());
                UniversalPlayerID = Session["str_UniversalPlayerID"].ToString();

                lblMessage.Text = "";
                hdnmessage.Value = "";
                int _intplayerID = Convert.ToInt32(Session["PlayerId"]);

                
                if (!Page.IsPostBack)
                {
                    wdgOverride.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    string _GroupList = string.Empty;
                    if (Session["ADGroupList"] != null)
                    {
                        _GroupList = Convert.ToString(Session["ADGroupList"]);
                    }

                    if (Session["AwardedEnries"] != null)
                    {
                        txtAdjustAwarded.Text = Convert.ToString(Session["AdjustAwarded"]);
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "AdjustAwarded", "doTimerAdjustentries();",
                                                            true);
                    }
                    else
                    {
                        objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(_GroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));

                        //pnlAddButton.Visible = objGroupPermissionInfo.VIEWALLPromotionsS;
                        //btnAddToPromotions.Visible = objGroupPermissionInfo.ADDPLAYERTOPromotions;
                        BindHurdle();
                        BindReason();

                        btnActivateRemaining.Visible = objGroupPermissionInfo.ACTIVATEENTRIES;
                        btnAdjustActivated.Visible = objGroupPermissionInfo.ADJUSTENTRIES;
                        btnAdjustAwarded.Visible = objGroupPermissionInfo.ADJUSTENTRIES;
                        btnQualifyPlayer.Visible = objGroupPermissionInfo.QUALIFYAWARD;
                        pnlAddButton.Visible = objGroupPermissionInfo.VIEWINVITED;
                        btnAddPlayerToPromotion.Visible = objGroupPermissionInfo.ADDINVITED;
                        btnAddPlayerToPromoEvent.Visible = objGroupPermissionInfo.ADDINVITED;
                        DisplayPromotions();
                    }
                    lblMessage.Text = string.Empty;
                    lblprizeError.Text = string.Empty;                    
                }
            }
            btnRedeem.Enabled = false;
            FillDetail();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
        }
        #endregion

        #region Binding
        private void BindReason()
        {
            try
            {
                DataSet ds = objPromotions.GetDDLReason();
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    ddlReason.DataSource = ds;
                    ddlReason.DataTextField = "Reason";
                    ddlReason.DataValueField = "ID";
                    ddlReason.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindReason", "DashBoardOffer", ex.Message);
            }
        }
        private void BindHurdle()
        {
            try
            {
                DataSet ds = objPromotions.GetDDLHurdle();
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    ddlHurdleType.DataSource = ds;
                    ddlHurdleType.DataTextField = "CriteriaName";
                    ddlHurdleType.DataValueField = "CriteriaID";
                    ddlHurdleType.DataBind();
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindReason", "DashBoardOffer", ex.Message);
            }
        }
        private void FillDetail()
        {
            DataTable dt = objPromotions.EmptyTable();
            //PlayerPromotions = dt.Rows[0];
            Promotions = dt.Rows[0];
        }
        private void BindPlayerPromotions()
        {
            try
            {
                DataSet ds = objPromotions.GetPromotions(UniversalPlayerID);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    wdgPlayerPromotions.ClearDataSource();
                    wdgPlayerPromotions.DataSource = ds;
                    wdgPlayerPromotions.DataBind();
                }
                else
                {
                    wdgPlayerPromotions.ClearDataSource();
                    wdgPlayerPromotions.DataSource = null;
                    wdgPlayerPromotions.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindPlayerPromotions", "DashBoardPromotions", ex.Message);
            }
        }
        private void BindAchiverPromoEvent()
        {
            try
            {
                DataSet ds = objPromotions.acv_GetPromoEvent(Convert.ToInt64(hidPromotionID.Value), UniversalPlayerID);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    wdgAchieverPromoEvent.ClearDataSource();
                    wdgAchieverPromoEvent.DataSource = ds;
                    wdgAchieverPromoEvent.DataBind();
                }
                else
                {
                    wdgAchieverPromoEvent.ClearDataSource();
                    wdgAchieverPromoEvent.DataSource = null;
                    wdgAchieverPromoEvent.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindAchiverPromoEvent", "DashBoardPromotions", ex.Message);
            }
        }
        private void BindListAchiverPromoEvent()
        {
            try
            {
                DataSet ds = objPromotions.GetListedBasedPromoEvents(playerId, Convert.ToInt64(hidListPromotionID.Value));
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    wdgListBasedPromoEvents.ClearDataSource();
                    wdgListBasedPromoEvents.DataSource = ds;
                    wdgListBasedPromoEvents.DataBind();
                }
                else
                {
                    wdgListBasedPromoEvents.ClearDataSource();
                    wdgListBasedPromoEvents.DataSource = null;
                    wdgListBasedPromoEvents.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindListAchiverPromoEvent", "DashBoardPromotions", ex.Message);
            }
        }
        private void BindPickXPromoEvent()
        {
            try
            {
                DataSet ds = objPromotions.pr_GetPromoEvent(Convert.ToInt64(hidPromotionID.Value), Convert.ToString(Session["str_UniversalPlayerID"]));
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    wdgPickXPromoEvent.ClearDataSource();
                    wdgPickXPromoEvent.DataSource = ds;
                    wdgPickXPromoEvent.DataBind();
                }
                else
                {
                    wdgPickXPromoEvent.ClearDataSource();
                    wdgPickXPromoEvent.DataSource = null;
                    wdgPickXPromoEvent.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindPickXPromoEvent", "DashBoardPromotions", ex.Message);
            }
        }
        private void BindPickXEntries()
        {
            try
            {
                if (hidPrPromoEventID.Value == "" && Session["PromoEventID"] != null) hidPrPromoEventID.Value = Convert.ToString(Session["PromoEventID"]);
                DataSet ds = objPromotions.pr_GetPromoEventEntries(Convert.ToInt64(hidPrPromoEventID.Value), playerId);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    Promotions = ds.Tables[0].Rows[0];
                    hdnAcivatedEntries.Value = Promotions[3].ToString();
                    hdnRemainingEnries.Value = Promotions[4].ToString();
                }
                else
                {
                    FillDetail();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindPickXEntries", "DashBoardPromotions", ex.Message);
            }
        }
        private void BindAchiverPromoEventPrize()
        {
            try
            {
                DataSet ds = objPromotions.acv_GetPromoEventPrizes(Convert.ToInt64(hidAcvPromoEventID.Value), playerId);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    wdgAchieverPromoEventPrize.ClearDataSource();
                    wdgAchieverPromoEventPrize.DataSource = ds;
                    wdgAchieverPromoEventPrize.DataBind();
                }
                else
                {
                    wdgAchieverPromoEventPrize.ClearDataSource();
                    wdgAchieverPromoEventPrize.DataSource = null;
                    wdgAchieverPromoEventPrize.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindAchiverPromoEventPrize", "DashBoardPromotions", ex.Message);
            }
        }
        private void BindPrizeCriteria()
        {
            try
            {
                DataSet ds = objPromotions.acv_GetPrizeCriteria(Convert.ToInt64(hidAcvPromoEventPrizeID.Value), playerId);
                //if (ds != null && ds.Tables[0].Rows.Count > 0)
                //{
                wdgPrizeCriteria.ClearDataSource();
                wdgPrizeCriteria.DataSource = ds;
                wdgPrizeCriteria.DataBind();
                btnQualifyPlayer.Visible = true;
                //}
                //else
                //{
                //    wdgPrizeCriteria.ClearDataSource();
                //    wdgPrizeCriteria.DataSource = null;
                //    wdgPrizeCriteria.DataBind();
                //    btnQualifyPlayer.Visible = false;
                //}
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindPrizeCriteria", "DashBoardPromotions", ex.Message);
            }
        }
        private void BindListBasedPromotions(long playerId)
        {
            try
            {
                DataSet ds = objPromotions.GetListBasedPromotions(playerId);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    wdgListBasedPromotions.ClearDataSource();
                    wdgListBasedPromotions.DataSource = ds;
                    wdgListBasedPromotions.DataBind();
                }
                else
                {
                    wdgListBasedPromotions.ClearDataSource();
                    //wdgPromotions.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindListBasedPromotions", "DashBoardPromotions", ex.Message);
            }
        }

        #endregion

        #region Display
        private void DisplayListBasedPromotions()
        {
            BindListBasedPromotions(playerId);
            pnlPlayerPromotions.Visible = false;
            pnlAchieverPromo.Visible = false;
            pnlPickXPromo.Visible = false;
            pnlPromotions.Visible = true;
            pnlListedBasedPromotions.Visible = true;
            pnlListedBasedPromoEvents.Visible = false;
        }
        private void DisplayListAchieverPromoEvent()
        {
            BindListAchiverPromoEvent();
            pnlListedBasedPromoEvents.Visible = true;
            pnlListedBasedPromotions.Visible = false;
        }
        private void DisplayAchieverPromoEvent()
        {
            BindAchiverPromoEvent();
            pnlPlayerPromotions.Visible = false;
            pnlAchieverPromo.Visible = true;
            pnlPickXPromo.Visible = false;
            pnlPromotions.Visible = false;
            pnlAchieverPromoEvent.Visible = true;
            pnlAchieverPromoEventPrize.Visible = false;
            pnlPrizeCriteria.Visible = false;
            pnlLinkEvent.Visible = false;
            pnlLinkEventPrize.Visible = false;
        }
        private void DisplayPickXPromoEvent()
        {
            BindPickXPromoEvent();
            pnlPlayerPromotions.Visible = false;
            pnlAchieverPromo.Visible = false;
            pnlPickXPromo.Visible = true;
            pnlPromotions.Visible = false;
            pnlPickXPromoEvent.Visible = true;
            pnlPickXEntries.Visible = false;
            pnlPrLinkEvent.Visible = false;
            txtAdjustActivated.Text = "";
            txtAdjustAwarded.Text = "";
        }
        private void DisplayAchieverPromoEventPrize()
        {
            BindAchiverPromoEventPrize();
            pnlAchieverPromoEvent.Visible = false;
            pnlAchieverPromoEventPrize.Visible = true;
            pnlPrizeCriteria.Visible = false;
            pnlLinkEvent.Visible = true;
            pnlLinkEventPrize.Visible = false;
        }
        private void DisplayPickXPromoEventEntries()
        {
            BindPickXEntries();
            pnlAddButton.Visible = false;
            pnlPlayerPromotions.Visible = false;
            btnAddPlayerToPromotion.Visible = false;
            btnAddPlayerToPromoEvent.Visible = false;
            pnlPickXPromoEvent.Visible = false;
            pnlPickXEntries.Visible = true;
            pnlPrLinkEvent.Visible = true;
            txtAdjustActivated.Text = "";
            txtAdjustAwarded.Text = "";
        }
        private void DisplayPrizeCriteria()
        {
            BindPrizeCriteria();
            pnlAchieverPromoEvent.Visible = false;
            pnlAchieverPromoEventPrize.Visible = false;
            pnlPrizeCriteria.Visible = true;
            pnlLinkEventPrize.Visible = true;
        }
        private void DisplayPromotions()
        {
            DisplayPlayerInfo();
            BindPlayerPromotions();
            pnlPlayerPromotions.Visible = true;
            pnlAchieverPromo.Visible = false;
            pnlPickXPromo.Visible = false;
            pnlPromotions.Visible = false;
        }
        private void DisplayPlayerInfo()
        {
            string str_UniversalPlayerID = Convert.ToString(Session["str_UniversalPlayerID"]);
            lblUniversalPlayerID.Text = str_UniversalPlayerID;
            List<PlayerInfo> lstPlayerInfo = PlayerDAL.getPlayerInfo(str_UniversalPlayerID.Trim());
            if (lstPlayerInfo.Count > 0)
            {
                lblPlayerName.Text = Convert.ToString(lstPlayerInfo[0].MIDDLENAME);
                hidPlayerName.Value = Convert.ToString(lstPlayerInfo[0].MIDDLENAME);
            }
            else
            {
                lblPlayerName.Text = "";
                hidPlayerName.Value = "";
            }
        }
        private void DisplayAuthorization()
        {
            one = dal.GetUC_X_OverrideTypeList((long)OverRideType.AddPlayerToPromotionList)[0];
            if (one.ShowPassword || one.ShowComment || one.ShowReason)
            {
                ValidatePasswordPanel.Visible = one.ShowPassword;
                ValidateReasonPanel.Visible = one.ShowReason;
                ValidateCommentPanel.Visible = one.ShowComment;
                PasswordRequired.Visible = one.RequirePassword;
                ReasonRequired.Visible = one.RequireReason;
                CommentRequired.Visible = one.RequireComment;

                TxtAuthComment.Text = "";
                TxtAuthorisationPwd.Text = "";
                lblError.Text = "";
                pnlPopupPlayerInfo.Visible = false;
                pnlPopupValidation.Visible = true;
                wdwAddPromotions.Header.CaptionText = "Validation";
            }
            else
            {
                pnlPopupPlayerInfo.Visible = false;
                DoAdderPromotionsToPlayer();
            }


        }
        private void DisplayAddPlayerPopup()
        {
            wdwAddPromotions.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            wdwAddPromotions.Header.CaptionText = string.Format("Invitation List Detail for {0} - {1}", lblPlayerName.Text, lblUniversalPlayerID.Text);
            txtPlayerID.Text = UniversalPlayerID;
            rbWhiteList.SelectedValue = "0";
            txtPrizeCode.Text = "";
            txtHurdleValue.Text = "";
            txtBarcodeValue.Text = "";
            ddlHurdleType.SelectedIndex = -1;
            pnlPopupPlayerInfo.Visible = true;
            pnlPopupMessage.Visible = false;
            pnlPopupValidation.Visible = false;
        }
        #endregion

        #region BtnClick
        #region Player Promotions Page
        /// <summary>
        /// Handles the Click event of the btnAdd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnAdd_Click(object sender, ImageClickEventArgs e)
        {
            bool deceased = false, mergeVictim = false, temp = false;
            PlayerManager playerManager = new PlayerManager();
            MergeAccountInquiryManager mergeAccountInquiryManager = new MergeAccountInquiryManager();
            PlayerRestriction playerRestriction = PlayerRestriction(playerId, _propertyId, Restrictions.AddPromotion, _objGroupPermission.DAPOVERRIDE);
            deceased = playerManager.PlayerDeceased(playerId);
            mergeVictim = mergeAccountInquiryManager.IsPlayerMergeVictim(playerId);
            temp = playerManager.IsTempPlayer(playerId);

            if (playerRestriction.IsRestricted || deceased || mergeVictim || temp)
            {
                ShowInactivePlayerModal(playerRestriction, mergeVictim, deceased || temp, GlobalConstants.PROMOTIONS_HEADER);
            }
            else
            {
                DisplayListBasedPromotions();
            }
        }
        protected void btnViewPlayerPromotions_Click(object sender, EventArgs e)
        {
            if (wdgPlayerPromotions.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgPlayerPromotions.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;
                hidPromotionID.Value = onekey[0].ToString();
                hidPromoTypeID.Value = onekey[1].ToString();
                hidPrintOrVirtual.Value = onekey[2].ToString();
                btnAcvBacktoPromotion.Text = one.Items[0].Text;
                btnPrBacktoPromotion.Text = one.Items[0].Text;
                if (hidPromoTypeID.Value == "5")
                {
                    DisplayAchieverPromoEvent();
                }
                else
                {
                    DisplayPickXPromoEvent();
                }
            }
        }
        #endregion

        #region Achiever Promotion Event Page
        protected void btnAcvBacktoPromotion_Click(object sender, EventArgs e)
        {
            DisplayPromotions();
        }
        protected void btnViewAcvPromoEvent_Click(object sender, EventArgs e)
        {
            if (wdgAchieverPromoEvent.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgAchieverPromoEvent.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;
                hidAcvPromoEventID.Value = onekey[0].ToString();
                btnAcvBacktoPromoEvent.Text = one.Items[0].Text;
                DisplayAchieverPromoEventPrize();
            }
        }
        #endregion

        #region Achiever Promotion Event Prize Page
        protected void btnAcvBacktoPromoEvent_Click(object sender, EventArgs e)
        {
            DisplayAchieverPromoEvent();
        }
        protected void btnViewAcvPromoEventPrize_Click(object sender, EventArgs e)
        {
            try
            {
                ClearControl();
                if (wdgAchieverPromoEventPrize.Behaviors.Selection.SelectedRows.Count > 0)
                {
                    GridRecord one = wdgAchieverPromoEventPrize.Behaviors.Selection.SelectedRows[0];
                    var onekey = one.DataKey;
                    hidAcvPromoEventPrizeID.Value = onekey[0].ToString();
                    btnAcvBacktoPromoEventPrize.Text = one.Items[0].Text;
                    DataSet returnValue = objPromotions.acv_VerifyPlayerForAwardRedeem(UniversalPlayerID, Convert.ToInt64(hidAcvPromoEventPrizeID.Value));
                    string responseMessage = string.Empty;
                    if (returnValue.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow item in returnValue.Tables[0].Rows)
                        {
                            responseMessage = responseMessage + "\n" + (string)item["VioletingRules"];
                        }
                        hdnmessage.Value = responseMessage;
                        ScriptManager.RegisterStartupScript(Page, GetType(), "NOTIFICATION", "PumaMessage('" + "Maximum limit exceeds." + "', 'NOTIFICATION');", true);
                    }
                    else
                    {
                        DisplayPrizeCriteria();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnViewAcvPromoEventPrize_Click", "DashBoardPromotions.aspx.cs", ex.Message);
            }
        }
        #endregion

        #region Achiever Promotion Event Prize Criteria Page
        protected void btnAcvBacktoPromoEventPrize_Click(object sender, EventArgs e)
        {
            DisplayAchieverPromoEventPrize();
        }
        protected void btnQualifyPlayer_Click(object sender, EventArgs e)
        {
            //if (wdgPrizeCriteria.Behaviors.Selection.SelectedRows.Count > 0)
            //{
            //    GridRecord one = wdgPrizeCriteria.Behaviors.Selection.SelectedRows[0];
            //    var onekey = one.DataKey;
            //long id = Convert.ToInt64(onekey[0].ToString());
            long id = Convert.ToInt64(hidAcvPromoEventPrizeID.Value); //Pass PromoEventPrizeID in place of PrizeCriteriaXrefID
            if (objPromotions.acv_QualifyPlayerForAward(playerId, id))
                DisplayAchieverPromoEventPrize();
            //DisplayPrizeCriteria();
            //}
        }
        #endregion

        #region PickX Promotion Event Page
        protected void btnPrBacktoPromotion_Click(object sender, EventArgs e)
        {
            DisplayPromotions();
        }
        protected void btnViewPrPromoEvent_Click(object sender, EventArgs e)
        {
            if (wdgPickXPromoEvent.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgPickXPromoEvent.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;
                if (onekey[1].ToString() == "1") // Only Next Event can goto next page
                {
                    hidPrPromoEventID.Value = onekey[0].ToString();
                    btnPrBacktoPromoEvent.Text = one.Items[0].Text;
                    DisplayPickXPromoEventEntries();

                    DataSet ds = objPromotions.pr_GetPromoEventPreventActivation(Convert.ToInt64(hidPrPromoEventID.Value));
                    if (ds != null && ds.Tables[0].Rows.Count > 0)
                    {
                        var PreventDateTime = ds.Tables[0].Rows[0][0];
                        DateTime startDateTime = Convert.ToDateTime(PreventDateTime);

                        if (DateTime.Now > startDateTime)
                            btnActivateRemaining.Enabled = false;
                        else
                            btnActivateRemaining.Enabled = true;
                    }
                    bool _IsMergeVictim = false;
                    MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                    _IsMergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(playerId);
                    if (_IsMergeVictim == true)   
                    {
                        btnAdjustAwarded.Enabled = false;
                        btnAdjustActivated.Enabled = false;
                    }               
                      
                    else
                    {
                        btnAdjustAwarded.Enabled = true;
                        btnAdjustActivated.Enabled = true;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, GetType(), "View Player Event", "PumaMessage('" + "Event is not available to display." + "', 'BROWSE PLAYER EVENT');", true);
                }
            }
        }
        #endregion

        #region PickX Promotion Event Entries Page
        protected void btnPrBacktoPromoEvent_Click(object sender, EventArgs e)
        {
            DisplayPickXPromoEvent();
        }
        protected void btnConfirm_OnClick(object sender, EventArgs e)
        {
            var imgBtn = sender as Button;
            if (imgBtn != null)
            {
                switch (imgBtn.ID)
                {
                    case "btnAdjustAwarded":
                        hidBtnValues.Value = "Awarded";
                        lblconfirmText.Text = "Are you sure you want to Adjust Awarded Entries for " + Convert.ToString(hidPlayerName.Value);
                        break;
                    case "btnAdjustActivated":
                        hidBtnValues.Value = "Activated";
                        lblconfirmText.Text = "Are you sure you want to Adjust Activated Entries for " + Convert.ToString(hidPlayerName.Value);
                        break;
                    case "btnActivateRemaining":
                        hidBtnValues.Value = "Remaining";
                        lblconfirmText.Text = "Are you sure you want to Activate Remaining Entries for " + Convert.ToString(hidPlayerName.Value);
                        break;
                }
            }
            wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }
        protected void btnNo_OnClick(object sender, EventArgs e)
        {
            wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            lblconfirmText.Text = string.Empty;
            DisplayPickXPromoEventEntries();
        }
        protected void btnAdjust_OnClick(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;
            string groupList = string.Empty;
            wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            if (Session["ADGroupList"] != null)
            {
                groupList = Convert.ToString(Session["ADGroupList"]);
            }

            decimal maxLimit = ADGroupEntryAdjustmentLimitsDAL.GetAdjustmentsLimits(groupList);

            DataSet ds = objPromotions.pr_GetPromoEventEntries(Convert.ToInt64(hidPrPromoEventID.Value), playerId);
            DataRow promotions = null;
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                promotions = ds.Tables[0].Rows[0];
            }
            if (hidBtnValues.Value != "")
            {
                if (hidBtnValues.Value == "Awarded")
                {

                    if (promotions != null && ((Convert.ToDecimal(txtAdjustAwarded.Text) > maxLimit) ||
                                               (Convert.ToDecimal(promotions[1]) + Convert.ToDecimal(txtAdjustAwarded.Text) < 0) ||
                                               (Convert.ToDecimal(promotions[2]) + Convert.ToDecimal(txtAdjustAwarded.Text) < 0) ||
                                               (Convert.ToDecimal(promotions[4]) + Convert.ToDecimal(txtAdjustAwarded.Text) < 0)))
                    {
                        string msg = (Convert.ToDecimal(txtAdjustAwarded.Text) > maxLimit) ? "This adjustment amount exceeds your limit." : "This adjustment amount is less than Entries Awarded, Total Entries and Entries Activated.";
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Adjust Awarded Entries", "PumaMessage('" + msg + "', 'ADJUST AWARDED ENTRIES');", true);
                        DisplayPickXPromoEventEntries();
                    }
                    else
                    {
                        // Check Override
                        Session["AdjustCommand"] = "Awarded";
                        ucOverride1.OverrideTypeID = (long)OverRideType.AdjustAwarded;
                        if (ucOverride1.ShowUI)
                            wdgOverride.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

                    }
                }

                if (hidBtnValues.Value == "Activated")
                {

                    if (promotions != null && ((Convert.ToDecimal(txtAdjustActivated.Text) > maxLimit) ||
                                               (Convert.ToDecimal(txtAdjustActivated.Text) < 0)))
                    {
                        string msg = (Convert.ToDecimal(txtAdjustActivated.Text) > maxLimit)
                            ? "This adjustment amount exceeds your limit."
                            : "This adjustment amount is less than Zero.";

                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Adjust Activated Entries",
                            "PumaMessage('" + msg + "', 'ADJUST ACTIVATED ENTRIES');", true);
                        DisplayPickXPromoEventEntries();
                    }
                    else
                    {
                        // Check Override
                        Session["AdjustCommand"] = "Activated";
                        ucOverride1.OverrideTypeID = (long)OverRideType.AdjustActivated;
                        if (ucOverride1.ShowUI)
                            wdgOverride.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                    }
                }
                if (hidBtnValues.Value == "Remaining")
                {
                    int remainingEntriesBefore = Convert.ToInt32(hdnRemainingEnries.Value);
                    
                    bool activate = objPromotions.pr_ActivateRemaining(playerId, Convert.ToInt64(hidPrPromoEventID.Value));
                    
                    BindPickXEntries();
                    int remainingEntriesAfter = Convert.ToInt32(hdnRemainingEnries.Value);

                    if (remainingEntriesAfter < remainingEntriesBefore)
                    {
                        PrintTicket(Convert.ToInt64(hidPrPromoEventID.Value), hdnRemainingEnries.Value);
                    }
                    else
                    {
                        string msg = "Error Activate Remaining Entries";
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Activate Remaining Entries",
                           "PumaMessage('" + msg + "', 'ACTIVATE REMAINING ENTRIES');", true);
                    }
                    DisplayPickXPromoEventEntries();
                }
            }
        }

        #endregion

        #region List Promotions
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            DisplayPromotions();
        }
        protected void btnViewListPromoEvents_Click(object sender, EventArgs e)
        {
            if (wdgListBasedPromotions.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgListBasedPromotions.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;

                hidListPromotionID.Value = onekey[0].ToString();
                hidListPromoTypeID.Value = onekey[1].ToString();
                hidListPromoName.Value = one.Items[0].Text;
                if (hidListPromoTypeID.Value == "5")
                {
                    btnListBacktoPromotion.Text = one.Items[0].Text;
                    DisplayListAchieverPromoEvent();
                }
            }
        }
        protected void btnAddPlayerToPromotion_Click(object sender, EventArgs e)
        {
            if (wdgListBasedPromotions.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgListBasedPromotions.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;

                hidListPromotionID.Value = onekey[0].ToString();
                hidListPromoTypeID.Value = onekey[1].ToString();
                hidListPromoEventID.Value = "";
                hidListPromoName.Value = one.Items[0].Text;

                DisplayAddPlayerPopup();
            }
        }
        #endregion

        #region List Promotion Events
        protected void btnListBacktoPromotion_Click(object sender, EventArgs e)
        {
            DisplayListBasedPromotions();
        }
        protected void btnAddPlayerToPromoEvent_Click(object sender, EventArgs e)
        {
            if (wdgListBasedPromoEvents.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgListBasedPromoEvents.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;

                hidListPromoEventID.Value = onekey[0].ToString();

                DisplayAddPlayerPopup();
            }
        }
        #endregion

        #region Add Player to Invited
        protected void btnAddPlayerCancel_Click(object sender, EventArgs e)
        {
            wdwAddPromotions.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }
        protected void btnAddPlayerOK_Click(object sender, EventArgs e)
        {
            DisplayAuthorization();
        }
        #endregion

        #region Authorization & PopupMessage Screen
        protected void btnPopupCancel_Click(object sender, EventArgs e)
        {
            wdwAddPromotions.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }
        protected void btnPopupOK_Click(object sender, EventArgs e)
        {
            try
            {
                one = dal.GetUC_X_OverrideTypeList((long)OverRideType.AddPlayerToPromotionList)[0];
                if (one.RequirePassword && TxtAuthorisationPwd.Text == string.Empty)
                {
                    lblError.Text = "Enter Your Password";
                }
                else if (one.RequireReason && ddlReason.SelectedIndex == -1)
                {
                    lblError.Text = "Select a Reason";
                }
                else if (one.RequireComment && TxtAuthComment.Text == string.Empty)
                {
                    lblError.Text = "Enter Your Comment";
                }

                else 
                {
                    if (one.RequirePassword || (!one.RequirePassword && TxtAuthorisationPwd.Text != string.Empty))
                    {
                        GetUsers();
                    }
                    else
                    {
                        DoAdderPromotionsToPlayer();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPopupOK_Click", "DashBoardPromotions.aspx.cs", ex.Message);
            }
        }

        #endregion

        #endregion

        #region Authorization and Processing Adding
        private void GetUsers()
        {
            string lstrDeviceIP = base.Context.Request.UserHostAddress;

            lblError.Text = "";
            string AdGroupSites = string.Empty;
            string AdSessionId = string.Empty;
            string LoginName = string.Empty;

            //Getting Session values
            SessionInfo objSessionInfoNew = new SessionInfo();
            try
            {
                objSessionInfoNew = (SessionInfo)Session["UserSessionData"];
                UserSessionManager objUserSessionManager = new UserSessionManager();
                UserSessionInfo objUserSessionInfo = new UserSessionInfo();
                objUserSessionInfo.Userid = objSessionInfoNew.LoginName;
                objUserSessionInfo.UpdatedDate = DateTime.Now;
                objUserSessionInfo.UpdatedBy = objSessionInfoNew.LoginName;
                objUserSessionInfo.LoginDateTime = DateTime.Now;
                objUserSessionInfo.LastActivitydatetime = DateTime.Now;
                objUserSessionInfo.IPAddress = lstrDeviceIP;
                objUserSessionInfo.UserGroups = objSessionInfoNew.ADGroups;
                objUserSessionInfo.ADGroupName = objSessionInfoNew.ADGroupName;

                if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "1")
                {
                    SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
                    Response.Redirect("Home.aspx");
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "2")
                {
                    ViewState["PasswordValidity1"] = "0";
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "3")
                {
                    ViewState["PasswordValidity1"] = "0";
                }
                else
                {
                    GetActiveDirectoryUsers(objUserSessionInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetUsers", "PlayerDashBoard.aspx.cs", ex.Message);
            }
        }
        private void GetActiveDirectoryUsers(UserSessionInfo objUserSessionInfo)
        {
            string adsgroup = null;
            string AdGroupSites = string.Empty;
            string LoginName = string.Empty;
            bool _loginSuccess = false;
            string AdSessionId = string.Empty;
            string domainName = string.Empty;
            PlayerManager objPlayerManager = new PlayerManager();

            UserSessionManager objUserSessionManager = new UserSessionManager();
            try
            {
                LoginManager objLoginManager = new LoginManager();

                #region GET ActiveDirectoryGroups
                domainName = objUserSessionInfo.ADGroupName;
                ADConfigSettingsInfo objConfigDetails = objLoginManager.getADSettingsDetails(domainName);
                List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo = new List<ActiveDirectoryGroupInfo>();
                lstActiveDirGrpInfo = objLoginManager.getADUserGroup(objConfigDetails, objUserSessionInfo.Userid, TxtAuthorisationPwd.Text.Trim()); //GETTING ACTIVE DIRECTORY GROUP INFO
                #endregion

                if (lstActiveDirGrpInfo != null && lstActiveDirGrpInfo.Count > 0)
                {
                    for (int i = 0; i < lstActiveDirGrpInfo.Count; i++)
                    {
                        ;
                        adsgroup += lstActiveDirGrpInfo[i].GroupName;
                        adsgroup += ",";
                    }

                    AccessControlManager objAccessControlManager = new AccessControlManager();
                    AdGroupSites = objAccessControlManager.getSitesforAdGroupAsCSV(string.Empty, adsgroup);
                    Session["ADGroupList"] = adsgroup;

                    ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                    LoginName = objUserSessionInfo.Userid;

                    ConfigInfo objConfigInfo = StaticGlobalInfo.objConfigInfo;

                    #region Check Password Expiration
                    try
                    {
                        if (lstActiveDirGrpInfo[0].PWDExpInDays == 512)
                        {
                            ViewState["PasswordValidity1"] = "3";
                            Session["PasswordChgMsg"] = "You are required to change your password at first logon";
                            string Message = "You are required to change your password at first log on"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("firstloginpopup('{0}');", Message), true);
                        }
                        else if ((lstActiveDirGrpInfo[0].PWDExpInDays == lstActiveDirGrpInfo[0].MaxPwdAge) || (lstActiveDirGrpInfo[0].PWDExpInDays) > objConfigInfo.PwdExpNotifyPeriod)
                        {
                            _loginSuccess = true;
                        }
                        else if (((lstActiveDirGrpInfo[0].PWDExpInDays) >= 0) && (lstActiveDirGrpInfo[0].PWDExpInDays) <= objConfigInfo.PwdExpNotifyPeriod)
                        {
                            ViewState["PasswordValidity1"] = "1";
                            objUserSessionInfo.UserGroups = adsgroup;
                            SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
                            LoginName = objUserSessionInfo.Userid;
                            ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                            AdSessionId = Convert.ToString(SessionId);
                        }
                        else
                        {
                            ViewState["PasswordValidity1"] = "2";
                            string Message = "Your password has expired. Do you wish to change?"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "Login", ex.Message);
                    }
                    #endregion
                }
                else
                {
                    lblError.Text = "Invalid Password";
                    ViewState["password1"] = string.Empty;
                    ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "DashBoard", "Invalid Password");
                }
            }
            catch (Exception)
            {
                lblError.Text = "Invalid Password";
                ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "DashBoard", "Invalid Password");
            }
            if (_loginSuccess)
            {
                // AdjustPlayer();
                SessionInfo objSessInfoNew = new SessionInfo();
                objSessInfoNew = (SessionInfo)Session["UserSessionData"];
                string entityName = string.Empty;

                SessionInfo objSessionInfoNew = new SessionInfo();
                objSessionInfoNew = (SessionInfo)Session["UserSessionData"];
                DoAdderPromotionsToPlayer();
            }
            else
            {
                lblError.Text = "Invalid Password";
                ViewState["password1"] = string.Empty;
            }
        }
        private void DoAdderPromotionsToPlayer()
        {
            pnlPopupMessage.Visible = true;
            pnlPopupValidation.Visible = false;

            int PlayerMode = 0;
            long _lnPropId = 0;
            ConfigInfo objInfo = ConfigDetailsDAL.Get("LAWS_ENGINE_TOTAL_PLAYERMOD");
            if (objInfo != null)
                PlayerMode = (int)playerId % objInfo.LAWS_ENGINE_PLAYERMOD;

            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
            if (hidListPromoTypeID.Value == "5")
            {
                decimal? Hurdle; decimal Hurdle1;
                long? PromoEventID = null;
                if (hidListPromoEventID.Value != "") PromoEventID = Convert.ToInt64(hidListPromoEventID.Value);
                if (decimal.TryParse(txtHurdleValue.Text, out Hurdle1))
                    Hurdle = Hurdle1;
                else
                    Hurdle = null;
                long? HurdleBasis = null;
                if (ddlHurdleType.SelectedValue != "0") HurdleBasis = Convert.ToInt64(ddlHurdleType.SelectedValue);

                if (objPromotions.usp_ACV_InvitedPatrons_Insert(Convert.ToInt64(hidListPromotionID.Value), PromoEventID, UniversalPlayerID, -1, DateTime.Now, (rbWhiteList.SelectedValue == "1"), txtPrizeCode.Text, Hurdle, HurdleBasis, null, txtBarcodeValue.Text))
                {
                    _lnPropId = Convert.ToInt64(Session["DefaultProp"]);
                    FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text, "", objSessionInfo.LoginName, "", "", playerId, _lnPropId, OverRideType.AddPlayerToPromotionList, objSessionInfo.LoginName, 0, Convert.ToInt64(ddlReason.SelectedValue), 1);
                    lblPopupMessage.Text = string.Format("you've added {0} to player {1}", hidListPromoName.Value, lblPlayerName.Text);
                }
                else
                {
                    lblPopupMessage.Text = string.Format("Error adding {0} to player {1}", hidListPromoName.Value, lblPlayerName.Text);
                }
            }
            else
            {
                long ret = 0;
                ret = objPromotions.usp_PR_PromotionMembers_Insert(UniversalPlayerID, Convert.ToInt32(hidListPromotionID.Value), (rbWhiteList.SelectedValue == "1"), 1, objSessionInfo.LoginName, 1, 1);
                if (ret > 0)
                {
                    _lnPropId = Convert.ToInt64(Session["DefaultProp"]);
                    FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text, "", objSessionInfo.LoginName, "", "", playerId, _lnPropId, OverRideType.AddPlayerToPromotionList, objSessionInfo.LoginName, ret, Convert.ToInt64(ddlReason.SelectedValue), 1);
                    lblPopupMessage.Text = string.Format("you've added {0} to player {1}", hidListPromoName.Value, lblPlayerName.Text);
                }
                else
                {
                    lblPopupMessage.Text = string.Format("Error adding {0} to player {1}", hidListPromoName.Value, lblPlayerName.Text);
                }
            }
            BindListBasedPromotions(playerId);
        }
        #endregion

        #region Ovverdie functionality

        protected void ucOverride1_OnOK(object sender, OverrideEventArgs e)
        {
            long propertyID = 0;
            string propcode = "";
            if (Session["DefaultProp"] != null)
            {
                PropertyDetailManager propertyDetailManager = new PropertyDetailManager();
                propertyID = Convert.ToInt64(Session["DefaultProp"]);
                DataSet ds = propertyDetailManager.GetPropertyByPropID(propertyID);
                propcode = ds.Tables[0].Rows[0][5].ToString();

            }
            SessionInfo objSessionInfo = new SessionInfo();
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            string strUserName = Convert.ToString(objSessionInfo.LoginName);

            if ((string)Session["AdjustCommand"] == "Activated")
            {
                long transactionId = 0;
                Decimal adjustActivated = 0;
                adjustActivated = (txtAdjustActivated.Text == string.Empty || txtAdjustActivated.Text.Trim() == "") ? 0 : Convert.ToDecimal(txtAdjustActivated.Text);

                transactionId = objPromotions.pr_AdjustActivated(playerId, Convert.ToInt64(hidPrPromoEventID.Value), adjustActivated);
                if (transactionId > 0)
                {
                    FormDAL.InsertOverridingLog(Request.UserHostAddress, e.comment, strUserName, strUserName, txtAdjustActivated.Text, "", Convert.ToInt64(Session["PlayerId"]), propertyID, OverRideType.AdjustActivated, strUserName, transactionId, e.reasonID, e.passEntered);
                    FillDetail();
                    lblMessage.Text = "Adjust Activated Entries Success";

                    PrintTicket(Convert.ToInt64(hidPrPromoEventID.Value), txtAdjustActivated.Text);

                }
                else
                {
                    lblMessage.Text = objPromotions.pr_GetEntryActivationFailMessage(UniversalPlayerID, Convert.ToInt64(hidPromotionID.Value), Convert.ToInt32(txtAdjustActivated.Text));
                }
            }
            else if ((string)Session["AdjustCommand"] == "Awarded")
            {
                long transactionId = 0;
                Decimal adjustAwarded = 0;
                adjustAwarded = (txtAdjustAwarded.Text == string.Empty || txtAdjustAwarded.Text.Trim() == "") ? 0 : Convert.ToDecimal(txtAdjustAwarded.Text);

                transactionId = objPromotions.pr_AdjustAwarded(playerId, Convert.ToInt64(hidPrPromoEventID.Value), adjustAwarded);
                if (transactionId > 0)
                {
                    FormDAL.InsertOverridingLog(Request.UserHostAddress, e.comment, strUserName, strUserName, txtAdjustAwarded.Text, "", Convert.ToInt64(Session["PlayerId"]), propertyID, OverRideType.AdjustAwarded, strUserName, transactionId, e.reasonID, e.passEntered);
                    FillDetail();
                    lblMessage.Text = "Adjust Awarded Entries Success";
                }
                else
                {
                    lblMessage.Text = "This process did not complete successfully, Please contact IT.";
                }
            }
            wdgOverride.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            DisplayPickXPromoEventEntries();
        }

        protected void ucOverride1_OnCancel(object sender, EventArgs e)
        {
            String adjustCommand = string.Empty;
            if (Session["AdjustCommand"] != null)
                adjustCommand = Convert.ToString(Session["AdjustCommand"]);

            if (adjustCommand == "Activated")
                lblMessage.Text = "Adjust Activated Entries Canceled";
            else if (adjustCommand == "Awarded")
                lblMessage.Text = "Adjust Awarded Entries Canceled";

            wdgOverride.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            DisplayPickXPromoEventEntries();
        }

        #endregion

        protected void wdgPickXPromoEvent_InitializeRow(object sender, RowEventArgs e)
        {
            if (e.Row.DataKey.GetValue(1).ToString() == "1")
            {
                e.Row.CssClass = "nextEvent";
            }
        }

        public void PrintTicket(long promoEventID, string adjust)
        {
            if (hidPrintOrVirtual.Value == "P")
            {
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);

                int activatedEntryCount;
                Int32.TryParse(hdnAcivatedEntries.Value, out activatedEntryCount);
                int adjustedValue;
                Int32.TryParse(adjust, out adjustedValue);

                string prntTemplate = UniversalPlayerID + "$" + hidPrPromoEventID.Value + "$" + (activatedEntryCount + 1) + "$" + (activatedEntryCount + adjustedValue) + "$false$" + strUserName;
                string script = "parent.printticket('" + prntTemplate + "');";
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PrintTicket", script, true);
            }
        }

        protected void btnRedeemTotal_Click(object sender, EventArgs e)
        {
            try
            {
                long result = InsertRedeemedPrizes(Convert.ToInt64(hidAcvPromoEventPrizeID.Value), Convert.ToDecimal(lblTotal.Text));

                string prntTemplate = UniversalPlayerID + "$" + hidAcvPromoEventPrizeID.Value + "$" + result.ToString(); 
                string script = "parent.printAchieverPrizeSlip('" + prntTemplate + "');";
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "printAchieverPrizeSlip", script, true);

                if (result > 0)
                {
                    wdwRedeemPromotion.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    DisplayAchieverPromoEventPrize();
                }
                else
                    ScriptManager.RegisterStartupScript(Page, GetType(), "NOTIFICATION", "PumaMessage('" + "This prize failed to redeem." + "', 'NOTIFICATION');", true);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("DashBoardPromotions", "btnRedeemTotal_Click", ex);
                ScriptManager.RegisterStartupScript(Page, GetType(), "NOTIFICATION", "PumaMessage('" + "This prize failed to redeem." + "', 'NOTIFICATION');", true);
            }
        }

        protected void btnRedeem_Click(object sender, EventArgs e)
        {
            BindAchieverPrize();
            wdwRedeemPromotion.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        protected void btnSplitRedeem_Click(object sender, EventArgs e)
        {
            Decimal totalsplitvalue = 0;
            long RedeemptionSplitID = 0;
            lblredeemError.Text = string.Empty;
            long result = 0;
            string[] splitData = txtSplitValues.Text.ToString().Split(',');

            if (splitData.Length > Convert.ToInt32(txtsplitTimes.Text))
            {
                lblredeemError.Text = "Split value length can not be greater than max split value.";
                ScriptManager.RegisterStartupScript(Page, GetType(), "NOTIFICATION", "EbablebtnSplitRedeem();", true);
                return;
            }
            foreach (string splitval in splitData)
            {
                totalsplitvalue = totalsplitvalue + Convert.ToDecimal(splitval);
            }
            if (totalsplitvalue != Convert.ToDecimal(lblTotal.Text))
            {
                lblredeemError.Text = "Total Split value amount must be equal to Total Amount.";
                ScriptManager.RegisterStartupScript(Page, GetType(), "NOTIFICATION", "EbablebtnSplitRedeem();", true);
                return;
            }
            try
            {
                RedeemptionSplitID = InsertRedeemedPrizes(Convert.ToInt64(hidAcvPromoEventPrizeID.Value), Convert.ToDecimal(totalsplitvalue));
                foreach (string splitval in splitData)
                {
                    result = objPromotions.InsertRedeemedPrizesSplit(RedeemptionSplitID, Convert.ToInt64(splitval));

                    string prntTemplate = UniversalPlayerID + "$" + hidAcvPromoEventPrizeID.Value + "$" + RedeemptionSplitID.ToString();
                    string script = "parent.printAchieverPrizeSlip('" + prntTemplate + "');";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "printAchieverPrizeSlip", script, true);
                }
                if (result > 0)
                {
                    wdwRedeemPromotion.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    DisplayAchieverPromoEventPrize();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, GetType(), "NOTIFICATION", "EbablebtnSplitRedeem();", true);
                    ScriptManager.RegisterStartupScript(Page, GetType(), "NOTIFICATION", "PumaMessage('" + "This prize failed to redeem." + "', 'NOTIFICATION');", true);
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("DashBoardPromotions", "btnSplitRedeem_Click", ex);
                ScriptManager.RegisterStartupScript(Page, GetType(), "NOTIFICATION", "PumaMessage('" + "This prize failed to redeem." + "', 'NOTIFICATION');", true);
            }

        }
        private void BindAchieverPrize()
        {
            try
            {
                ClearControl();
                List<RedeemachieverPrize> lstRedeemachieverPrize = new List<RedeemachieverPrize>();
                lstRedeemachieverPrize = objPromotions.getAchieverPrize(Convert.ToInt64(hidAcvPromoEventPrizeID.Value), playerId);
                if (lstRedeemachieverPrize.Count > 0)
                {
                    lblTotal.Text = String.Format("{0:0}", lstRedeemachieverPrize[0].Amount);
                    txtsplitTimes.Text = Convert.ToString(lstRedeemachieverPrize[0].MaxSplit);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindAchieverPrize", "DashBoardPromotions", ex.Message);
            }
        }

        protected void wdgAchieverPromoEventPrize_RowSelectionChanged(object sender, SelectedRowEventArgs e)
        {
            bool _IsMergeVictim = false;
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                if (wdgAchieverPromoEventPrize.Behaviors.Selection.SelectedRows.Count > 0)
                {
                    GridRecord one = wdgAchieverPromoEventPrize.Behaviors.Selection.SelectedRows[0];
                    var onekey = one.DataKey;
                    hidAcvPromoEventPrizeID.Value = onekey[0].ToString();
                    hdnQualifiedPrizeID.Value = one.Items[4].Text;
                    hdnStatus.Value = one.Items[5].Text;
                    // Restriction for Merge Player
                    MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                    _IsMergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(playerId);
                    if (_IsMergeVictim)
                    {
                        btnRedeem.Enabled = false;
                        btnRedeem.AddCssClass("InactiveCommandButton");
                        btnRedeem.RemoveCssClass("CommandButton");
                    }
                    else
                    {
                        bool res = objPromotions.IsAvailableToRedeem(Convert.ToInt64(hidAcvPromoEventPrizeID.Value), playerId, Convert.ToInt64(hdnQualifiedPrizeID.Value));
                        if (res)
                        {
                            btnRedeem.Enabled = _objGroupPermission.UNIVERSALACHIEVERREDEEM;
                        }
                        else
                        {
                            btnRedeem.Enabled = false;
                            ScriptManager.RegisterStartupScript(Page, GetType(), "NOTIFICATION", "PumaMessage('" + "This prize is already redeemed." + "', 'NOTIFICATION');", true);
                            return;
                        }
                        var qulified = one.Items[2].Text;
                        if (Convert.ToBoolean(qulified))
                        {
                            btnRedeem.Enabled = _objGroupPermission.UNIVERSALACHIEVERREDEEM;
                        }
                        else
                        {
                            btnRedeem.Enabled = false;
                            ScriptManager.RegisterStartupScript(Page, GetType(), "NOTIFICATION", "PumaMessage('" + "This prize has not been achieved." + "', 'NOTIFICATION');", true);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("wdgAchieverPromoEventPrize_RowSelectionChanged", "DashBoardPromotions", ex.Message);
                ScriptManager.RegisterStartupScript(Page, GetType(), "NOTIFICATION", "PumaMessage('" + "This prize failed to redeem." + "', 'NOTIFICATION');", true);
            }
        }

        private long InsertRedeemedPrizes(long EventPrizeID, Decimal Amount)
        {
            SessionInfo objSessionInfo = new SessionInfo();
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            RedeemPrize redeemPrize = new RedeemPrize();
            redeemPrize.PromoEventPrizeID = EventPrizeID;
            redeemPrize.PlayerID = UniversalPlayerID;
            redeemPrize.RedeemDate = DateTime.Now;
            redeemPrize.Status = Convert.ToInt32(hdnStatus.Value);
            redeemPrize.QualifiedPrizeID = Convert.ToInt64(hdnQualifiedPrizeID.Value);
            redeemPrize.RedeemedValue = Amount;
            redeemPrize.RedeemedBy = Convert.ToString(objSessionInfo.LoginName);
            return objPromotions.InsertRedeemedPrizes(redeemPrize);
        }
        private void ClearControl()
        {
            lblTotal.Text = string.Empty;
            txtsplitTimes.Text = string.Empty;
            txtSplitValues.Text = string.Empty;
            lblprizeError.Text = string.Empty;
            lblredeemError.Text = string.Empty;
        }

        /// <summary>
        /// Players the restriction.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="restriction">The restriction.</param>
        /// <param name="overrideRestriction">if set to <c>true</c> [override restriction].</param>
        /// <returns></returns>
        private PlayerRestriction PlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }

        /// <summary>
        /// Shows the inactive player modal.
        /// </summary>
        /// <param name="playerRestriction">The player restriction.</param>
        /// <param name="merged">if set to <c>true</c> [merged].</param>
        /// <param name="deceased">if set to <c>true</c> [deceased].</param>
        /// <param name="header">The header.</param>
        private void ShowInactivePlayerModal(PlayerRestriction playerRestriction, bool merged, bool deceased, string header)
        {
            string message = string.Empty;
            if (merged || deceased)
            {
                message = GlobalConstants.FUNCTIONNOTALLOWED;
            }
            else if (playerRestriction.IsRestricted)
            {
                message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan != null ? playerRestriction.ExclusionPlan.ExclusionPlanName : string.Empty);
            }
            message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
            string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), header, method, true);
        }
    }
}
