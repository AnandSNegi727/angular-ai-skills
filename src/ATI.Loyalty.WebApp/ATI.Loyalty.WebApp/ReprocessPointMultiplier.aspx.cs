using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Enums;

namespace ATI.Loyalty.WebApp
{
    public partial class ReprocessPointMultiplier : BasePage
    {
        #region Variables, Properties & Objects
        /// <summary>
        /// The object group permission
        /// </summary>
        private GroupPermissionInfo _objGroupPermission;
        /// <summary>
        /// The object session information/
        /// </summary>
        private SessionInfo _objSessionInfo;

        /// <summary>
        /// The object point multiplier manager
        /// </summary>
        private readonly PointMultiplierManager _objPointMultiplierManager = new PointMultiplierManager();


        #endregion Variables, Properties & Objects

        #region Page Events
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            #region Permissions
            if (Session["UserSessionData"] == null)
                Response.Redirect("Login.aspx");

            if (Session["GROUPPERMISSIONS"] != null)
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            if (Session["UserSessionData"] != null)
                _objSessionInfo = (SessionInfo)Session["UserSessionData"];

            if (!_objGroupPermission.REPROCESSPOINTMULTIPLIER)
            {
                const string msg = "User does not have permissions to use this function";
                ScriptManager.RegisterStartupScript(Page, GetType(), "ReprocessPointMultiplier", "PumaMessage('" + msg + "', 'Reprocess Point Multiplier');", true);
                return;
            }

            #endregion

            if (!IsPostBack)
            {
                hidTabName.Value = "ReprocessPointMultiplier";
                if (Request.QueryString["Tab"] != null)
                {
                    hidTabName.Value = Request.QueryString["Tab"].ToString();
                }

                BindPointMultipliers();
                DisplayTab();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnPeriodicAward control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPeriodicAward_Click(object sender, EventArgs e)
        {
            Response.Redirect("ManagePeriodicAwards.aspx");
        }

        /// <summary>
        /// Handles the Click event of the btnPointMultiplier control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPointMultiplier_Click(object sender, EventArgs e)
        {
            Response.Redirect("ManageMultiplier.aspx");
        }

        /// <summary>
        /// Handles the Click event of the btnReprocessPointMultiplier control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnReprocessPointMultiplier_Click(object sender, EventArgs e)
        {
            Response.Redirect("ReprocessPointMultiplier.aspx");
        }


        /// <summary>
        /// Handles the Click event of the btnClear control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlPointMultipliers.SelectedValue = GlobalConstants.SelectOne.ToString();
            txtStartDate.Text = string.Empty;
            txtStarttime.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            txtEndTime.Text = string.Empty;
            this.UpdateReprocessAccess();
        }

        /// <summary>
        /// Handles the Click event of the btnReProcess control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnReProcess_Click(object sender, EventArgs e)
        {
            if (this.UpdateReprocessAccess())
            {
                this.InvokeMessagePopup(ucMessage, true, true, Globalize(GlobalResourceKeys.NO_KEY), Globalize(GlobalResourceKeys.YES_KEY), Localize("ReprocessWarning"), Globalize("ConfirmPopupHeader"), ModalType.Warning, isOnMasterPage: true);
            }
        }

        protected void ucMessage_Proceed(object sender, EventArgs e)
        {
            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
            DateTimeOffset startDateTime = DateTimeOffset.Parse(txtStartDate.Text + " " + txtStarttime.Text);
            DateTimeOffset endDateTime = DateTimeOffset.Parse(txtEndDate.Text + " " + txtEndTime.Text);

            bool num = int.TryParse(Convert.ToString(HttpContext.Current.Session["LoginUserId"]), out int loginUserID);

            byte statusCode = _objPointMultiplierManager.InitiateReprocessPointMultiplier(
                Convert.ToInt64(ddlPointMultipliers.SelectedValue),
                startDateTime,
                endDateTime,
                num ? loginUserID : 0,
                Convert.ToInt32(Session["DefaultProp"]),
                _objGroupPermission.DAPOVERRIDE
                );

            bool isFailed = true;
            string message;
            switch (statusCode)
            {
                case 1:
                    {
                        message = GlobalConstants.FLEX_INACTIVE;
                    }
                    break;
                case 2:
                    {
                        message = GlobalConstants.REPROCESS_SUCCESS_MESSAGE;
                        isFailed = false;
                    }
                    break;
                case 3:
                    {
                        message = GlobalConstants.ReprocessAlreadyInProgress;
                    }
                    break;
                default:
                    {
                        message = GlobalConstants.ERROR_OCCURRED;
                    }
                    break;
            }

            this.SetMessage(isFailed, message);
        }
        #endregion

        #region Private Methods


        /// <summary>
        /// Updates the reprocess access.
        /// </summary>
        private bool UpdateReprocessAccess()
        {
            lblMessage.Text = string.Empty;
            bool? isValid = this.ValidateInputs(ddlPointMultipliers.SelectedIndex, ddlPointMultipliers.SelectedValue, txtStartDate.Text, txtStarttime.Text, txtEndDate.Text,
                txtEndTime.Text, out string finalError);
            if (!string.IsNullOrWhiteSpace(finalError))
            {
                this.SetMessage(isValid.GetValueOrDefault() ? null : !isValid, finalError);
            }
            return isValid.GetValueOrDefault();
        }

        /// <summary>
        /// Binds the point multipliers.
        /// </summary>
        private void BindPointMultipliers()
        {
            var objPM = new PointMultiplier() { PointMultiplierStatusID = 1 };
            var allPointMultipliers = new List<PointMultiplier>();
            allPointMultipliers.AddRange(_objPointMultiplierManager.GetPointMultiplierById(objPM));
            ddlPointMultipliers.DataSource = allPointMultipliers;
            ddlPointMultipliers.DataTextField = "Name";
            ddlPointMultipliers.DataValueField = "PointMultiplierID";
            ddlPointMultipliers.DataBind();
            ddlPointMultipliers.Items.Insert(0, new ListItem("--Select--", GlobalConstants.SelectOne.ToString()));
        }

        /// <summary>
        /// Displays the tab.
        /// </summary>
        private void DisplayTab()
        {
            //Hide the button If user do not have permission 
            btnReprocessMultiplier.Visible = _objGroupPermission.REPROCESSPOINTMULTIPLIER;
            btnMultiplier.Visible = _objGroupPermission.VIEWPOINTMULTIPLIER;
        }


        /// <summary>
        /// Validates the inputs.
        /// </summary>
        /// <param name="pointMultiplierSeletedIndex">Index of the point multiplier seleted.</param>
        /// <param name="pointMultiplierSelectedValue">The point multiplier selected value.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="startTime">The start time.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="endTime">The end time.</param>
        /// <param name="finalErrorMessage">The final error message.</param>
        /// <returns></returns>
        public bool ValidateInputs(int pointMultiplierSeletedIndex, string pointMultiplierSelectedValue, string startDate, string startTime, string endDate, string endTime, out string finalErrorMessage)
        {
            var fieldMissedOrErrors = new List<string>();
            if ((pointMultiplierSeletedIndex == GlobalConstants.SelectOne || pointMultiplierSelectedValue == GlobalConstants.SelectOne.ToString())
                || string.IsNullOrWhiteSpace(startDate)
                || string.IsNullOrWhiteSpace(startTime)
                || string.IsNullOrWhiteSpace(endDate)
                || string.IsNullOrWhiteSpace(endTime))
            {
                finalErrorMessage = GlobalConstants.ALL_FIELDS_ARE_REQUIRED;
                fieldMissedOrErrors.Add(finalErrorMessage);
            }
            else if (DateTime.Parse(startDate + " " + startTime) > DateTime.Parse(endDate + " " + endTime))
            {
                fieldMissedOrErrors.Add(GlobalConstants.ENDDATE_MUSTBE_AFTER_STARTDATE_ERROR);
                finalErrorMessage = fieldMissedOrErrors[0];
            }
            else if (!this.IsPointMultiplierValid(out finalErrorMessage))
            {
                fieldMissedOrErrors.Add(finalErrorMessage);
            }

            return !fieldMissedOrErrors.Any();
        }

        /// <summary>
        /// Determines whether [is point multiplier valid] [the specified message].
        /// </summary>
        /// <param name="message">The message.</param>
        /// <returns>
        ///   <c>true</c> if [is point multiplier valid] [the specified message]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsPointMultiplierValid(out string message)
        {
            bool isValid = true;
            message = string.Empty;
            if (long.TryParse(ddlPointMultipliers.SelectedValue, out long selectedPointMultiplierId))
            {
                var objPM = new PointMultiplier() { PointMultiplierStatusID = 1, PointMultiplierID = selectedPointMultiplierId };
                var allPointMultipliers = new List<PointMultiplier>();
                allPointMultipliers.AddRange(_objPointMultiplierManager.GetPointMultiplierById(objPM));
                if (allPointMultipliers.Any())
                {
                    if (!allPointMultipliers[0].IsAssocciatedToActiveRule)
                    {
                        isValid = false;
                        message = GlobalConstants.NO_REWARD_RULE_FOR_POINTMULTIPLIER_ERROR;
                    }
                    else if (!allPointMultipliers[0].LastestReprocessedDateTime.DateTime.Equals(DateTime.MinValue))
                    {
                        message = String.Format(GlobalConstants.LAST_REPROCESSED_MESSAGE,
                            allPointMultipliers[0].LastestReprocessedDateTime.DateTime.ToString(GlobalConstants.dd_MMM_yyyy_HH_mm_Format),
                            allPointMultipliers[0].ReprocessFromDateTime.DateTime.ToString(GlobalConstants.dd_MMM_yyyy_HH_mm_Format),
                            allPointMultipliers[0].ReprocessToDateTime.DateTime.ToString(GlobalConstants.dd_MMM_yyyy_HH_mm_Format));
                    }
                }
            }

            return isValid;
        }


        #endregion

        protected void ddlPointMultipliers_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;
            bool? isValid = this.IsPointMultiplierValid(out string error);
            if (!string.IsNullOrWhiteSpace(error))
            {
                this.SetMessage(isValid.GetValueOrDefault() ? null : !isValid, error);
            }
        }

        private void SetMessage(bool? isError, string message)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = isError.HasValue ? (isError.Value ? Color.Red : Color.Green) : Color.Black;
        }
    }
}
