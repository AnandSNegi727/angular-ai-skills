using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.DAL;
using BUSINESS.Enums;
using BUSINESS.Utility;
using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using EbBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EbBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;
using Image = System.Web.UI.WebControls.Image;
using ATI.Loyalty.Models.Constants;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.Doorman.DAL;
using ATI.Loyalty.Models.Enums.GroupsAndRewards;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Filter.Group;
using Ati.Buckets.Models.Messages;
using ATI.Loyalty.Common.Business.Utilities;

namespace ATI.Loyalty.WebApp
{
    public partial class AwardEventDetail : BasePage
    {
        #region Variables, Properties & Objects
        IExclusionManager _exclusionManager;
        SessionInfo _objGetSessionInfo;
        GroupPermissionInfo _objGroupPermission;
        long PropertyId { get; set; }
        readonly AwardsEventDAL _dal = new AwardsEventDAL();
        readonly AwardsPrizeDetailDAL _awardsPrizeDetailDal = new AwardsPrizeDetailDAL();
        private const string GroupBenefits = "tx.groupbenefits";
        //private int Skip = 0;
        //private int Top = 100;
        private const string BUCKET = "BUCKET";
        private const string MAX_PRIZE_PER_PLAYER = "Max prizes per player per event";             

        private List<EventDefinitionEntity> EventDefinitionStore
        {
            get => (ViewState["EventDefinitionStore"] != null) ? (List<EventDefinitionEntity>)ViewState["EventDefinitionStore"] : new List<EventDefinitionEntity>();
            set => ViewState["EventDefinitionStore"] = value;
        }

        private List<EventPrizeEntity> EventPrizeStore
        {
            get => (ViewState["EventPrizeStore"] != null) ? (List<EventPrizeEntity>)ViewState["EventPrizeStore"] : new List<EventPrizeEntity>();
            set => ViewState["EventPrizeStore"] = value;
        }
        private List<GroupModel> GroupModelsForPrizesInDB
        {
            get => (ViewState["GroupModelsForPrizesInDB"] != null) ? (List<GroupModel>)ViewState["GroupModelsForPrizesInDB"] : null;
            set => ViewState["GroupModelsForPrizesInDB"] = value;
        }

        private List<GroupModel> _selectedGroups
        {
            get => (ViewState["SelectedGroups"] != null) ? (List<GroupModel>)ViewState["SelectedGroups"] : new List<GroupModel>();
            set => ViewState["SelectedGroups"] = value;
        }

        private List<GroupModel> _savedGroups
        {
            get => (ViewState["SavedGroups"] != null) ? (List<GroupModel>)ViewState["SavedGroups"] : new List<GroupModel>();
            set => ViewState["SavedGroups"] = value;
        }

        private EventDefinitionEntity Event
        {
            get
            {
                return (ViewState["Event"] != null) ? (EventDefinitionEntity)ViewState["Event"] : null;
            }
            set
            {
                ViewState["Event"] = value;
            }
        }

        private enum Tabs
        {
            Definition,
            Schedule,
            PrizeCriteria,
            EventList
        };

        private enum WeekDays
        {
            Mon = 0, Tue, Wed, Thu, Fri, Sat, Sun
        }

        private List<EventPrizeCriteriaEntity> Criterias
        {
            get { return (ViewState["Criterias"] != null) ? (List<EventPrizeCriteriaEntity>)ViewState["Criterias"] : null; }
            set { ViewState["Criterias"] = value; }
        }

        private EventPrizeEntity EventPrizes
        {
            get { return (ViewState["EventPrizes"] != null) ? (EventPrizeEntity)ViewState["EventPrizes"] : null; }
            set { ViewState["EventPrizes"] = value; }
        }

        private DataSet CriteriaDropDown
        {
            get { return (ViewState["CriteriaDropDown"] != null) ? (DataSet)ViewState["CriteriaDropDown"] : null; }
            set { ViewState["CriteriaDropDown"] = value; }
        }

        private List<EbBucketViewInfo> _bucketViewCollection
        {
            get
            {
                return (ViewState["BucketsViews"] != null)
                    ? (List<EbBucketViewInfo>)ViewState["BucketsViews"]
                    : null;
            }
            set
            {
                ViewState["BucketsViews"] = value;
            }
        }

        private Dictionary<string, EventDefinitionInvitedEntity> InvitedPlayers
        {
            get
            {
                return (ViewState["InvitedPlayers"] != null)
                    ? (Dictionary<string, EventDefinitionInvitedEntity>)ViewState["InvitedPlayers"]
                    : null;
            }
            set { ViewState["InvitedPlayers"] = value; }
        }

        private List<PrizeDetailEntity> dropDownPrizeEntity
        {
            get => (ViewState["dropDownPrizeEntity"] != null) ? (List<PrizeDetailEntity>)ViewState["dropDownPrizeEntity"] : new List<PrizeDetailEntity>();
            set => ViewState["dropDownPrizeEntity"] = value;
        }

        private const string DEFAULT_PROP = "DefaultProp";
        #endregion

        #region Page Events

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                #region Validate Permission against logged in USER
                _objGetSessionInfo = new SessionInfo();
                if (Session["UserSessionData"] != null)
                {
                    _objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
                }
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                if (Session[DEFAULT_PROP] != null)
                {
                    PropertyId = Convert.ToInt64(Session[DEFAULT_PROP]);
                }
                if (_objGroupPermission.AWA_CONFIGUREEVENT == false)
                {
                    string Msg = Localize("INVALID_USER_PERMISSION");
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("AWARD_EVENT_DETAIL"), "PumaMessage('" + Msg + "', '" + Localize("AWARD_EVENT_DETAIL") + "');", true);
                    return;
                }

                if (_objGroupPermission.AWA_EVENTDEFINITION == false)
                {
                    btnDefineEvent.Visible = false;
                    pnlDefinition.Visible = false;
                    pnlDefinitionCommand.Visible = false;
                }
                if (_objGroupPermission.AWA_EVENTSCHEDULE == false)
                {
                    btnDefineEventSchedule.Visible = false;
                    pnlSchedule.Visible = false;
                    pnlScheduleCommand.Visible = false;
                    pnlPrizeCriteria.Visible = true;
                    pnlPrizeCreteriaCmd.Visible = true;
                }
                if (_objGroupPermission.AWA_EVENTPRIZEANDCRITERIA == false)
                {
                    btnDefineEventPrizeCriteria.Visible = false;
                    pnlPrizeCriteria.Visible = false;
                    pnlPrizeCreteriaCmd.Visible = false;
                    pnlList.Visible = true;
                    pnlListCmd.Visible = true;
                }
                if (_objGroupPermission.AWA_EVENTLISTUPLOAD == false)
                {
                    btnDefineEventList.Visible = false;
                    pnlList.Visible = false;
                    pnlListCmd.Visible = false;
                }
                PreventDoubleClick();
                #endregion

                ViewState["DownloadClick"] = false;
                if (!IsPostBack)
                {
                    ViewState["PrizeName"] = null;
                    ViewState["EventName"] = null;
                    Session["EventDetails"] = null;
                    Session["EventPrizeDetails"] = null;
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;

                    SetFirstActiveTab();
                    #region Reset Message Labels
                    lblErrorMessage.Text = string.Empty;
                    #endregion
                    #region Bind Default Values
                    SearchEventDetails();
                    BindBucketView(null);
                    BindEventType(ddlEarningPeriodType);
                    BindEventType(ddlRedemptionPeriodType);
                    BindPrizes(isActive: true);
                    BindPrintTemplates();
                    BindDaysOfWeek(chkEarningWeekDays);
                    BindDaysOfWeek(chkRedemptionWeekDays);
                    ToggleControlsEnabling(pnlDefinitionLeft, false);
                    ToggleControlsEnabling(pnlDefinitionRight, false);
                    ToggleControlsEnabling(pnlScheduleForm, false);
                    ToggleControlsEnabling(pnlSchedule, false);
                    ToggleControlsEnabling(pnlPrizeCriteriaRight, false);
                    ToggleControlsEnabling(pnlAddCriteria, false);
                    ddlCriteriaPrizeName.Enabled = true;
                    //hidID.Value = "-1";   hid Usage
                    #endregion                    
                }
                DDLTitleName(ddlCriteriaPrizeName);
                if(radBtnAccessType.SelectedValue == "1")
                {
                    divAddRemoveGroups.Attributes.Add("style", "display:''");
                }
                else
                {
                    divAddRemoveGroups.Attributes.Add("style", "display:none");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void PreventDoubleClick()
        {
            btnDefinitionSave.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnDefinitionSave, null) + ";");
            btnScheduleSave.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnScheduleSave, null) + ";");
            btnPrizeCriteriaSave.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnPrizeCriteriaSave, null) + ";");
        }
        /// <summary>
        /// Method to show dropdown item on tooltip
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void DDLTitleName(DropDownList ddlPrizes)
        {
            if (ddlPrizes != null)
            {
                foreach (ListItem li in ddlPrizes.Items)
                {
                    li.Attributes["title"] = li.Text;
                    if (li.Text.Length > 20)
                    {
                        li.Text = li.Text.Substring(0, 20);
                    }

                }
            }
        }

        #endregion

        #region Custom Methods

        /// <summary>
        /// Auto Clear All Controls
        /// </summary>
        /// <param name="mainControl"></param>
        private void ResetEventDetail(Control mainControl)
        {
            foreach (Control control in mainControl.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Text = string.Empty;
                }
                if (control is CheckBox)
                {
                    ((CheckBox)control).Checked = false;
                }
                if (control is ListControl)
                {
                    ((ListControl)control).ClearSelection();
                }
            }
            txtFilter.Text = string.Empty;
        }

        /// <summary>
        /// Enable / Disable Controls
        /// </summary>
        /// <param name="mainControl"></param>
        /// <param name="status"></param>
        private void ToggleControlsEnabling(Control mainControl, bool status)
        {
            foreach (Control control in mainControl.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Enabled = status;
                }
                if (control is CheckBox)
                {
                    ((CheckBox)control).Enabled = status;
                }
                if (control is ListControl)
                {
                    ((ListControl)control).Enabled = status;
                }
                if (control is ImageButton)
                {
                    ((ImageButton)control).Enabled = status;
                }
                if (control is Button)
                {
                    ((Button)control).Enabled = status;
                }
                if (control is GridView)
                {
                    ((GridView)control).Enabled = status;
                }
                if (control is Image)
                {
                    ((Image)control).Enabled = status;
                }
            }
        }

        private void DisplayEventDetail(long eventDetailId)
        {
            try
            {
                EventPrizeStore = null;
                EventDefinitionEntity entity = _dal.GetAllEventsWithSchedules(eventDetailId)[0];
                Event = entity;
                ResetEventDetail(pnlScheduleForm);                
                string eventName = entity.Name;
                txtEventDesc.Text = entity.Description;
                txtEventName.Text = eventName;              

                ViewState["EventName"] = eventName;
                chkSameAsEarningPeriod.Checked = entity.RedemptionSameAsEarning;
                btnScheduleSave.Enabled = btnScheduleCancel.Enabled = entity.EventSchedules.Any();
                ToggleControlsEnabling(pnlScheduleForm, entity.EventSchedules.Any());
                ToggleControlsEnabling(pnlSchedule, entity.EventSchedules.Any());
                imgbtnPrintSchedulePDF.RemoveCssClass("bg-color");
                ClearEarningRedemptionText();
                if (entity.EventSchedules.Any())
                {
                    imgbtnPrintSchedulePDF.AddCssClass("bg-color");
                    #region Earnings
                    if (ddlEarningPeriodType.Items.FindByValue(entity.EventSchedules[0].EventScheduleTypeID.ToString()) != null)
                    {
                        ddlEarningPeriodType.SelectedValue = entity.EventSchedules[0].EventScheduleTypeID.ToString();
                        if (entity.EventSchedules[0].EventScheduleTypeID == 2)
                        {
                            BindDaysOfWeek(chkEarningWeekDays);
                            chkEarningWeekDays.Items.OfType<ListItem>()
                                .Join(entity.EventSchedules[0].GetType().GetProperties(), x => x.Text, y => y.Name,
                                    (x, y) => new { x, y })
                                .ToList().ForEach(
                                    x =>
                                    {
                                        bool value;
                                        x.x.Selected =
                                            Boolean.TryParse(x.y.GetValue(entity.EventSchedules[0], null).ToString(),
                                                out value) && value;
                                    });
                            chkEarningWeekDays.Style.Add("display", "");
                        }
                        else
                        {
                            chkEarningWeekDays.Style.Add("display", "none");
                        }
                    }
                    txtEarningPeriodFromDate.Text =
                        entity.EventSchedules[0].FromDate.GetValueOrDefault().ToShortDateString();
                    txtEarningPeriodFromTime.Text =
                        entity.EventSchedules[0].FromDate.GetValueOrDefault().ToShortTimeString();
                    txtEarningPeriodToDate.Text =
                        entity.EventSchedules[0].ToDate.GetValueOrDefault().ToShortDateString();
                    txtEarningPeriodToTime.Text =
                        entity.EventSchedules[0].ToDate.GetValueOrDefault().ToShortTimeString();
                    #endregion
                    #region Redemption
                    if (!entity.RedemptionSameAsEarning && entity.EventSchedules.Count >= 2)
                    {
                        if (ddlRedemptionPeriodType.Items.FindByValue(entity.EventSchedules[1].EventScheduleTypeID.ToString()) != null)
                        {
                            ddlRedemptionPeriodType.SelectedValue = entity.EventSchedules[1].EventScheduleTypeID.ToString();
                            if (entity.EventSchedules[1].EventScheduleTypeID == 2)
                            {
                                BindDaysOfWeek(chkRedemptionWeekDays);
                                chkRedemptionWeekDays.Items.OfType<ListItem>()
                                    .Join(entity.EventSchedules[1].GetType().GetProperties(), x => x.Text, y => y.Name,
                                        (x, y) => new { x, y })
                                    .ToList().ForEach(
                                        x =>
                                        {
                                            bool value;
                                            x.x.Selected =
                                                Boolean.TryParse(x.y.GetValue(entity.EventSchedules[1], null).ToString(),
                                                    out value) && value;
                                        });
                            }
                        }
                        txtRedemptionPeriodFromDate.Text =
                        entity.EventSchedules[1].FromDate.GetValueOrDefault().ToShortDateString();
                        txtRedemptionPeriodFromTime.Text =
                            entity.EventSchedules[1].FromDate.GetValueOrDefault().ToShortTimeString();
                        txtRedemptionPeriodToDate.Text =
                            entity.EventSchedules[1].ToDate.GetValueOrDefault().ToShortDateString();
                        txtRedemptionPeriodToTime.Text =
                            entity.EventSchedules[1].ToDate.GetValueOrDefault().ToShortTimeString();
                    }
                    else
                    {
                        if (ddlRedemptionPeriodType.Items.FindByValue(entity.EventSchedules[0].EventScheduleTypeID.ToString()) != null)
                        {
                            ddlRedemptionPeriodType.SelectedValue = entity.EventSchedules[0].EventScheduleTypeID.ToString();
                            if (entity.EventSchedules[0].EventScheduleTypeID == 2)
                            {
                                BindDaysOfWeek(chkRedemptionWeekDays);
                                chkRedemptionWeekDays.Items.OfType<ListItem>()
                                    .Join(entity.EventSchedules[0].GetType().GetProperties(), x => x.Text, y => y.Name,
                                        (x, y) => new { x, y })
                                    .ToList().ForEach(
                                        x =>
                                        {
                                            bool value;
                                            x.x.Selected =
                                                Boolean.TryParse(x.y.GetValue(entity.EventSchedules[0], null).ToString(),
                                                    out value) && value;
                                        });
                            }

                        }
                        txtRedemptionPeriodFromDate.Text =
                        entity.EventSchedules[0].FromDate.GetValueOrDefault().ToShortDateString();
                        txtRedemptionPeriodFromTime.Text =
                            entity.EventSchedules[0].FromDate.GetValueOrDefault().ToShortTimeString();
                        txtRedemptionPeriodToDate.Text =
                            entity.EventSchedules[0].ToDate.GetValueOrDefault().ToShortDateString();
                        txtRedemptionPeriodToTime.Text =
                            entity.EventSchedules[0].ToDate.GetValueOrDefault().ToShortTimeString();
                    }
                    #endregion
                }
                //
                BindEventAssociatedPrizes();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }       

        /// <summary>
        /// Bind Controls with Event Details Data
        /// </summary>
        /// <param name="eventPrizeDetailId"></param>
        private void DisplayEventPrizeDetail(long eventPrizeId = 0)
        {
            try
            {

                EventPrizeEntity entity = _dal.GetEventPrizesWithCriteria(0, eventPrizeId)[0];
                btnPrizeCriteriaCancel.Enabled = btnPrizeCriteriaSave.Enabled = true;
                EventPrizes = entity;
                Criterias = entity.EventPrizeCriterias;
                txtCriteriaEventName.Text = Event.Name;
                ViewState["PrizeName"] = EventPrizes.PrizeName;
                BindPrizes(entity.PrizeID, true);
                if (ddlCriteriaPrizeName.Items.FindByValue(entity.PrizeID.ToString()) != null)
                {
                    ddlCriteriaPrizeName.SelectedValue = entity.PrizeID.ToString();
                    ddlCriteriaPrizeName_OnSelectedIndexChanged(ddlCriteriaPrizeName, EventArgs.Empty);
                }
                chkCriteriaPrintTemplate.Checked = entity.AllowPrint;
                chkPrintSingleVoucher.Checked = entity.AllowSingleVoucher;
                if (entity.PrintTemplateID != null && entity.PrintTemplateID > 0 && ddlCriteriaPrintTemplate.Items.FindByValue(entity.PrintTemplateID.ToString()) != null)
                    ddlCriteriaPrintTemplate.SelectedValue = Convert.ToString(entity.PrintTemplateID);
                else
                    ddlCriteriaPrintTemplate.SelectedIndex = -1;
                if (entity.AllowPrint)
                    ddlCriteriaPrintTemplate.Enabled = true;
                else
                    ddlCriteriaPrintTemplate.Enabled = false;
                BindCriteriaGrid(false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Bind Event Type
        /// </summary>
        /// <param name="objDropDownList"></param>
        private void BindEventType(DropDownList objDropDownList)
        {
            var source = _dal.GetEventScheduleType();
            if (source != null && source.Tables.Count > 0)
            {
                objDropDownList.DataSource =
                    source.Tables[0].AsEnumerable().OrderBy(x => x.Field<string>("Name")).AsDataView();
                objDropDownList.DataTextField = "Name";
                objDropDownList.DataValueField = "ID";
                objDropDownList.DataBind();
            }
        }

        private void BindDaysOfWeek(CheckBoxList list)
        {
            list.Visible = true;
            var objDictionary = Enum.GetValues(typeof(WeekDays))
                .Cast<object>()
                .ToDictionary(value => (int)value, value => Enum.GetName(typeof(WeekDays), value));
            list.DataSource = objDictionary;
            list.DataTextField = "Value";
            list.DataValueField = "Key";
            list.DataBind();
        }

        private void BindPrizes(long? prizeDetailId = null, bool? isActive = null)
        {
            if (!dropDownPrizeEntity.Any())
            {
                List<PrizeDetailEntity> datasource =
                _awardsPrizeDetailDal.GetAllPrizeDetailList().OrderBy(x => x.Name).ToList();
                if (!datasource.Exists(x => x.ID.Equals(prizeDetailId)) && prizeDetailId != null)
                {
                    List<PrizeDetailEntity> _datasource = _awardsPrizeDetailDal.GetPrizeDetailList(prizeDetailId: prizeDetailId).OrderBy(x => x.Name).ToList();
                    datasource = datasource.Union(_datasource).OrderBy(i => i.Name).ToList();
                }
                dropDownPrizeEntity = datasource;
            }

            if (dropDownPrizeEntity.Any())
            {
                ddlCriteriaPrizeName.DataSource = dropDownPrizeEntity;
                ddlCriteriaPrizeName.DataTextField = "Name";
                ddlCriteriaPrizeName.DataValueField = "ID";
                ddlCriteriaPrizeName.DataBind();
                ddlCriteriaPrizeName.Items.Insert(0, new ListItem(Localize("DDL_SELECT_PRIZE"), "0"));
                ddlCriteriaPrizeName.SelectedValue = "0";
                ddlCriteriaPrizeName_OnSelectedIndexChanged(ddlCriteriaPrizeName, EventArgs.Empty);
            }
        }

        private void BindPrintTemplates()
        {
            var ds = _dal.GetPrintTemplates();
            if (ds != null && ds.Tables.Count > 0)
            {
                ddlCriteriaPrintTemplate.DataSource =
                    ds.Tables[0].AsEnumerable().OrderBy(x => x.Field<string>("Name")).AsDataView();
                ddlCriteriaPrintTemplate.DataValueField = "ID";
                ddlCriteriaPrintTemplate.DataTextField = "Name";
                ddlCriteriaPrintTemplate.DataBind();
            }
        }

        private void BindCriteriaTypes(DropDownList ddlCriteriaType)
        {
            var lstCriteriaTypes = _dal.GetEventPrizeCriteriaType();
            if (lstCriteriaTypes.Any())
            {
                ddlCriteriaType.DataSource = lstCriteriaTypes.OrderBy(x => x.Name).ToList();
                ddlCriteriaType.DataValueField = "ID";
                ddlCriteriaType.DataTextField = "Name";
                ddlCriteriaType.DataBind();
                ddlCriteriaType.Items.Insert(0, new ListItem(Localize("SELECT_CRITERIA"), "0"));
                ddlCriteriaType.SelectedValue = "0";
            }
        }

        private void BindCriteriaGrid(bool mode = true)
        {
            var lst = new List<EventPrizeCriteriaEntity>();
            if (Criterias != null && Criterias.Any())
            {
                lst = Criterias;
            }
            if (mode) lst.Add(new EventPrizeCriteriaEntity { Active = true });
            grdCriteriaDefinition.DataSource = lst;
            grdCriteriaDefinition.DataBind();
        }

        private void SaveCriteriaGridDataToList()
        {
            Criterias = (from GridViewRow row in grdCriteriaDefinition.Rows
                         where row.RowType == DataControlRowType.DataRow
                         let ddlCriteriaType = row.FindControl("ddlCriteriaType") as DropDownList
                         let ddlCriteriaTypeFrom = row.FindControl("ddlCriteriaTypeFrom") as DropDownList
                         let txtCriteriaTypeFrom = row.FindControl("txtCriteriaTypeFrom") as TextBox
                         let ddlCriteriaTypeTo = row.FindControl("ddlCriteriaTypeTo") as DropDownList
                         let txtCriteriaTypeTo = row.FindControl("txtCriteriaTypeTo") as TextBox
                         let hidListQuery = row.FindControl("hidListQuery") as HiddenField
                         let prizeCriteriaID = row.FindControl("hdnPrizeCriteriaID") as HiddenField
                         where
                             ddlCriteriaType != null && ddlCriteriaTypeFrom != null && txtCriteriaTypeFrom != null &&
                             ddlCriteriaTypeTo != null && txtCriteriaTypeTo != null && hidListQuery != null
                         select new EventPrizeCriteriaEntity
                         {
                             ID = Convert.ToInt64(prizeCriteriaID.Value),
                             Active = row.Visible,
                             CreatedBy = _objGetSessionInfo.LoginName,
                             CreatedDate = DateTime.Now,
                             EventCriteriaTypeID = Convert.ToInt64(ddlCriteriaType.SelectedValue),
                             EventCriteriaTypeName = ddlCriteriaType.SelectedItem.Text.Trim(),
                             FromAmount =
                                 (ddlCriteriaTypeFrom.Visible) ? ddlCriteriaTypeFrom.SelectedValue : txtCriteriaTypeFrom.Text,
                             ToAmount =
                                 (ddlCriteriaTypeTo.Visible)
                                     ? ddlCriteriaTypeTo.SelectedValue
                                     : (txtCriteriaTypeTo.Visible) ? txtCriteriaTypeTo.Text : string.Empty,
                             ListQuery = hidListQuery.Value
                         }).ToList();
        }

        private void BindFromTo(DropDownList ddl, string spName)
        {
            var ds = _dal.CallProc(spName);
            if (ds != null && ds.Tables.Count > 0)
            {
                CriteriaDropDown = ds;
                ddl.DataSource = ds.Tables[0].AsEnumerable().OrderBy(x => x.Field<int>("SortOrder")).AsDataView();
                ddl.DataTextField = "TierName";
                ddl.DataValueField = "TierID";
                ddl.DataBind();
            }
        }

        private void BindInvitedPlayers(long eventDefinitionId)
        {
            long whiteListCount = 0, blackListCount = 0;
            _dal.GetEventListCounts(eventDefinitionId, ref whiteListCount, ref blackListCount);
            txtTotalWhiteListRecords.Text = whiteListCount.ToString();
            txtTotalBlackListRecords.Text = blackListCount.ToString();
            updPlayerList.Update();
        }

        private void SetFirstActiveTab()
        {
            LinkButton imgBtn;
            if (_objGroupPermission.AWA_EVENTDEFINITION)
            {
                imgBtn = btnDefineEvent;
                btnAddEventDetail.ToolTip = Localize("ADD_EVENT");
                hidTabName.Value = Tabs.Definition.ToString();
                pnlDefinition.Visible = true;
                pnlDefinitionCommand.Visible = true;
            }
            else if (_objGroupPermission.AWA_EVENTSCHEDULE)
            {
                imgBtn = btnDefineEventSchedule;
                btnAddEventDetail.ToolTip = Localize("ADD_EVENT_SCHEDULE");
                hidTabName.Value = Tabs.Schedule.ToString();
                pnlSchedule.Visible = true;
                pnlScheduleCommand.Visible = true;
            }
            else if (_objGroupPermission.AWA_EVENTPRIZEANDCRITERIA)
            {
                imgBtn = btnDefineEventPrizeCriteria;
                btnAddEventDetail.ToolTip = Localize("ADD_EVENT_PRIZE");
                hidTabName.Value = Tabs.PrizeCriteria.ToString();
                pnlPrizeCriteria.Visible = true;
                pnlPrizeCreteriaCmd.Visible = true;
            }
            else if (_objGroupPermission.AWA_EVENTLISTUPLOAD)
            {
                imgBtn = btnDefineEventList;
                btnAddEventDetail.ToolTip = string.Empty;
                hidTabName.Value = Tabs.EventList.ToString();
                pnlList.Visible = true;
                pnlListCmd.Visible = true;
            }
            else
            {
                Response.Redirect("Error.aspx");
                return;
            }
            imgBtn.AddCssClass("bg-color");
            btnAddEventDetail.Enabled = true;
        }

        #region Bind Bucket Views  

        private void BindBucketView(DropDownList ddlBucketType)
        {
            List<EbBucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews()
                                       ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                       )?.ToList();
            _bucketViewCollection = extendedBucketViewList;

            if (extendedBucketViewList != null && extendedBucketViewList.Any())
            {
                List<EbBucketViewInfo> lstValidBucketViews = ValidateBucketViews(extendedBucketViewList);
                if (ddlBucketType != null)
                {
                    ddlBucketType.DataSource = lstValidBucketViews?.OrderBy(l => l.DisplayName);
                    ddlBucketType.DataTextField = "DisplayName";
                    ddlBucketType.DataValueField = "Id";
                    ddlBucketType.SelectedIndex = -1;
                    ddlBucketType.DataBind();
                    ddlBucketType.Items.Insert(0, new ListItem("Select", "0"));
                }

            }
        }

        private List<EbBucketViewInfo> ValidateBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state

            List<EbBucketViewInfo> extendedBucketViewList = bucketViewsList;
            extendedBucketViewList = BucketViewHelper.FilterOutPointInTimeBucketViews(extendedBucketViewList);
            List<EbBucketInfo> bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            bucketInfos.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });

            var bucketViewsWithValidBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithValidBuckets.Where(x => x.IsConsolidatedBucketView).ToList();

            consolidatedBucketViews.ForEach(x =>
            {
                x.BucketInfo.ToList().ForEach(y =>
                {
                    if (!dictBucketViewBucketMapping.ContainsKey(y.Id))
                    {
                        var lst = new List<int>() { x.Id };
                        dictBucketViewBucketMapping.Add(y.Id, lst);
                    }
                    else
                    {
                        dictBucketViewBucketMapping[y.Id].Add(x.Id);
                    }
                });
            });

            var defaultbucketviews = bucketViewsWithValidBuckets.Where(x => x.IsDefaultBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();

            //exclude Freeplay bucket
            List<int> FreePlaybucketViewList = new List<int>();
            defaultbucketviews.ForEach(x =>
            {
                if (x.BucketInfo != null)
                {
                    int id = x.BucketInfo.ToList().FirstOrDefault().Id;
                    var info = bucketInfos?.FirstOrDefault(y => y.ID == id);
                    if (info != null && info.IsFreeplay)
                    {
                        FreePlaybucketViewList.Add(x.Id);
                    }
                }
            });

            foreach (int ID in FreePlaybucketViewList)
            {
                defaultbucketviews = defaultbucketviews.Where(x => x.Id != ID).ToList();
            }
            defaultbucketviews.AddRange(consolidatedBucketViews);

            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            Session["DefaultBucketView"] = defaultbucketviews;
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime)
        {
            if (bucketInfo == null)
            {
                return false;
            }
            var bucketStatuses = new[] { BucketStatus.Inactive, BucketStatus.Expired, BucketStatus.Active };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }

        private List<long> GetAdGroupList()
        {
            List<long> groupList = new List<long>();
            SessionInfo objSessionInfo = new SessionInfo();
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            if (objSessionInfo != null)
            {
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                DataSet dsADUserGroups = null;
                if (objSessionInfo.GlobalPrivilege == false)
                {
                    StringBuilder sb = (StringBuilder)Session["LoginProperties"];
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroupsByPropIdList(sb.ToString());
                    if (objSessionInfo.lstActiveDirGrpInfo != null)
                    {
                        adGroupList = objSessionInfo.lstActiveDirGrpInfo;
                    }
                }
                else
                {
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroups();
                    if (dsADUserGroups != null && dsADUserGroups.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsADUserGroups.Tables[0].Rows)
                        {
                            ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo();
                            groupInfo.GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString());
                            groupInfo.GroupName = row.ItemArray.GetValue(1).ToString();
                            adGroupList.Add(groupInfo);
                        }
                    }
                }
            }

            if (adGroupList != null && adGroupList.Any())
            {
                List<string> lstADGroups = objSessionInfo.ADGroups.ToString().Split(',').ToList();
                if (lstADGroups != null && lstADGroups.Any())
                {
                    foreach (var groupName in lstADGroups)
                    {
                        var adGroup = adGroupList.Where(x => x.GroupName == groupName).FirstOrDefault();
                        if (adGroup != null)
                        {
                            groupList.Add(adGroup.GroupId);
                        }
                    }
                }
            }
            return groupList;
        }
        #endregion

        #endregion

        #region Custom Validation

        /// <summary>
        /// Required Field Validation
        /// </summary>
        /// <param name="textBox"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        private bool IsRequired(TextBox textBox, string msg)
        {
            string space = " ";
            if (string.IsNullOrEmpty(textBox.Text.Trim()))
            {
                ShowEventMessage(msg + space + Localize("REQUIRED"), false);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Validate Date Time
        /// </summary>
        /// <param name="textBox"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        private bool IsValidDateTime(TextBox textBox, string msg)
        {
            DateTime value;
            string space = " ";
            if (!DateTime.TryParse(textBox.Text.Trim(), out value))
            {
                ShowEventMessage(Localize("VALUE_IN") + space + msg + space + Localize("IS_INVALID"), false);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Is Valid Long Value
        /// </summary>
        /// <param name="textBox"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        private bool IsValidLong(string textBox, string msg)
        {
            long value;
            if (textBox.Length > 15)
            {
                ShowEventMessage(msg + " " + Localize("NOT_CORRECT_VALUE"), false);
                return true;
            }
            else if (!Int64.TryParse(textBox.Trim(), out value))
            {
                ShowEventMessage(msg + " " + Localize("REQUIRED"), false);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Is Dropdown Selected
        /// </summary>
        /// <param name="ddList"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        private bool IsDropdownSelected(DropDownList ddList, string msg)
        {
            if (ddList.SelectedIndex == -1)
            {
                lblErrorMessage.Text = "Please select an option in " + msg;
                return true;
            }
            return false;
        }

        private bool IsDropdownSelectedCriteria(DropDownList ddList, string msg)
        {

            if (ddList.SelectedIndex == 0)
            {
                ShowEventMessage(Localize("PLEASE_SELECT_FROM_OPTION") + msg + false);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Validate DateRange
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        private bool ValidateDates(DateTime from, DateTime to, string msg)
        {
            if (from > to)
            {
                lblErrorMessage.Text = msg;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Validate Event Definition Data Before Save
        /// </summary>
        /// <returns></returns>
        private bool ValidateEventDefinition()
        {
            if (IsRequired(txtEventName, Localize("EVENT_NAME"))) return false;
            if (IsRequired(txtEventDesc, Localize("EVENT_DES"))) return false;

            if (txtEventName.Text.Length > 255)
            {
                ShowEventMessage(Localize("EVENT_NAME") + " " + Localize("EVENT_NAME_CHAR_MSG"), false);
                return false;
            }
            if (txtEventDesc.Text.Length > 1024)
            {
                ShowEventMessage(Localize("EVENT_DES") + " " + Localize("EVENT_DESC_CHAR_MSG"), false);
                return false;
            }
            if (!string.IsNullOrEmpty(txtEventName.Text) && Event == null)
            {
                bool eventNameExist = EventDefinitionStore.Where(x => x.Name.Equals(txtEventName.Text, StringComparison.InvariantCultureIgnoreCase)).Any();
                if (eventNameExist)
                {
                    ShowEventMessage(Localize("DUPLICATE_EVENT_NAME"), false);
                    return false;
                }
            }
            else if (!string.IsNullOrEmpty(txtEventName.Text) && Event != null)
            {
                if (ViewState["EventName"] != null)
                {
                    if (!txtEventName.Text.Equals(ViewState["EventName"].ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        bool eventNameExist = EventDefinitionStore.Where(x => x.Name.Equals(txtEventName.Text, StringComparison.InvariantCultureIgnoreCase)).Any();
                        if (eventNameExist)
                        {
                            ShowEventMessage(Localize("DUPLICATE_EVENT_NAME"), false);
                            return false;
                        }
                    }

                }
                else
                {
                    bool eventNameExist = EventDefinitionStore.Where(x => x.Name.Equals(txtEventName.Text, StringComparison.InvariantCultureIgnoreCase)).Any();
                    if (eventNameExist)
                    {
                        ShowEventMessage(Localize("DUPLICATE_EVENT_NAME"), false);
                        return false;
                    }
                }

            }
            return true;
        }

        /// <summary>
        /// Validate Event Schedule Data Before Save
        /// </summary>
        /// <returns></returns>
        private bool ValidateEventSchedule()
        {
            string earningPeriod = Localize("EARNING_PERIOD");
            string redemptionPeriod = Localize("REDEMTION_PERIOD");

            string space = " ";
            if (IsRequired(txtEarningPeriodFromDate, earningPeriod + space + Localize("FROM_DATE"))) return false;
            if (IsRequired(txtEarningPeriodFromTime, earningPeriod + space + Localize("FROM_TIME"))) return false;
            if (IsRequired(txtEarningPeriodToDate, earningPeriod + space + Localize("TO_DATE"))) return false;
            if (IsRequired(txtEarningPeriodToTime, earningPeriod + space + Localize("TO_TIME"))) return false;

            if (IsValidDateTime(txtEarningPeriodFromDate, earningPeriod + space + Localize("FROM_DATE"))) return false;
            if (IsValidDateTime(txtEarningPeriodFromTime, earningPeriod + space + Localize("FROM_TIME"))) return false;
            if (IsValidDateTime(txtEarningPeriodToDate, earningPeriod + space + Localize("TO_DATE"))) return false;
            if (IsValidDateTime(txtEarningPeriodToTime, earningPeriod + space + Localize("TO_TIME"))) return false;

            DateTime earningPeriodFrom = DateTime.Parse(txtEarningPeriodFromDate.Text + ' ' + txtEarningPeriodFromTime.Text, CultureInfo.InvariantCulture, DateTimeStyles.None);

            DateTime earningPeriodTo = DateTime.Parse(txtEarningPeriodToDate.Text + ' ' + txtEarningPeriodToTime.Text, CultureInfo.InvariantCulture, DateTimeStyles.None);


            if (ValidateDates(earningPeriodFrom, earningPeriodTo, earningPeriod + space + Localize("FROM_LESSTHAN_TO"))) return false;

            if (IsDropdownSelected(ddlEarningPeriodType, space + earningPeriod + Localize("TYPE"))) return false;
            if (IsDropdownSelected(ddlRedemptionPeriodType, redemptionPeriod + space + Localize("TYPE"))) return false;

            if (!chkSameAsEarningPeriod.Checked)
            {
                if (IsRequired(txtRedemptionPeriodFromDate, redemptionPeriod + space + Localize("FROM_DATE"))) return false;
                if (IsRequired(txtRedemptionPeriodFromTime, redemptionPeriod + space + Localize("FROM_TIME"))) return false;
                if (IsRequired(txtRedemptionPeriodToDate, redemptionPeriod + space + Localize("TO_DATE"))) return false;
                if (IsRequired(txtRedemptionPeriodToTime, Localize("ON_HAND_INVENTORY"))) return false;

                if (IsValidDateTime(txtRedemptionPeriodFromDate, redemptionPeriod + space + Localize("FROM_DATE"))) return false;
                if (IsValidDateTime(txtRedemptionPeriodFromTime, redemptionPeriod + space + Localize("FROM_TIME"))) return false;
                if (IsValidDateTime(txtRedemptionPeriodToDate, redemptionPeriod + space + Localize("TO_DATE"))) return false;
                if (IsValidDateTime(txtRedemptionPeriodToTime, redemptionPeriod + space + Localize("TO_TIME"))) return false;

                DateTime redemptionPeriodFrom = DateTime.Parse(txtRedemptionPeriodFromDate.Text + ' ' + txtRedemptionPeriodFromTime.Text, CultureInfo.InvariantCulture, DateTimeStyles.None);

                DateTime redemptionPeriodTo = DateTime.Parse(txtRedemptionPeriodToDate.Text + ' ' + txtRedemptionPeriodToTime.Text, CultureInfo.InvariantCulture, DateTimeStyles.None);

                if (ValidateDates(redemptionPeriodFrom, redemptionPeriodTo, redemptionPeriod + space + Localize("FROM_LESSTHAN_TO"))) return false;
                if (ValidateDates(earningPeriodFrom, redemptionPeriodTo, redemptionPeriod + space + Localize("NOT_PRIOR_TO") + earningPeriod)) return false;
            }
            return true;
        }

        /// <summary>
        /// Validate Prize Criteria Data Before Save
        /// </summary>
        /// <returns></returns>
        private bool ValidatePrizeCriterias()
        {
            try
            {

                if (IsDropdownSelectedCriteria(ddlCriteriaPrizeName, Localize("PRIZE_NAME")))
                {
                    ShowEventMessage(Localize("SELECT_PRIZE"), false);
                    return false;
                }

                if (EventPrizes == null)
                {
                    bool isPrizeCriteriaExist = EventPrizeStore.Where(x => x.PrizeName.Equals(ddlCriteriaPrizeName.SelectedItem.Text, StringComparison.InvariantCultureIgnoreCase)).Any();
                    if (isPrizeCriteriaExist)
                    {
                        ShowEventMessage(Localize("DUPLICATE_PRIZE_NAME"), false);
                        return false;
                    }
                }
                else
                {
                    if (ViewState["PrizeName"] != null)
                    {
                        if (!ddlCriteriaPrizeName.SelectedItem.Text.Equals(ViewState["PrizeName"].ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            bool isPrizeCriteriaExist = EventPrizeStore.Where(x => x.PrizeName.Equals(ddlCriteriaPrizeName.SelectedItem.Text, StringComparison.InvariantCultureIgnoreCase)).Any();
                            if (isPrizeCriteriaExist)
                            {
                                ShowEventMessage(Localize("DUPLICATE_PRIZE_NAME"), false);
                                return false;
                            }
                        }

                    }
                    else
                    {
                        bool isPrizeCriteriaExist = EventPrizeStore.Where(x => x.PrizeName.Equals(ddlCriteriaPrizeName.SelectedItem.Text, StringComparison.InvariantCultureIgnoreCase)).Any();
                        if (isPrizeCriteriaExist)
                        {
                            ShowEventMessage(Localize("DUPLICATE_PRIZE_NAME"), false);
                            return false;
                        }
                    }
                }

                if (chkCriteriaPrintTemplate.Checked)
                {
                    if (IsDropdownSelected(ddlCriteriaPrintTemplate, Localize("PRINT_TEMPLATE")))
                    {
                        ShowEventMessage(Localize("PRINT_TEMPLATE") + " " + Localize("REQUIRED"), false);
                        return false;
                    }
                }

                if (chkPrintSingleVoucher.Checked)
                {
                    if (IsDropdownSelected(ddlCriteriaPrintTemplate, Localize("PRINT_TEMPLATE")))
                    {
                        ShowEventMessage(Localize("PRINT_TEMPLATE") + " " + Localize("REQUIRED"), false);
                        return false;
                    }
                }

                if (IsRequired(txtCriteriaEventName, Localize("EVENT_NAME"))) return false;
                if (IsRequired(txtCriteriaPrizeDesc, Localize("PRIZE_DESC"))) return false;

                if (Criterias.Where(x => x.Active).Select(x => x.EventCriteriaTypeID).Count() != Criterias.Where(x => x.Active).Select(x => x.EventCriteriaTypeID).Distinct().Count())
                {

                    ShowEventMessage(Localize("SELECT_DIFF_CRITERIA"), false);
                    return false;
                }
                foreach (var criteria in Criterias.Where(x => x.EventCriteriaTypeID == 0))
                {
                    if (criteria.EventCriteriaTypeID == 0)
                    {
                        ShowEventMessage(Localize("SELECT_CRITERIA_TYPE"), false);
                        return false;
                    }
                }

                foreach (var criteria in Criterias.Where(x => string.IsNullOrEmpty(x.ListQuery) && !string.IsNullOrEmpty(x.ToAmount) && x.Active))
                {
                    if (IsValidLong(criteria.FromAmount, Localize("FROM"))) return false;
                    if (IsValidLong(criteria.ToAmount, Localize("TO"))) return false;

                    if (Convert.ToInt64(criteria.FromAmount) > Convert.ToInt64(criteria.ToAmount) && !criteria.EventCriteriaTypeName.Equals(BUCKET, StringComparison.InvariantCultureIgnoreCase))
                    {
                        ShowEventMessage(Localize("FROM_NOT_GREATER_THAN_TO"), false);
                        return false;
                    }
                }

                foreach (var criteria in Criterias.Where(x => !string.IsNullOrEmpty(x.ListQuery) && x.Active))
                {
                    if (IsValidLong(criteria.FromAmount, "From")) return false;
                    if (IsValidLong(criteria.ToAmount, "To")) return false;
                    if (Convert.ToInt64(criteria.FromAmount) == -1)
                    {
                        ShowEventMessage(Localize("PLEASE_SELECT_FROM_OPTION"), false);
                        return false;
                    }
                    if (Convert.ToInt64(criteria.ToAmount) == -1)
                    {
                        ShowEventMessage(Localize("PLEASE_SELECT_TO_OPTION"), false);

                        return false;
                    }
                }

                if (CriteriaDropDown != null && CriteriaDropDown.Tables.Count > 0)
                {
                    foreach (var criteria in Criterias.Where(x => !string.IsNullOrEmpty(x.ListQuery) && x.Active))
                    {
                        DataRow row =
                            CriteriaDropDown.Tables[0].Select("TierID = " + criteria.FromAmount).FirstOrDefault();
                        DataRow row1 = CriteriaDropDown.Tables[0].Select("TierID = " + criteria.ToAmount).FirstOrDefault();
                        if (row != null && row1 != null)
                        {
                            if (Convert.ToInt64(row["SortOrder"]) > Convert.ToInt64(row1["SortOrder"]))
                            {
                                ShowEventMessage(Localize("FROM_TIER_NOT_GREATER_TO_TIER"), false);
                                return false;
                            }
                        }
                        else
                        {
                            ShowEventMessage(Localize("FROM_TIER_NOT_GREATER_TO_TIER"), false);
                            return false;
                        }
                    }
                }

                return Criterias.Where(x => string.IsNullOrEmpty(x.ListQuery) && string.IsNullOrEmpty(x.ToAmount) && x.Active).All(criteria => !IsValidLong(criteria.FromAmount, Localize("FROM")));
            }
            catch (Exception)
            {
                return false;
            }
        }

        #endregion

        #region Search Events Listing
        /// <summary>
        /// Filter Events from Left Panel
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnApplyFilter_Click(object sender, EventArgs e)
        {
            EventDefinitionStore = null;
            EventPrizeStore = null;
            SearchEventDetails();
        }

        /// <summary>
        /// Search Events in Left Panel
        /// </summary>
        private void SearchEventDetails(int skip = 0)
        {
            try
            {
                if (string.IsNullOrEmpty(hidTabName.Value))
                {
                    hidTabName.Value = Tabs.Definition.ToString();
                }

                switch ((Tabs)Enum.Parse(typeof(Tabs), hidTabName.Value))
                {
                    case Tabs.Definition:
                        BindEventDetails(skip);
                        break;
                    case Tabs.Schedule:
                        BindEventDetails(skip);
                        break;
                    case Tabs.PrizeCriteria:
                        BindEventAssociatedPrizes(skip);
                        break;
                    case Tabs.EventList:
                        BindEventDetails(skip);
                        break;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindEventDetails(int skip = 0)
        {
            List<EventDefinitionEntity> lstEventDefinition = new List<EventDefinitionEntity>();           
            lstEventDefinition = GetEventDetails();
            grdEventDetails.DataSource = lstEventDefinition;
            grdEventDetails.DataBind();

        }

        private List<EventDefinitionEntity> GetEventDetails()
        {
            List<EventDefinitionEntity> list = _dal.GetAllEventsWithSchedules(active: true).Where(x => x.Active).OrderBy(x => x.Name).ToList();
            if (txtFilter.Text != "")
                list = list.FindAll(x => x.Name.ToLower().Contains(txtFilter.Text.ToLower()));
            return list;
        }


        private List<EventPrizeEntity> GetEventPrizeList(int skip, int top = 45)
        {
            List<EventPrizeEntity> lstEventPrizeCriterias = _dal.GetEventPrizesWithCriteria(Event.ID, skip: skip, top: top);
            if (txtFilter.Text != "")
                lstEventPrizeCriterias = lstEventPrizeCriterias.FindAll(x => x.PrizeName.ToLower().Contains(txtFilter.Text.ToLower()));

            return lstEventPrizeCriterias;
        }

        /// <summary>
        /// Fill Left Panel With Prizes the user has attached with selected event by defining in criteria tab
        /// </summary>
        private void BindEventAssociatedPrizes(int skip = 0)
        {
            List<EventPrizeEntity> lstEventPrizeCriterias = new List<EventPrizeEntity>();
            lstEventPrizeCriterias = EventPrizeStore;
            if (skip != 0 || !EventPrizeStore.Any())
            {
                var lstPrizeDetails = GetEventPrizeList(skip);
                if (lstPrizeDetails != null && lstPrizeDetails.Any())
                {
                    lstEventPrizeCriterias.AddRange(new List<EventPrizeEntity>(lstPrizeDetails));
                    EventPrizeStore = lstEventPrizeCriterias;
                }
            }
            grdPrizeDetails.DataSource = null;
            grdPrizeDetails.DataSource = lstEventPrizeCriterias;
            grdPrizeDetails.DataBind();
        }
        #endregion

        #region Save/Update/Delete/Cancel Event Defination & Schedule

        protected void btnDefinitionSave_Click(object sender, EventArgs e)
        {
            if (ValidateEventDefinition())
            {
                try
                {
                    var eventDetail = new EventDefinitionEntity
                    {
                        Active = true,
                        CreatedBy = _objGetSessionInfo.LoginName,
                        CreatedDate = DateTime.Now,
                        Description = txtEventDesc.Text,
                        Name = txtEventName.Text,
                        RedemptionSameAsEarning = false,
                        EarningScheduleID = 0
                    };
                    if (Event == null)
                    {
                        long eventDefinitionId = _dal.InsertEventDefinition(eventDetail);
                        if (eventDefinitionId > 0)
                        {
                            ShowEventMessage(Localize("EVENT_SAVE_MSG"));
                            DisplayEventDetail(eventDefinitionId);
                        }
                        else
                        {
                            ShowEventMessage(Localize("EVENT_NOT_SAVE_MSG"), false);
                        }
                    }

                    #region Update Logic

                    else
                    {
                        EventDefinitionEntity entity = _dal.GetAllEventsWithSchedules(Event.ID)[0];
                        if (entity != null)
                            Event = entity;

                        eventDetail.ID = Event.ID;
                        eventDetail.EarningScheduleID = Event.EarningScheduleID;
                        eventDetail.RedemptionScheduleID = Event.RedemptionScheduleID;
                        eventDetail.RedemptionSameAsEarning = Event.RedemptionSameAsEarning;
                        eventDetail.CreatedBy = Event.CreatedBy;
                        eventDetail.CreatedDate = Event.CreatedDate;
                        eventDetail.UpdatedBy = _objGetSessionInfo.LoginName;
                        eventDetail.UpdatedDate = DateTime.Now;
                        _dal.UpdateEventDefinition(eventDetail);
                        ShowEventMessage(Localize("EVENT_UPDATE_SUCCESS_MSG"));
                    }

                    #endregion
                    EventDefinitionStore = null;
                    SearchEventDetails();

                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                    ShowEventMessage(Localize("EVENT_NOT_SAVE_MSG"), false);
                }
            }
        }

        private void ShowEventMessage(string msg, bool isError = true)
        {
            lblErrorMessage.Text = string.Empty;
            switch ((Tabs)Enum.Parse(typeof(Tabs), hidTabName.Value))
            {
                case Tabs.Definition:
                    lblErrorMessage.Text = msg;
                    lblErrorMessage.ForeColor = (isError) ? Color.Green : Color.Red;
                    break;
                case Tabs.Schedule:
                    lblErrorMessage.Text = msg;
                    lblErrorMessage.ForeColor = (isError) ? Color.Green : Color.Red;
                    break;
                case Tabs.PrizeCriteria:
                    lblErrorMessage.Text = msg;
                    lblErrorMessage.ForeColor = (isError) ? Color.Green : Color.Red;
                    break;
                case Tabs.EventList:
                    lblErrorMessage.Text = msg;
                    lblErrorMessage.ForeColor = (isError) ? Color.Green : Color.Red;
                    break;
            }

        }

        protected void btnDefinitionCancel_Click(object sender, EventArgs e)
        {
            ResetEventDetail(pnlDefinitionRight);
            ResetEventDetail(pnlDefinitionLeft);
            ToggleControlsEnabling(pnlDefinitionRight, false);
            ToggleControlsEnabling(pnlDefinitionLeft, false);
            SearchEventDetails();
            Event = null;
            lblErrorMessage.Text = string.Empty;
            btnDefinitionSave.Enabled = btnDefinitionCancel.Enabled = false;
            imgbtnPrintDefinitionPDF.RemoveCssClass("bg-color");
            //hidID.Value = "-1";   hid Usage
        }

        protected void btnScheduleSave_Click(object sender, EventArgs e)
        {
            if (ValidateEventSchedule() && Event != null)
            {
                bool rowNeedsToBeAdded = false;
                try
                {
                    var lstSelectedEarningDays =
                        chkEarningWeekDays.Items.OfType<ListItem>().Where(x => x.Selected).Select(x => x.Text).ToList();
                    var eventDetail = Event;

                    var lstSchedules = new List<EventScheduleEntity>
                    {
                        new EventScheduleEntity
                        {
                            Active = true,
                            CreatedBy = _objGetSessionInfo.LoginName,
                            CreatedDate = DateTime.Now,
                            FromDate =DateTime.Parse(txtEarningPeriodFromDate.Text + ' ' + txtEarningPeriodFromTime.Text, CultureInfo.InvariantCulture, DateTimeStyles.None),
                            ToDate =DateTime.Parse(txtEarningPeriodToDate.Text + ' ' + txtEarningPeriodToTime.Text, CultureInfo.InvariantCulture, DateTimeStyles.None),
                            EventScheduleTypeID = Convert.ToInt64(ddlEarningPeriodType.SelectedValue)
                        }
                    };
                    lstSchedules[0].GetType()
                        .GetProperties()
                        .Join(lstSelectedEarningDays, x => x.Name, y => y, (x, y) => x)
                        .ToList().ForEach(x =>
                        {
                            x.SetValue(lstSchedules[0], true, null);
                        });
                    if (!chkSameAsEarningPeriod.Checked)
                    {
                        var lstSelectedRedemptionDays =
                        chkRedemptionWeekDays.Items.OfType<ListItem>().Where(x => x.Selected).Select(x => x.Text).ToList();
                        lstSchedules.Add(new EventScheduleEntity
                        {
                            Active = true,
                            CreatedBy = _objGetSessionInfo.LoginName,
                            CreatedDate = DateTime.Now,
                            FromDate = DateTime.Parse(txtRedemptionPeriodFromDate.Text + ' ' + txtRedemptionPeriodFromTime.Text, CultureInfo.InvariantCulture, DateTimeStyles.None),
                            ToDate = DateTime.Parse(txtRedemptionPeriodToDate.Text + ' ' + txtRedemptionPeriodToTime.Text, CultureInfo.InvariantCulture, DateTimeStyles.None),
                            EventScheduleTypeID = Convert.ToInt64(ddlRedemptionPeriodType.SelectedValue)
                        });
                        lstSchedules[1].GetType()
                        .GetProperties()
                        .Join(lstSelectedRedemptionDays, x => x.Name, y => y, (x, y) => x)
                        .ToList().ForEach(x =>
                        {
                            x.SetValue(lstSchedules[1], true, null);
                        });
                    }

                    if (!Event.EventSchedules.Any())
                    {
                        eventDetail.ID = Event.ID;
                        eventDetail.UpdatedBy = _objGetSessionInfo.LoginName;
                        eventDetail.UpdatedDate = DateTime.Now;
                        eventDetail.RedemptionSameAsEarning = chkSameAsEarningPeriod.Checked;
                        eventDetail.EventSchedules.AddRange(lstSchedules);
                        _dal.InsertEventSchedule(eventDetail);
                        ShowEventMessage(Localize("EVENT_SCHEDULE_SAVE"));
                    }

                    #region Update Logic

                    else if (Event.EventSchedules.Any())
                    {
                        eventDetail.ID = Event.ID;
                        eventDetail.EarningScheduleID = Event.EarningScheduleID;
                        if (Event.RedemptionSameAsEarning == false && chkSameAsEarningPeriod.Checked == false)
                        {
                            eventDetail.RedemptionScheduleID = Event.RedemptionScheduleID;
                        }
                        else if (Event.RedemptionSameAsEarning && chkSameAsEarningPeriod.Checked == false)
                        {
                            rowNeedsToBeAdded = true;
                        }
                        else if (Event.RedemptionSameAsEarning == false && chkSameAsEarningPeriod.Checked)
                        {
                            eventDetail.RedemptionScheduleID = null;
                            lstSchedules.Add(Event.EventSchedules[1]);
                            lstSchedules[1].Active = false;
                        }
                        eventDetail.CreatedBy = Event.CreatedBy;
                        eventDetail.CreatedDate = Event.CreatedDate;
                        eventDetail.UpdatedBy = _objGetSessionInfo.LoginName;
                        eventDetail.UpdatedDate = DateTime.Now;
                        int index = 0;
                        lstSchedules.ForEach(x =>
                        {
                            x.ID = Event.EventSchedules[index].ID;
                            x.CreatedBy = Event.EventSchedules[index].CreatedBy;
                            x.CreatedDate = Event.EventSchedules[index].CreatedDate;
                            x.UpdatedBy = _objGetSessionInfo.LoginName;
                            x.UpdatedDate = DateTime.Now;
                            if (!rowNeedsToBeAdded) index++;
                        });
                        eventDetail.RedemptionSameAsEarning = chkSameAsEarningPeriod.Checked;
                        eventDetail.EventSchedules = lstSchedules;
                        _dal.UpdateEventSchedules(eventDetail, rowNeedsToBeAdded);
                        ShowEventMessage(Localize("EVENT_SCHEDULE_UPDATE"));
                    }

                    #endregion

                    SearchEventDetails();
                    DisplayEventDetail(Event.ID);
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                    ShowEventMessage(Localize("EVENT_SCHEDULE_NOT_UPDATE"));
                }
            }
        }

        protected void btnScheduleCancel_Click(object sender, EventArgs e)
        {
            ResetEventDetail(pnlScheduleForm);      
            ToggleControlsEnabling(pnlScheduleForm, false);
            ToggleControlsEnabling(pnlSchedule, false);
            SearchEventDetails();
            lblErrorMessage.Text = string.Empty;
            btnScheduleSave.Enabled = btnScheduleCancel.Enabled = false;
            imgbtnPrintSchedulePDF.RemoveCssClass("bg-color");
        }

        protected void btnDeleteEventDetail_Click(object sender, EventArgs e)
        {
            try
            {
                if (Event == null)
                {
                    ShowEventMessage(Localize("SELECT_EVENT_TO_DEL"), false);
                    return;
                }
                switch ((Tabs)Enum.Parse(typeof(Tabs), hidTabName.Value))
                {
                    #region Definition

                    case Tabs.Definition:
                        Event.Active = false;
                        Event.UpdatedBy = _objGetSessionInfo.LoginName;
                        Event.UpdatedDate = DateTime.Now;
                        Event.EventSchedules.ForEach(x =>
                        {
                            x.UpdatedBy = _objGetSessionInfo.LoginName;
                            x.UpdatedDate = DateTime.Now;
                        });
                        _dal.UpdateEventSchedules(Event);
                        //var eventPrizeEntity = _dal.GetEventPrizesWithCriteria(id);   hid Usage
                        var eventPrizeEntity = _dal.GetEventPrizesWithCriteria(Event.ID);
                        if (eventPrizeEntity != null && eventPrizeEntity.Any())
                        {
                            eventPrizeEntity.ToList().ForEach(x =>
                            {
                                x.UpdatedBy = _objGetSessionInfo.LoginName;
                                x.UpdatedDate = DateTime.Now;
                                x.Active = false;
                                x.EventPrizeCriterias.ToList().ForEach(y =>
                                {
                                    y.UpdatedBy = _objGetSessionInfo.LoginName;
                                    y.UpdatedDate = DateTime.Now;
                                    y.Active = false;
                                });
                            });
                            _dal.InsertEventPrizesWithCriteria(eventPrizeEntity[0]);
                            ShowEventMessage(Localize("EVENT_DELETED"));
                            ResetEventDetail(pnlPrizeCriteriaRight);
                            ResetEventDetail(pnlAddCriteria);
                            ToggleControlsEnabling(pnlPrizeCriteriaRight, false);
                            ToggleControlsEnabling(pnlAddCriteria, false);
                        }
                        ShowEventMessage(Localize("EVENT_DELETED"));
                        ResetEventDetail(pnlDefinitionLeft);
                        ResetEventDetail(pnlDefinitionRight);
                        ResetEventDetail(pnlScheduleForm);                   
                        ToggleControlsEnabling(pnlDefinitionLeft, false);
                        ToggleControlsEnabling(pnlDefinitionRight, false);
                        ToggleControlsEnabling(pnlScheduleForm, false);
                        ToggleControlsEnabling(pnlSchedule, false);
                        break;

                    #endregion

                    #region Schedule

                    case Tabs.Schedule:
                        Event.UpdatedBy = _objGetSessionInfo.LoginName;
                        Event.UpdatedDate = DateTime.Now;
                        Event.EarningScheduleID = 0;
                        Event.RedemptionScheduleID = 0;
                        Event.RedemptionSameAsEarning = false;
                        Event.EventSchedules.ForEach(x =>
                        {
                            x.Active = false;
                            x.UpdatedBy = _objGetSessionInfo.LoginName;
                            x.UpdatedDate = DateTime.Now;
                        });
                        _dal.UpdateEventDefinition(Event);
                        _dal.UpdateEventSchedules(Event);
                        ResetEventDetail(pnlScheduleForm);                    
                        ToggleControlsEnabling(pnlScheduleForm, false);
                        ToggleControlsEnabling(pnlSchedule, false);
                        break;

                    #endregion

                    #region Prize Criteria

                    case Tabs.PrizeCriteria:
                        if (EventPrizes == null)
                        {
                            ShowEventMessage(Localize("SELECT_EVENT_FOR_DEL"), false);
                            return;
                        }
                        //var eventPrizeEntity1 = _dal.GetEventPrizesWithCriteria(id);  hid Usage
                        var eventPrizeEntity1 = _dal.GetEventPrizesWithCriteria(Event.ID);
                        if (eventPrizeEntity1 != null && eventPrizeEntity1.Any())
                        {
                            var eventPrize = eventPrizeEntity1.First(x => x.ID == EventPrizes.ID);
                            eventPrize.UpdatedBy = _objGetSessionInfo.LoginName;
                            eventPrize.UpdatedDate = DateTime.Now;
                            eventPrize.Active = false;
                            eventPrize.EventPrizeCriterias.ForEach(x =>
                            {
                                x.UpdatedBy = _objGetSessionInfo.LoginName;
                                x.UpdatedDate = DateTime.Now;
                                x.Active = false;
                            });
                            _dal.InsertEventPrizesWithCriteria(eventPrize);
                            EventPrizes = null;
                            Criterias = null;
                            CriteriaDropDown = null;
                            BindCriteriaGrid(false);
                            ShowEventMessage(Localize("EVENT_PRIZE_DELETED"));
                            ResetEventDetail(pnlPrizeCriteriaRight);
                            ResetEventDetail(pnlAddCriteria);
                            ToggleControlsEnabling(pnlPrizeCriteriaRight, false);
                            ToggleControlsEnabling(pnlAddCriteria, false);
                            btnPrizeCriteriaSave.Enabled = btnPrizeCriteriaCancel.Enabled = false;
                        }
                        else
                        {
                            ShowEventMessage(Localize("NO_SCHEDULE_EXIST"), false);
                        }
                        break;

                    #endregion

                    #region Event List

                    case Tabs.EventList:
                        break;

                        #endregion
                }
                SearchEventDetails();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                ShowEventMessage(Localize("DEL_FAILED_MSG"), false);
            }
        }

        #endregion

        #region Save/Update/Delete/Cancel Event Prize Criteria

        protected void btnPrizeCriteriaSave_OnClick(object sender, EventArgs e)
        {          
            SaveCriteriaGridDataToList();
            if (ValidatePrizeCriterias())
            {
                try
                {
                    if (EventPrizes == null)
                    {
                        var eventPrizeEntity = new EventPrizeEntity
                        {
                            ID = 0,
                            Active = true,
                            CreatedBy = _objGetSessionInfo.LoginName,
                            CreatedDate = DateTime.Now,
                            AllowPrint = chkCriteriaPrintTemplate.Checked,
                            EventDefinitionID = Event.ID,
                            PrintTemplateID =
                            chkCriteriaPrintTemplate.Checked
                                ? Convert.ToInt64(ddlCriteriaPrintTemplate.SelectedValue)
                                : 0,
                            PrizeID = Convert.ToInt64(ddlCriteriaPrizeName.SelectedValue),
                            AllowSingleVoucher = chkPrintSingleVoucher.Checked,
                            EventPrizeCriterias = Criterias
                        };
                        EventPrizes = eventPrizeEntity;
                    }


                    if (EventPrizes != null)
                    {
                        long prizeId;
                        EventPrizes.ID = EventPrizes.ID;
                        EventPrizes.AllowPrint = chkCriteriaPrintTemplate.Checked;
                        EventPrizes.PrintTemplateID = chkCriteriaPrintTemplate.Checked ? Convert.ToInt64(ddlCriteriaPrintTemplate.SelectedValue) : 0;
                        EventPrizes.AllowSingleVoucher = chkPrintSingleVoucher.Checked;
                        EventPrizes.CreatedBy = EventPrizes.CreatedBy;
                        Int64.TryParse(ddlCriteriaPrizeName.SelectedValue, out prizeId);
                        EventPrizes.PrizeID = prizeId;

                        for (int i = 0; i < EventPrizes.EventPrizeCriterias.Count; i++)
                        {
                            EventPrizes.EventPrizeCriterias[i].ID = EventPrizes.EventPrizeCriterias[i].ID;
                            EventPrizes.EventPrizeCriterias[i].EventDefinitionPrizeID = EventPrizes.ID;
                            EventPrizes.EventPrizeCriterias[i].CreatedBy = EventPrizes.EventPrizeCriterias[i].CreatedBy;
                            EventPrizes.EventPrizeCriterias[i].CreatedDate = EventPrizes.EventPrizeCriterias[i].CreatedDate;
                            EventPrizes.EventPrizeCriterias[i].UpdatedBy = _objGetSessionInfo.LoginName;
                            EventPrizes.EventPrizeCriterias[i].UpdatedDate = DateTime.Now;
                        }

                        int insertedFromIndex = 0;
                        if (EventPrizes.EventPrizeCriterias.Count < EventPrizes.EventPrizeCriterias.Count)
                        {

                            insertedFromIndex = EventPrizes.EventPrizeCriterias.Count;
                            for (int i = insertedFromIndex; i < EventPrizes.EventPrizeCriterias.Count; i++)
                            {
                                EventPrizes.EventPrizeCriterias[i].EventDefinitionPrizeID = EventPrizes.ID;
                                EventPrizes.EventPrizeCriterias[i].CreatedBy = _objGetSessionInfo.LoginName;
                                EventPrizes.EventPrizeCriterias[i].CreatedDate = DateTime.Now;
                            }
                        }

                        EventPrizes.EventPrizeCriterias = Criterias.Where(x => x.Active).ToList();
                        long result = _dal.InsertEventPrizesWithCriteria(EventPrizes);
                        imgBtn_OnClick(btnDefineEventPrizeCriteria, null);

                        if (result == 0)
                        {
                            ShowEventMessage(Localize("EVENT_PRIZE_NOT_UPDATED"), false);
                        }
                        else
                        {
                            ShowEventMessage(Localize("EVENT_PRIZE_CRITERIA_SAVE"));
                        }
                    }
                    EventPrizeStore = null;
                    Criterias = null;
                    txtFilter.Text = string.Empty;

                    SearchEventDetails();
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                    ShowEventMessage(Localize("EVENT_NOT_UPDATED"), false);
                }
            }
        }

        protected void btnPrizeCriteriaCancel_OnClick(object sender, EventArgs e)
        {
            try
            {
                Criterias = null;
                EventPrizes = null;
                ResetEventDetail(pnlPrizeCriteriaRight);
                ResetEventDetail(pnlAddCriteria);
                ToggleControlsEnabling(pnlPrizeCriteriaRight, false);
                ToggleControlsEnabling(pnlAddCriteria, false);
                BindEventAssociatedPrizes();
                BindCriteriaGrid(false);
                lblErrorMessage.Text = string.Empty;
                txtCriteriaEventName.Text = Event.Name;
                if (ddlCriteriaPrizeName.Items.Count > 0)
                    ddlCriteriaPrizeName.Items[0].Selected = true;
                ddlCriteriaPrizeName_OnSelectedIndexChanged(ddlCriteriaPrizeName, EventArgs.Empty);
                btnPrizeCriteriaSave.Enabled = btnPrizeCriteriaCancel.Enabled = false;
                imgbtnPrintCriteriaPDF.RemoveCssClass("bg-color");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        #endregion

        #region Grid View Related Events and Custom Methods

        protected override void Render(HtmlTextWriter writer)
        {

            foreach (GridViewRow row in grdEventDetails.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    this.Page.ClientScript.RegisterForEventValidation(grdEventDetails.UniqueID.ToString(), "Select$" + row.RowIndex);

                }
            }
            foreach (GridViewRow row in grdPrizeDetails.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    this.Page.ClientScript.RegisterForEventValidation(grdPrizeDetails.UniqueID.ToString(), "Select$" + row.RowIndex);
                }

            }
            base.Render(writer);

        }

        protected void grdEventDetails_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdEventDetails.PageIndex = e.NewPageIndex;
        }

        protected void grdCriteriaDefinition_OnRowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    var ddlCriteriaType = e.Row.FindControl("ddlCriteriaType") as DropDownList;
                    if (ddlCriteriaType != null)
                    {
                        BindCriteriaTypes(ddlCriteriaType);
                        var ddlCriteriaTypeFrom = e.Row.FindControl("ddlCriteriaTypeFrom") as DropDownList;
                        var txtCriteriaTypeFrom = e.Row.FindControl("txtCriteriaTypeFrom") as TextBox;
                        var ddlCriteriaTypeTo = e.Row.FindControl("ddlCriteriaTypeTo") as DropDownList;
                        var txtCriteriaTypeTo = e.Row.FindControl("txtCriteriaTypeTo") as TextBox;
                        var hidListQuery = e.Row.FindControl("hidListQuery") as HiddenField;
                        if (Criterias != null && e.Row.RowIndex < Criterias.Count)
                        {

                            var prizeCriteriaType =
                                _dal.GetEventPrizeCriteriaType()
                                    .FirstOrDefault(
                                        x => x.ID == Convert.ToInt64(Criterias[e.Row.RowIndex].EventCriteriaTypeID));
                            ddlCriteriaType.SelectedValue = Criterias[e.Row.RowIndex].EventCriteriaTypeID.ToString();
                            var isToVisible = !(ddlCriteriaType.SelectedItem.Text.ToLower().Contains("point"));
                            if (prizeCriteriaType != null)
                            {
                                var status = string.IsNullOrEmpty(prizeCriteriaType.ListQuery);


                                if (ddlCriteriaTypeFrom != null && txtCriteriaTypeFrom != null &&
                                    ddlCriteriaTypeTo != null &&
                                    txtCriteriaTypeTo != null && hidListQuery != null)
                                {

                                    txtCriteriaTypeTo.Text = Criterias[e.Row.RowIndex].ToAmount;
                                    ddlCriteriaTypeTo.Visible = !status && isToVisible;
                                    hidListQuery.Value = prizeCriteriaType.ListQuery;
                                    if (prizeCriteriaType.Name.Equals(BUCKET, StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        txtCriteriaTypeFrom.Visible = !status;
                                        txtCriteriaTypeTo.Visible = !status;
                                        // Bind Bucket views
                                        BindBucketView(ddlCriteriaTypeFrom);
                                        // Set value 
                                        ddlCriteriaTypeFrom.SelectedValue = Criterias[e.Row.RowIndex].FromAmount;
                                        ddlCriteriaTypeFrom.Visible = status;

                                    }
                                    else if (prizeCriteriaType.Name.Equals(MAX_PRIZE_PER_PLAYER, StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        txtCriteriaTypeFrom.Visible = status;
                                        txtCriteriaTypeTo.Visible = ddlCriteriaTypeFrom.Visible = ddlCriteriaTypeFrom.Visible = !status;
                                        txtCriteriaTypeFrom.Text = Criterias[e.Row.RowIndex].FromAmount;
                                    }
                                    else
                                    {
                                        txtCriteriaTypeTo.Visible = status && isToVisible;
                                        txtCriteriaTypeFrom.Text = Criterias[e.Row.RowIndex].FromAmount;
                                        ddlCriteriaTypeFrom.Visible = !status;
                                        txtCriteriaTypeFrom.Visible = status;
                                        if (!status)
                                        {
                                            BindFromTo(ddlCriteriaTypeFrom, prizeCriteriaType.ListQuery);
                                            ddlCriteriaTypeFrom.SelectedValue = Criterias[e.Row.RowIndex].FromAmount;
                                            BindFromTo(ddlCriteriaTypeTo, prizeCriteriaType.ListQuery);
                                            ddlCriteriaTypeTo.SelectedValue = Criterias[e.Row.RowIndex].ToAmount;
                                        }
                                    }


                                }
                            }
                            else
                            {
                                ddlCriteriaType.Items[0].Selected = true;
                                prizeCriteriaType =
                                    _dal.GetEventPrizeCriteriaType()
                                        .FirstOrDefault(
                                            x => x.ID == Convert.ToInt64(ddlCriteriaType.SelectedValue));
                                isToVisible = !(ddlCriteriaType.SelectedItem.Text.ToLower().Contains("point"));
                                if (prizeCriteriaType != null)
                                {
                                    var status = string.IsNullOrEmpty(prizeCriteriaType.ListQuery);
                                    if (ddlCriteriaTypeFrom != null && txtCriteriaTypeFrom != null &&
                                        ddlCriteriaTypeTo != null &&
                                        txtCriteriaTypeTo != null && hidListQuery != null)
                                    {
                                        hidListQuery.Value = prizeCriteriaType.ListQuery;
                                        txtCriteriaTypeFrom.Visible = status;
                                        txtCriteriaTypeTo.Visible = status && isToVisible;
                                        txtCriteriaTypeFrom.Text = string.Empty;
                                        txtCriteriaTypeTo.Text = string.Empty;
                                        ddlCriteriaTypeFrom.Visible = !status;
                                        ddlCriteriaTypeTo.Visible = !status && isToVisible;
                                        if (!status)
                                        {
                                            BindFromTo(ddlCriteriaTypeFrom, prizeCriteriaType.ListQuery);
                                            BindFromTo(ddlCriteriaTypeTo, prizeCriteriaType.ListQuery);
                                        }
                                    }
                                }
                                else
                                {
                                    ddlCriteriaTypeFrom.Visible = false;
                                    ddlCriteriaTypeTo.Visible = false;
                                }
                            }
                            e.Row.Visible = Criterias[e.Row.RowIndex].Active;
                        }
                        else
                        {
                            if (ddlCriteriaType.Items.Count > 0)
                            {
                                ddlCriteriaType.Items[0].Selected = true;
                                var prizeCriteriaType =
                                _dal.GetEventPrizeCriteriaType()
                                    .FirstOrDefault(
                                        x => x.ID == Convert.ToInt64(ddlCriteriaType.SelectedValue));
                                var isToVisible = !(ddlCriteriaType.SelectedItem.Text.ToLower().Contains("point"));
                                if (prizeCriteriaType != null)
                                {
                                    var status = string.IsNullOrEmpty(prizeCriteriaType.ListQuery);
                                    if (ddlCriteriaTypeFrom != null && txtCriteriaTypeFrom != null && ddlCriteriaTypeTo != null &&
                                        txtCriteriaTypeTo != null && hidListQuery != null)
                                    {
                                        hidListQuery.Value = prizeCriteriaType.ListQuery;
                                        txtCriteriaTypeFrom.Visible = status;
                                        txtCriteriaTypeTo.Visible = status && isToVisible;
                                        txtCriteriaTypeFrom.Text = string.Empty;
                                        txtCriteriaTypeTo.Text = string.Empty;
                                        ddlCriteriaTypeFrom.Visible = !status;
                                        ddlCriteriaTypeTo.Visible = !status && isToVisible;
                                        if (!status)
                                        {
                                            BindFromTo(ddlCriteriaTypeFrom, prizeCriteriaType.ListQuery);
                                            BindFromTo(ddlCriteriaTypeTo, prizeCriteriaType.ListQuery);
                                        }
                                    }
                                }
                                else
                                {
                                    ddlCriteriaTypeFrom.Visible = false;
                                    ddlCriteriaTypeTo.Visible = false;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void grdCriteriaDefinition_OnRowDeleting(object sender, GridViewDeleteEventArgs e)
        {           
            if (Criterias != null && e.RowIndex < Criterias.Count)
            {
                Criterias[e.RowIndex].Active = false;
                BindCriteriaGrid(false);
            }
        }

        protected void grdPrizeDetails_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdPrizeDetails.PageIndex = e.NewPageIndex;
        }

        protected void grdEventDetails_SelectedIndexChanged(object sender, EventArgs e)
        {

            #region Permissions Check
            LinkButton imgBtn;
            grdEventDetails.Enabled = grdPrizeDetails.Enabled = true;
            if (_objGroupPermission.AWA_EVENTDEFINITION)
            {
                imgBtn = btnDefineEvent;
            }
            else if (_objGroupPermission.AWA_EVENTSCHEDULE)
            {
                imgBtn = btnDefineEventSchedule;
            }
            else if (_objGroupPermission.AWA_EVENTPRIZEANDCRITERIA)
            {
                imgBtn = btnDefineEventPrizeCriteria;
            }
            else if (_objGroupPermission.AWA_EVENTLISTUPLOAD)
            {
                imgBtn = btnDefineEventList;
            }
            else
            {
                grdEventDetails.Enabled = grdPrizeDetails.Enabled = false;
                lblErrorMessage.Text = Localize("NO_PERMISSION_PAGE");
                return;
            }
            #endregion

            try
            {
                long eventId = 0;
                foreach (GridViewRow row in grdEventDetails.Rows)
                {
                    if (row.RowIndex == grdEventDetails.SelectedIndex)
                    {
                        row.BackColor = ColorTranslator.FromHtml("#D3D3D3");
                        row.ToolTip = string.Empty;
                        long.TryParse((row.Cells[0].FindControl("hdnID") as HiddenField).Value, out eventId);
                    }
                    else
                    {
                        row.BackColor = ColorTranslator.FromHtml("#ffffff");
                    }
                }
                if (eventId > 0)
                {
                    ViewState["EventId"] = eventId;
                    //Reset Messages
                    ShowEventMessage(string.Empty);
                    ToggleControlsEnabling(pnlDefinitionLeft, true);
                    ToggleControlsEnabling(pnlDefinitionRight, true);
                    EventPrizes = null;
                    Criterias = null;
                    BindCriteriaGrid(false);
                    ResetEventDetail(pnlPrizeCriteriaRight);
                    ToggleControlsEnabling(pnlPrizeCriteriaRight, false);
                    ToggleControlsEnabling(pnlAddCriteria, false);
                    DisplayEventDetail(Convert.ToInt64(eventId));
                    BindInvitedPlayers(Convert.ToInt64(eventId));
                    BindAssociatedGroups(Convert.ToInt64(eventId));
                    GroupModelsForPrizesInDB = _selectedGroups;
                    btnDefinitionSave.Enabled = true;
                    btnDefinitionCancel.Enabled = true;
                    radBtnAccessType.SelectedValue = "1";
                    divAddRemoveGroups.Attributes.Add("style", "display:''");
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void grdEventDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var lblEventName = e.Row.FindControl("lblEventName") as Label;
                if (lblEventName.Text.Length > 22)
                {
                    lblEventName.ToolTip = lblEventName.Text;
                    lblEventName.Text = lblEventName.Text.Substring(0, 22) + GlobalConstants.READ_MORE_DOT;
                }
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(grdEventDetails, "Select$" + e.Row.RowIndex);
            }
        }

        protected void grdEventDetails_PageIndexChanged(object sender, EventArgs e)
        {
            int skip = 0;
            grdEventDetails.SelectedIndex = -1;
            if (grdEventDetails.PageIndex + 1 == grdEventDetails.PageCount)
            {
                skip = grdEventDetails.PageSize * grdEventDetails.PageCount * ((grdEventDetails.PageIndex + 1) / grdEventDetails.PageCount);
            }
            SearchEventDetails(skip);
        }

        #endregion

        #region Tab Switch

        protected void imgBtn_OnClick(object sender, EventArgs e)
        {
            var imgBtn = (LinkButton)sender;
            #region Hide All Panels
            pnlDefinition.Visible = false;
            pnlDefinitionCommand.Visible = false;

            pnlSchedule.Visible = false;
            pnlScheduleCommand.Visible = false;

            pnlPrizeCriteria.Visible = false;
            pnlPrizeCreteriaCmd.Visible = false;

            pnlList.Visible = false;
            pnlListCmd.Visible = false;
            #endregion
            ShowEventMessage(string.Empty);
            string errorMsg = Localize("SELECT_EVENT_FIRST");

            grdEventDetails.Visible = true;
            grdPrizeDetails.Visible = false;
            pnlListTab.Visible = false;

            if (Event != null)
                DisplayEventDetail(Convert.ToInt64(Event.ID));

            switch (imgBtn.ID)
            {
                case "btnDefineEvent":
                    if (_objGroupPermission.AWA_EVENTDEFINITION)
                    {
                        btnAddEventDetail.ToolTip = Localize("ADD_EVENT");
                        pnlDefinition.Visible = _objGroupPermission.AWA_EVENTDEFINITION;
                        btnAddEventDetail.Enabled = _objGroupPermission.AWA_EVENTDEFINITION;
                        ResetTab();
                        btnDefineEvent.AddCssClass("active");
                        hidTabName.Value = Tabs.Definition.ToString();
                    }
                    else if (_objGroupPermission.AWA_EVENTSCHEDULE)
                    {
                        pnlSchedule.Visible = true;
                        pnlScheduleCommand.Visible = true;
                        lblErrorMessage.Text = errorMsg;
                    }
                    else if (_objGroupPermission.AWA_EVENTPRIZEANDCRITERIA)
                    {
                        pnlPrizeCriteria.Visible = true;
                        pnlPrizeCreteriaCmd.Visible = true;
                        lblErrorMessage.Text = errorMsg;
                    }
                    else if (_objGroupPermission.AWA_EVENTLISTUPLOAD)
                    {
                        pnlList.Visible = true;
                        pnlListCmd.Visible = true;
                        ShowEventMessage(errorMsg, false);

                    }
                    else
                    {
                        grdEventDetails.Enabled = grdPrizeDetails.Enabled = false;
                        ShowEventMessage(Localize("NO_PERMISSION_PAGE"), false);
                    }
                    break;
                case "btnDefineEventSchedule":
                    if (Event != null)
                    {
                        btnAddEventDetail.ToolTip = Localize("ADD_EVENT_SCHEDULE");
                        pnlSchedule.Visible = true;
                        pnlScheduleCommand.Visible = true;
                        btnAddEventDetail.Enabled = _objGroupPermission.AWA_EVENTSCHEDULE;
                        ResetTab();
                        btnDefineEventSchedule.AddCssClass("active");
                        hidTabName.Value = Tabs.Schedule.ToString();
                    }
                    else
                    {
                        pnlDefinition.Visible = true;
                        pnlDefinitionCommand.Visible = true;
                        ShowEventMessage(errorMsg, false);
                    }

                    break;
                case "btnDefineEventPrizeCriteria":
                    if (Event != null)
                    {
                        txtCriteriaEventName.Attributes.Add("disabled", "disabled");
                        txtCriteriaPrizeDesc.Attributes.Add("disabled", "disabled");
                        btnAddEventDetail.ToolTip = Localize("ADD_EVENT_PRIZE"); ;
                        pnlPrizeCriteria.Visible = true;
                        pnlPrizeCreteriaCmd.Visible = true;
                        btnAddEventDetail.Enabled = _objGroupPermission.AWA_EVENTPRIZEANDCRITERIA;
                        ResetTab();
                        btnDefineEventPrizeCriteria.AddCssClass("active");
                        txtCriteriaEventName.Text = Event.Name;
                        hidTabName.Value = Tabs.PrizeCriteria.ToString();
                        grdEventDetails.Visible = false;
                        grdPrizeDetails.Visible = true;
                        BindCriteriaGrid(false);
                    }
                    else
                    {
                        pnlDefinition.Visible = true;
                        pnlDefinitionCommand.Visible = true;
                        ShowEventMessage(errorMsg, false);
                    }
                    break;
                case "btnDefineEventList":
                    pnlListTab.Visible = true;
                    if (Event != null)
                    {
                        btnAddEventDetail.ToolTip = string.Empty;
                        pnlList.Visible = true;
                        pnlListCmd.Visible = true;
                        ResetTab();
                        btnDefineEventList.AddCssClass("active");
                        hidTabName.Value = Tabs.EventList.ToString();
                        BindInvitedPlayers(Event.ID);
                        BindAssociatedGroups(Event.ID);
                        radBtnAccessType.SelectedValue = "1";
                        divAddRemoveGroups.Attributes.Add("style", "display:''");
                    }
                    else
                    {
                        pnlDefinition.Visible = true;
                        pnlDefinitionCommand.Visible = true;
                        ShowEventMessage(errorMsg, false);
                    }

                    break;
            }
        }

        private void ResetTab()
        {
            btnDefineEvent.RemoveCssClass("active");
            btnDefineEventSchedule.RemoveCssClass("active");
            btnDefineEventPrizeCriteria.RemoveCssClass("active");
            btnDefineEventList.RemoveCssClass("active");
            lblErrorMessage.Text = string.Empty;
        }

        #endregion

        #region Other Events

        protected void btnAddEventDetail_Click(object sender, EventArgs e)
        {
            #region Hide All Panels

            pnlDefinition.Visible = false;
            pnlDefinitionCommand.Visible = false;

            pnlSchedule.Visible = false;
            pnlScheduleCommand.Visible = false;

            pnlPrizeCriteria.Visible = false;
            pnlPrizeCreteriaCmd.Visible = false;

            pnlList.Visible = false;
            pnlListCmd.Visible = false;

            #endregion
            #region Permissions Check

            LinkButton imgBtn;
            grdEventDetails.Enabled = grdPrizeDetails.Enabled = true;
            if (_objGroupPermission.AWA_EVENTDEFINITION)
            {
                imgBtn = btnDefineEvent;
            }
            else if (_objGroupPermission.AWA_EVENTSCHEDULE)
            {
                imgBtn = btnDefineEventSchedule;
            }
            else if (_objGroupPermission.AWA_EVENTPRIZEANDCRITERIA)
            {
                imgBtn = btnDefineEventPrizeCriteria;
            }
            else if (_objGroupPermission.AWA_EVENTLISTUPLOAD)
            {
                imgBtn = btnDefineEventList;
            }
            else
            {
                grdEventDetails.Enabled = grdPrizeDetails.Enabled = false;
                lblErrorMessage.Text =  "You don't have access to Page";
                return;
            }
            #endregion
            ViewState["EventName"] = null;
            ViewState["PrizeName"] = null;
            if (string.IsNullOrEmpty(hidTabName.Value))
            {
                hidTabName.Value = Tabs.Definition.ToString();
            }
            switch ((Tabs)Enum.Parse(typeof(Tabs), hidTabName.Value))
            {
                case Tabs.Definition:
                    Event = null;
                    if (!_objGroupPermission.AWA_EVENTDEFINITION) imgBtn_OnClick(imgBtn, null);
                    pnlDefinition.Visible = true;
                    pnlDefinitionCommand.Visible = true;
                    ResetEventDetail(pnlDefinitionLeft);
                    ResetEventDetail(pnlDefinitionRight);
                    ToggleControlsEnabling(pnlDefinitionLeft, true);
                    ToggleControlsEnabling(pnlDefinitionRight, true);
                    lblErrorMessage.Text = string.Empty;
                    btnDefinitionSave.Enabled = true;
                    btnDefinitionCancel.Enabled = true;
                    imgbtnPrintDefinitionPDF.AddCssClass("bg-color");
                    break;
                case Tabs.Schedule:
                    if (!_objGroupPermission.AWA_EVENTSCHEDULE) imgBtn_OnClick(imgBtn, null);
                    pnlSchedule.Visible = true;
                    pnlScheduleCommand.Visible = true;
                    if (Event != null)
                    {
                        ResetEventDetail(pnlScheduleForm);                     
                        ToggleControlsEnabling(pnlScheduleForm, true);
                        ToggleControlsEnabling(pnlSchedule, true);
                        lblErrorMessage.Text = string.Empty;
                        btnScheduleSave.Enabled = true;
                        btnScheduleCancel.Enabled = true;
                        imgbtnPrintSchedulePDF.AddCssClass("bg-color");
                    }
                    else
                    {
                        ShowEventMessage(Localize("SELECT_EVENT_FIRST"), false);
                    }
                    break;
                case Tabs.PrizeCriteria:
                    if (!_objGroupPermission.AWA_EVENTPRIZEANDCRITERIA) imgBtn_OnClick(imgBtn, null);
                    pnlPrizeCriteria.Visible = true;
                    pnlPrizeCreteriaCmd.Visible = true;
                    if (Event != null)
                    {
                        EventPrizes = null;
                        Criterias = null;
                        CriteriaDropDown = null;
                        ResetEventDetail(pnlPrizeCriteriaRight);
                        ToggleControlsEnabling(pnlPrizeCriteriaRight, true);
                        ToggleControlsEnabling(pnlAddCriteria, true);
                        txtCriteriaEventName.Text = Event.Name;
                        BindCriteriaGrid(false);
                        BindPrizes(isActive: true);
                        imgbtnPrintCriteriaPDF.AddCssClass("bg-color");
                        btnPrizeCriteriaSave.Visible = true;
                        ShowEventMessage(string.Empty);
                        btnPrizeCriteriaSave.Enabled = true;
                        btnPrizeCriteriaCancel.Enabled = true;
                        ddlCriteriaPrizeName.SelectedValue = "0";
                        ddlCriteriaPrizeName.Enabled = true;
                    }
                    else
                    {
                        ShowEventMessage(Localize("SELECT_EVENT_FIRST"), false);
                    }
                    break;
                case Tabs.EventList:
                    if (!_objGroupPermission.AWA_EVENTLISTUPLOAD) imgBtn_OnClick(imgBtn, null);
                    pnlList.Visible = true;
                    pnlListCmd.Visible = true;
                    if (Event != null)
                    {
                        imgbtnPrintListPDF.AddCssClass("bg-color");
                    }
                    else
                    {
                        ShowEventMessage(Localize("SELECT_EVENT_FIRST"), false);
                    }
                    break;
            }
        }

        protected void ddlPeriodType_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            var ddlPeriodType = sender as DropDownList;
            if (ddlPeriodType != null)
            {
                if (ddlPeriodType.SelectedValue == "2")
                {
                    switch (ddlPeriodType.ID)
                    {
                        case "ddlEarningPeriodType":
                            BindDaysOfWeek(chkEarningWeekDays);
                            break;
                        case "ddlRedemptionPeriodType":
                            BindDaysOfWeek(chkRedemptionWeekDays);
                            break;
                    }
                }
                else
                {
                    BindDaysOfWeek(chkEarningWeekDays);
                    BindDaysOfWeek(chkRedemptionWeekDays);
                }
            }
        }

        protected void ddlCriteriaPrizeName_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCriteriaPrizeName.SelectedIndex > -1)
            {
                var prizeDetail =
                    _awardsPrizeDetailDal.GetPrizeDetailList(Convert.ToInt64(ddlCriteriaPrizeName.SelectedValue));
                if (prizeDetail.Any())
                {
                    txtCriteriaPrizeDesc.Text = prizeDetail[0].Description;
                }
            }
        }

        protected void imgBtnAddCriteria_OnClick(object sender, EventArgs e)
        {           
            SaveCriteriaGridDataToList();
            BindCriteriaGrid();
            ddlCriteriaPrizeName.Enabled = true;
        }

        protected void ddlCriteriaType_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            var ddlCriteriaType = sender as DropDownList;
            if (ddlCriteriaType != null && ddlCriteriaType.SelectedIndex != -1)
            {
                var index = ((GridViewRow)(((DropDownList)sender).Parent.Parent)).RowIndex;
                var row = grdCriteriaDefinition.Rows[index];
                var ddlCriteriaTypeFrom = row.FindControl("ddlCriteriaTypeFrom") as DropDownList;
                var txtCriteriaTypeFrom = row.FindControl("txtCriteriaTypeFrom") as TextBox;
                var ddlCriteriaTypeTo = row.FindControl("ddlCriteriaTypeTo") as DropDownList;
                var txtCriteriaTypeTo = row.FindControl("txtCriteriaTypeTo") as TextBox;
                var hidListQuery = row.FindControl("hidListQuery") as HiddenField;
                if (ddlCriteriaType.SelectedValue != "0")
                {
                    var prizeCriteriaType =
                        _dal.GetEventPrizeCriteriaType().First(x => x.ID == Convert.ToInt64(ddlCriteriaType.SelectedValue));
                    var isToVisible = !ddlCriteriaType.SelectedItem.Text.ToLower().Contains("point");
                    var status = string.IsNullOrEmpty(prizeCriteriaType.ListQuery);
                    hidListQuery.Value = prizeCriteriaType.ListQuery;
                    // Bind Bucket Views on Bucket selection
                    if (ddlCriteriaType.SelectedItem.Text.Equals(BUCKET, StringComparison.InvariantCultureIgnoreCase))
                    {
                        txtCriteriaTypeFrom.Visible = ddlCriteriaTypeTo.Visible = false;
                        txtCriteriaTypeTo.Visible = !status && isToVisible;
                        ddlCriteriaTypeFrom.Visible = status;
                        BindBucketView(ddlCriteriaTypeFrom);
                    }
                    else if (ddlCriteriaType.SelectedItem.Text.Equals(MAX_PRIZE_PER_PLAYER, StringComparison.InvariantCultureIgnoreCase))
                    {
                        ddlCriteriaTypeTo.Visible = ddlCriteriaTypeFrom.Visible = txtCriteriaTypeTo.Visible = !status;
                        txtCriteriaTypeFrom.Visible = status;
                    }
                    else if (ddlCriteriaTypeFrom != null && txtCriteriaTypeFrom != null && ddlCriteriaTypeTo != null && txtCriteriaTypeTo != null && hidListQuery != null)
                    {
                        txtCriteriaTypeFrom.Visible = status;
                        txtCriteriaTypeTo.Visible = status && isToVisible;
                        ddlCriteriaTypeFrom.Visible = !status;
                        ddlCriteriaTypeTo.Visible = !status && isToVisible;
                        if (!status)
                        {
                            BindFromTo(ddlCriteriaTypeFrom, prizeCriteriaType.ListQuery);
                            BindFromTo(ddlCriteriaTypeTo, prizeCriteriaType.ListQuery);
                        }
                    }
                }
                else
                {
                    txtCriteriaTypeFrom.Visible = false;
                    txtCriteriaTypeTo.Visible = false;
                    ddlCriteriaTypeFrom.Visible = false;
                    ddlCriteriaTypeTo.Visible = false;
                    hidListQuery.Value = "0";

                }
            }
        }


        #endregion

        #region All About Popups & Event Lists
        /// <summary>
        /// Bulk Upload Player to Invitation List
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void imgBtnAccessListSave_OnClick(object sender, EventArgs e)
        {
            try
            {
                lblErrorMessage.Text = String.Empty;
                bool _Deceased = false, _MergeVictim = false, _TempPlayer = false, _Archived = false, archiveSuccess=false, archiveError=false;
                long PlayerID = 0, PlayerCounts = -1;

                var objDictionary = InvitedPlayers;
                if (radBtnAccessType.Items.OfType<ListItem>().Count(x => x.Selected) <= 0)
                {
                    lblErrorMessage.Text = Localize("SELECT_ACCESS_TYPE");
                    lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                    ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1", "PopDialog('#dialogAddAccesspage');", true);
                    return;
                }
                
                if (fuAddAccessList.HasFile)
                {
                    if (radBtnAccessType.SelectedValue == "1" && IsGroupChanged())
                    {
                        SaveGroups(Event.ID);
                        _savedGroups = _selectedGroups;
                    }
                    string filePath = "~/Uploads/" + fuAddAccessList.FileName;
                    string path = Server.MapPath(filePath);
                    fuAddAccessList.SaveAs(path);
                    string[] playerIds = { };
                    if (fuAddAccessList.FileName.EndsWith("csv"))
                    {
                        playerIds = File.ReadAllLines(path);
                    }
                    else if (fuAddAccessList.FileName.EndsWith("xlsx"))
                    {
                        var response = ValidateFile(path);
                        var message = response.Item1;
                        if (message.Length == 0)
                        {
                            var dsFileContent = response.Item2;
                            DataTable dtPlayerIds = dsFileContent.Tables.Count > 0 ? dsFileContent.Tables[0] : null;

                            if (dtPlayerIds != null && dtPlayerIds.Rows.Count > 0)
                            {
                                int index = 0;
                                playerIds = new string[dtPlayerIds.Rows.Count];
                                foreach (DataRow row in dtPlayerIds.Rows)
                                {
                                    playerIds[index] = row["PlayerId"].ToString();
                                    index++;
                                }
                            }

                        }
                        else
                        {
                            lblErrorMessage.Text = Localize("ENTER_PLAYER_ID");
                            lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                    else
                    {
                        lblErrorMessage.Text = Localize("SELECT_CSV_XLSX_FILE");
                        lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                        ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1", "PopDialog('#dialogAddAccesspage');", true);
                        return;
                    }

                    if (objDictionary == null)
                    {
                        objDictionary = new Dictionary<string, EventDefinitionInvitedEntity>();
                    }

                    foreach (var playerId in playerIds)
                    {
                        PlayerID = _dal.GetPlayerID(playerId.Trim());
                        if (PlayerID != 0)
                        {
                            PlayerCounts = _dal.CheckPlayerCounts(txtPlayerId.Text.Trim(), Event.ID);
                            if (PlayerCounts == 0)
                            {
                                
                                PlayerManager objPM = new PlayerManager();
                                MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                                PlayerRestriction playerRestriction = PlayerRestriction(PlayerID, PropertyId, Restrictions.IssuePrize, _objGroupPermission.DAPOVERRIDE);
                                _Deceased = objPM.PlayerDeceased(PlayerID);
                                _TempPlayer = objPM.IsTempPlayer(PlayerID);
                                _MergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(PlayerID);
                                _Archived = objPM.PlayerArchived(PlayerID);
                                if (_Archived)
                                {
                                    archiveError = true;
                                }
                                if (!_TempPlayer && !playerRestriction.IsRestricted && !_Deceased && !_MergeVictim && !_Archived)
                                {
                                    if (!objDictionary.ContainsKey(playerId.Trim()))
                                    {
                                        archiveSuccess = true;
                                        objDictionary.Add(playerId.Trim(), new EventDefinitionInvitedEntity
                                        {
                                            Blacklist = radBtnAccessType.SelectedValue != "1",
                                            EventDefinitionID = Event.ID,
                                            UniversalPlayerID = playerId.Trim()
                                        });
                                    }
                                    else
                                    {
                                        objDictionary[playerId.Trim()] = new EventDefinitionInvitedEntity
                                        {
                                            Blacklist = radBtnAccessType.SelectedValue != "1",
                                            EventDefinitionID = Event.ID,
                                            UniversalPlayerID = playerId.Trim()
                                        };
                                    }
                                }
                            }
                        }
                    }

                    if (objDictionary.Any())
                    {
                        long id = _dal.InsertEventInvitations(objDictionary);
                        if (id == 0)
                        {
                            lblErrorMessage.Text = Localize("NOT_SAVED");
                            lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                            ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1",
                                "PopDialog('#dialogAddAccesspage');", true);
                        }
                        
                        else
                        {
                            if (archiveSuccess && _Archived)
                            {
                                ShowEventMessage(Localize("UPLOAD_ERROR"), false);
                            }
                            else if (archiveSuccess && archiveError)
                            {
                                ShowEventMessage(Localize("UPLOAD_ERROR"), false);
                            }
                            else
                            {
                                ShowEventMessage(Localize("EVENT_SAVED_SUCCESS_MSG"));
                                BindInvitedPlayers(Event.ID);
                            }
                            ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1",
                                "dismissPop();", true);                            
                        }
                    }
                    else
                    {

                        if (_Archived)
                        {
                            lblErrorMessage.Text = Localize("ARCHIVE_NOT_ALLOW");
                            lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                        }
                        else
                        {
                            lblErrorMessage.Text = Localize("NO_DATA_INTO_LIST");
                            lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                        }
                            ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1",
                                           "PopDialog('#dialogAddAccesspage');", true);
                        
                    }
                }
                else
                {
                    if (radBtnAccessType.SelectedValue == "1" && IsGroupChanged())
                    {
                        SaveGroups(Event.ID);
                        _savedGroups = _selectedGroups;
                        ShowEventMessage(Localize("EVENT_SAVED_SUCCESS_MSG"));
                    }
                    else
                    {
                        lblErrorMessage.Text = Localize("SELECT_FILE");
                        lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                lblErrorMessage.Text = Localize("TRY_AGAIN");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Add Single Player to Invitation List
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void imgBtnAddPlayerSave_OnClick(object sender, EventArgs e)
        {
            try
            {
                lblErrorMessage.Text = string.Empty;
                lblErrorMessage.ForeColor = Color.Red;

                bool _Deceased = false, _MergeVictim = false, _TempPlayer = false, _Archived = false;
                long PlayerID = 0, PlayerCounts = -1;
                string externalPlayerID = string.Empty;

                if (string.IsNullOrEmpty(txtPlayerId.Text))
                {
                    lblErrorMessage.Text = Localize("PLAYER_ID_REQUIRED");
                    return;
                }

                var entity = new EventDefinitionInvitedEntity
                {
                    Blacklist = radBtnAccessType.SelectedValue != "1",
                    EventDefinitionID = Event.ID,
                    UniversalPlayerID = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtPlayerId.Text.Trim(), out externalPlayerID)
                };
                //GetPlayerID, CheckPlayerCounts
                PlayerID = _dal.GetPlayerID(txtPlayerId.Text.Trim());
                if (PlayerID != 0)
                {
                    PlayerCounts = _dal.CheckPlayerCounts(txtPlayerId.Text.Trim(), Event.ID);
                    txtPlayerId.Text = string.Empty;
                    if (PlayerCounts == 0)
                    {
                        PlayerManager objPM = new PlayerManager();
                        PlayerRestriction playerRestriction = PlayerRestriction(PlayerID, PropertyId, Restrictions.IssuePrize, _objGroupPermission.DAPOVERRIDE);
                        _Deceased = objPM.PlayerDeceased(PlayerID);
                        _TempPlayer = objPM.IsTempPlayer(PlayerID);
                        _Archived = objPM.PlayerArchived(PlayerID);
                        MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                        _MergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(PlayerID);
                                          
                        if (!_TempPlayer && !playerRestriction.IsRestricted && !_Deceased && !_MergeVictim && !_Archived)
                        {
                            long id = _dal.InsertEventInvitations(new Dictionary<string, EventDefinitionInvitedEntity> { { entity.UniversalPlayerID, entity } });

                            if (id == 0)
                            {
                                lblErrorMessage.Text = Localize("PLAYER_ADDED_FAILED");
                            }
                            else
                            {
                                ShowEventMessage(Localize("PLAYER_ADDED_SUCCESS"));
                                ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1",
                                               "dismissPop();", true);
                                BindInvitedPlayers(Event.ID);
                            }
                        }
                        else
                        {
                            string message = string.Empty;
                            if (_MergeVictim || _Deceased || _TempPlayer )
                            {
                                message = GlobalConstants.FUNCTIONNOTALLOWED;
                            }
                            if (_Archived)
                            {
                                message = GlobalConstants.FUNCTIONARCHIVENOTALLOWED;
                            }
                            
                            else if (playerRestriction.IsRestricted)
                            {
                                message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan != null ? playerRestriction.ExclusionPlan.ExclusionPlanName : string.Empty);
                            }
                            lblErrorMessage.Text = message;
                        }
                    }
                    else
                    {
                        lblErrorMessage.Text = Localize("PLAYER_ALREADY_EXIST");
                    }
                }
                else
                    lblErrorMessage.Text = Localize("PLAYER_DOES_NOT_EXIST");
            }
            catch (Exception ex)
            {
                lblErrorMessage.Text = Localize("SOMETHING_WRONG");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Delete All Associated Players with selected Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void imgBtnClearInvitationList_OnClick(object sender, EventArgs e)
        {
            _dal.DeleteAllEventInvitations(Event.ID);
            lblErrorMessage.Text = Localize("LIST_CLEARED");
            BindInvitedPlayers(Event.ID);
            BindAssociatedGroups(Event.ID);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAlertModalPopup');", true);
        }

        /// <summary>
        /// Search X-Player associated with this Event, by Universal PlayerID
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void imgBtnFindPlayers_OnClick(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFindPlayerId.Text))
            {
                lblErrorMessage.Text = Localize("PLAYER_ID_REQUIRED");
                lblErrorMessage.ForeColor = Color.Red;
                return;
            }
            string externalPlayerID = string.Empty;
            string universalPlayerID = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtFindPlayerId.Text.Trim(), out externalPlayerID);
            DataSet ds = _dal.GetPlayerListStatus(Event.ID, universalPlayerID);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                lblErrorMessage.Text = ds.Tables[0].Rows[0]["FullName"] + "  " + (Convert.ToBoolean(ds.Tables[0].Rows[0]["Blacklist"]) ? "Excluded List" : "Included List");
            }
            else
            {
                lblErrorMessage.Text = Localize("NO_PLAYER_INTO_LIST");
            }
            updPlayerList.Update();
        }

        #endregion


        #region Prize Details grid events       
        protected void grdPrizeDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(grdPrizeDetails, "Select$" + e.Row.RowIndex);
            }
        }

        protected void grdPrizeDetails_PageIndexChanged(object sender, EventArgs e)
        {
            int skip = 0;
            grdPrizeDetails.SelectedIndex = -1;
            if (grdPrizeDetails.PageIndex + 1 == grdPrizeDetails.PageCount)
            {
                skip = grdPrizeDetails.PageSize * grdPrizeDetails.PageCount * ((grdPrizeDetails.PageIndex + 1) / grdPrizeDetails.PageCount);
            }
            BindEventAssociatedPrizes(skip);
        }

        protected void grdPrizeDetails_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {
                long prizeId = 0;
                foreach (GridViewRow row in grdPrizeDetails.Rows)
                {
                    if (row.RowIndex == grdPrizeDetails.SelectedIndex)
                    {
                        row.BackColor = ColorTranslator.FromHtml("#D3D3D3");
                        row.ToolTip = string.Empty;
                        long.TryParse((row.Cells[0].FindControl("hdnID") as HiddenField).Value, out prizeId);
                    }
                    else
                    {
                        row.BackColor = ColorTranslator.FromHtml("#ffffff");
                    }
                }
                if (prizeId > 0)
                {
                    //Reset Messages
                    lblErrorMessage.Text = string.Empty;
                    ToggleControlsEnabling(pnlPrizeCriteriaRight, true);
                    ToggleControlsEnabling(pnlAddCriteria, true);
                    DisplayEventPrizeDetail(Convert.ToInt64(prizeId));
                    btnPrizeCriteriaSave.Visible = true;
                    ddlCriteriaPrizeName.Enabled = true;
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }

        #endregion

        protected void lbDownloadSampleXls_Click(object sender, EventArgs e)
        {
            try
            {
                Response.ContentType = "application/vnd.ms-excel";
                Response.AppendHeader("Content-Disposition", "attachment; filename=PlayerListSample.xlsx");
                Response.TransmitFile(Server.MapPath("~/SampleDownloads/Event/PlayerListSample.xlsx"));
                Response.End();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private Tuple<StringBuilder, DataSet> ValidateFile(string filePath)
        {
            string strExtension = string.Empty;
            StringBuilder message = new StringBuilder();
            DataSet dsFileContent = new DataSet();
            strExtension = Path.GetExtension(filePath);

            string path = Server.MapPath(@"Uploads");
            string actualFileName = Path.GetFileName(filePath);
            string saveFileName = Guid.NewGuid().ToString();
            string completeFilePath = Path.Combine(path, saveFileName + strExtension);
            fuAddAccessList.SaveAs(completeFilePath);
            dsFileContent = ExcelAsDataSet(completeFilePath);
            File.Delete(completeFilePath);
            if (dsFileContent == null || dsFileContent.Tables.Count == 0 || dsFileContent.Tables[0] == null || dsFileContent.Tables[0].Rows.Count == 0)
            {
                message.Append((string)GetLocalResourceObject("INVALID_UPLOADED_FILE"));
            }
            else if (dsFileContent.Tables[0].Columns.Count != 1)
            {
                message.Append((string)GetLocalResourceObject("NUMBER_OF_COLUMNS_ARE_INVALID"));
            }
            else if (dsFileContent.Tables[0].Columns[0].ColumnName.Trim() != "PlayerId")
            {
                message.Append((string)GetLocalResourceObject("PLAYER_ID_MISSED"));
            }

            return Tuple.Create(message, dsFileContent);
        }

        /// <summary>
        /// Converts Excel To DataSet.
        /// </summary>
        /// <param name="fileName">Excel File Name</param>
        /// <returns>DataSet</returns>
        private DataSet ExcelAsDataSet(string fileName)
        {
            Excel.IExcelDataReader excelReader = null;
            if (fileName.ToLower().EndsWith(".xlsx"))
            {
                FileStream stream = File.Open(fileName, FileMode.Open, FileAccess.Read);
                excelReader = Excel.ExcelReaderFactory.CreateOpenXmlReader(stream);
            }
            DataSet result = null;

            if (excelReader != null)
            {
                excelReader.IsFirstRowAsColumnNames = true;
                result = excelReader.AsDataSet();
            }

            if (result != null)
            {
                foreach (DataTable table in result.Tables)
                {
                    foreach (DataRow row in table.Rows)
                    {
                        if (string.IsNullOrEmpty(row.ItemArray[0].ToString()))
                        {
                            row.Delete();
                        }
                    }
                }

                for (int i = 0; i < result.Tables.Count; i++)
                {
                    result.Tables[i].AcceptChanges();
                }
            }
            return result;
        }

        protected void ddlCriteriaPrizeName_DataBound(object sender, EventArgs e)
        {
            DropDownList ddl = (DropDownList)sender;
            if (ddl != null)
            {
                foreach (ListItem li in ddl.Items)
                {
                    li.Attributes["title"] = li.Text;
                    if (li.Text.Length > 20)
                    {
                        li.Text = li.Text.Substring(0, 20);
                    }

                }
            }
        }

        #region Player Restrictions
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
        private void ClearEarningRedemptionText()
        {
            txtEarningPeriodFromDate.Text = string.Empty;
            txtEarningPeriodFromTime.Text = string.Empty;
            txtEarningPeriodToDate.Text = string.Empty;
            txtEarningPeriodToTime.Text = string.Empty;
            txtRedemptionPeriodFromDate.Text = string.Empty;
            txtRedemptionPeriodFromTime.Text = string.Empty;
            txtRedemptionPeriodToDate.Text = string.Empty;
            txtRedemptionPeriodToTime.Text = string.Empty;
        }
        #endregion


        #region Add/Remove Groups
        private void BindAssociatedGroups(long eventDefinitionId)
        {
            try
            {
                IEnumerable<GroupMasterBenefits> benefits = ApiHelper.RestApiAccess.GetMasterBenefits()?.FindAll(x => x.Active);
                GroupFilter groupFilter = new GroupFilter
                {
                    OtherBenefitTypeId = eventDefinitionId,
                    BenefitId = benefits?.FirstOrDefault(x => x.BenefitName.Equals(FixedBenefits.PrizeEvent.GetDisplayName(), StringComparison.OrdinalIgnoreCase)).BenefitID
                };

                var selectedGroups = ApiHelper.RestApiAccess.GetGroups(groupFilter);
                _selectedGroups = _savedGroups = new List<GroupModel>();
                
                if (selectedGroups.Any())
                {
                    foreach (var group in selectedGroups)
                    {
                        _selectedGroups.Add(new GroupModel { GroupName = group.GroupName, GroupMasterID = group.GroupMasterID, Active = true });
                    }
                    _savedGroups = _selectedGroups;
                }
                UpdateGroups(_selectedGroups);
                uc_GroupSearchView.GroupMasterIds = _selectedGroups?.Select(x => x.GroupMasterID).ToList();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void SaveGroups(long eventId)
        {
            try
            {
                List<GroupMasterBenefits> masterBenefits = ApiHelper.RestApiAccess.GetMasterBenefits();
                var benfitID = masterBenefits?.FirstOrDefault(x => x.BenefitName.Equals(FixedBenefits.PrizeEvent.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase))?.BenefitID;
                if (benfitID != null)
                {
                    var doorman = new DoormanListDAL();
                    GroupOptionBenefitRequest groupOptionBenefitRequest = new GroupOptionBenefitRequest();
                    groupOptionBenefitRequest.BenefitDateTime = DateTime.Now;
                    groupOptionBenefitRequest.GroupBenefits = new List<GroupBenefit>() { new GroupBenefit()
                    {
                        BenefitID = benfitID.Value,
                        OtherBenefitTypeID = eventId
                    }};
                    var userId = Convert.ToInt32(Session["LoginUserId"]);
                    List<GroupModel> selectedGroups = _selectedGroups.Where(x => x.Active).ToList();
                    doorman.UpdateDoormanGroups(groupOptionBenefitRequest, selectedGroups, userId);
                    #region Assigning Removing Prize Benefits from the player
                    var removedGroups = GroupModelsForPrizesInDB?.Where(p => !selectedGroups.Any(c => c.GroupMasterID == p.GroupMasterID)).ToList();
                    var addedGroups = selectedGroups?.Where(p => !GroupModelsForPrizesInDB.Any(c => c.GroupMasterID == p.GroupMasterID)).ToList();
                    DateTime currentDefaultPropertyDateTime = GetCurrentDefaultPropertyDateTime();

                    if (removedGroups != null)
                    {
                        foreach (var group in removedGroups)
                        {
                            GroupBenefitsAssignRemove(currentDefaultPropertyDateTime, group.GroupMasterID, groupOptionBenefitRequest.GroupBenefits?.ToList(), true);
                        }
                    }

                    if (addedGroups != null)
                    {
                        foreach (var group in addedGroups)
                        {
                            GroupBenefitsAssignRemove(currentDefaultPropertyDateTime, group.GroupMasterID, groupOptionBenefitRequest.GroupBenefits?.ToList());
                        }
                    }
                    GroupModelsForPrizesInDB = selectedGroups;
                    #endregion
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        private DateTime GetCurrentDefaultPropertyDateTime()
        {
            long propID = Convert.ToInt64(Session["DefaultProp"]);
            var currentPropertyDateTime = TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propID);
            return currentPropertyDateTime;
        }
        private void GroupBenefitsAssignRemove(DateTime currentDate, int groupMasterId, List<GroupBenefit> groupBenefits, bool isRemove = false)
        {
            LoggingManager.WriteInfo($"Starting process for creating datatable for prize benefits");
            DataTable dt = new DataTable();
            dt.Columns.Add("BenefitID", typeof(int));
            dt.Columns.Add("OtherBenefitTypeID", typeof(long));
            dt.Columns.Add("GroupMultiplier", typeof(decimal));
            foreach (var benefit in groupBenefits)
            {
                dt.Rows.Add(benefit.BenefitID, benefit.OtherBenefitTypeID, null);
            }
            LoggingManager.WriteInfo($"Finished process for creating prize benefits");
            LoggingManager.WriteInfo($"Starting process for sending request for assign/remove of prize benefits");
            GroupBenefitsAssignmentRemovalRequest benefitsAssignmentRequest = new GroupBenefitsAssignmentRemovalRequest();
            benefitsAssignmentRequest.PropertyID = Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]);
            benefitsAssignmentRequest.CurrentDate = currentDate;
            benefitsAssignmentRequest.UserID = (int)ApiHelper.SessionUserId;
            benefitsAssignmentRequest.GroupMasterID = groupMasterId;
            benefitsAssignmentRequest.RemoveGroupBenefits = isRemove;
            benefitsAssignmentRequest.BenefitsEntity = dt;
            ApiHelper.RestApiAccess.PostPublisherMessage(benefitsAssignmentRequest, GroupBenefits, MessageType.GroupBenefits);
            LoggingManager.WriteInfo("Finished process for sending request for assigning prize benefits.");

        }
        protected void btnAddRemoveGroups_Click(object sender, EventArgs e)
        {
            try
            {
                lblErrorMessage.Text = String.Empty;
                string earningPeriod = Localize("EARNING_PERIOD");
                string space = " ";
                if (string.IsNullOrWhiteSpace(txtEarningPeriodFromDate.Text) || string.IsNullOrWhiteSpace(txtEarningPeriodToDate.Text))
                {
                    ShowEventMessage(Localize("VALIDATION_MESSAGE_ADD_GROUP_WO_EARNINGDATE"), false);
                }
                else if (!IsValidDateTime(txtEarningPeriodFromDate, earningPeriod + space + Localize("FROM_DATE")) &&
                         !IsValidDateTime(txtEarningPeriodToDate, earningPeriod + space + Localize("TO_DATE")) &&
                         !ValidateDates(DateTime.Parse(txtEarningPeriodFromDate.Text, CultureInfo.InvariantCulture, DateTimeStyles.None),
                                       DateTime.Parse(txtEarningPeriodToDate.Text, CultureInfo.InvariantCulture, DateTimeStyles.None), earningPeriod + space + Localize("FROM_LESSTHAN_TO")))
                {
                    uc_GroupSearchView.ResetGroupSearch();
                    uc_GroupSearchView.ResetGridPageIndex();
                    uc_GroupSearchView.StartDate = ConvertToDateTime(txtEarningPeriodFromDate.Text).Value.ToString(DateTimeFormats.MM_dd_yyyy);
                    uc_GroupSearchView.EndDate = ConvertToDateTime(txtEarningPeriodToDate.Text).Value.ToString(DateTimeFormats.MM_dd_yyyy);
                    uc_GroupSearchView.SelectedGroups = null;
                    uc_GroupSearchView.GroupMasterIds = _selectedGroups.Select(x => x.GroupMasterID).ToList();
                    uc_GroupSearchView.btnSearchResult_Click(null, null);

                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchGroupSearchPopup", "LaunchGroupSearchPopup('" + Globalize("ADD_REMOVE_GROUPS") + "');", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnCancelGroupPopup_Click(object sender, EventArgs e)
        {
            if (uc_GroupSearchView.SelectedGroups != null)
            {
                uc_GroupSearchView.SelectedGroups = _selectedGroups;
                UpdateGroups(uc_GroupSearchView.SelectedGroups);
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divGroupSearchPopup');", true);
        }

        protected void btnSelectGroupPopup_Click(object sender, EventArgs e)
        {
            if (uc_GroupSearchView.SelectedGroups != null)
            {
                _selectedGroups = uc_GroupSearchView.SelectedGroups;
                UpdateGroups(uc_GroupSearchView.SelectedGroups);
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAdvanceOfferSearchPopup');", true);

        }

        private DateTime? ConvertToDateTime(string textDate)
        {
            DateTime.TryParse(textDate, out DateTime dateTime);
            return dateTime;
        }
        private void UpdateGroups(List<GroupModel> groups)
        {
            ucGroups.DataSource = groups.Where(x => x.Active)?.OrderBy(x => x.GroupName).ToList();
            ucGroups.DisplayFieldName = "GroupName";
            ucGroups.DataKeyName = "GroupMasterID";
            ucGroups.DataBind();
        }

        protected void ucGroups_Deleting(object sender, EventArgs e)
        {
            try
            {
                DataListItem data = (DataListItem)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnDataKeyValue = (HiddenField)data.FindControl("hdnDataKeyValue");
                int.TryParse(hdnDataKeyValue.Value, out var groupId);
                if (_selectedGroups?.Any() == true)
                {
                    _selectedGroups.Remove(_selectedGroups.Find(x => x.GroupMasterID == groupId));
                }

                UpdateGroups(_selectedGroups);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private bool IsGroupChanged()
        {
            bool isChanged = false;
            var removedData = _savedGroups.Select(x => x.GroupMasterID).ToList().Except(_selectedGroups.Select(x => x.GroupMasterID).ToList()).ToList();
            var addedData = _selectedGroups.Select(x => x.GroupMasterID).ToList().Except(_savedGroups.Select(x => x.GroupMasterID).ToList()).ToList();
            if (removedData.Count() == 0 && addedData.Count() == 0 )
            {
                isChanged = false;
            }
            else
            {
                isChanged = true;
            }
            return isChanged;
        }
        #endregion
    }
}