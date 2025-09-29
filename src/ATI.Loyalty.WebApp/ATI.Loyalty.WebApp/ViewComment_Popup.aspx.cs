using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using BUSINESS;
using BUSINESS.DAL;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class ViewComment_Popup : BasePage
    {
        #region Variables, Properties & Objects
        /// <summary>
        /// The object get session information
        /// </summary>
        SessionInfo _objGetSessionInfo;
        /// <summary>
        /// The object group permission
        /// </summary>
        GroupPermissionInfo _objGroupPermission;
        /// <summary>
        /// The disable all comment grid
        /// </summary>
        bool _disableAllCommentGrid = false;

        /// <summary>
        /// Gets or sets the viewed comment i ds.
        /// </summary>
        /// <value>
        /// The viewed comment i ds.
        /// </value>
        private string _viewedCommentIDs
        {
            get
            {
                return ViewState["ViewedCommentID"] as string;
            }
            set
            {
                ViewState["ViewedCommentID"] = value;
            }
        }

        /// <summary>
        /// Gets or sets all comment i ds.
        /// </summary>
        /// <value>
        /// All comment i ds.
        /// </value>
        private string _allCommentIDs
        {
            get
            {
                return ViewState["AllCommentID"] as string;
            }
            set
            {
                ViewState["AllCommentID"] = value;
            }
        }

        /// <summary>
        /// Gets or sets the selected comment.
        /// </summary>
        /// <value>
        /// The selected comment.
        /// </value>
        private CurrentCommentDetails SelectedComment
        {
            get
            {
                return (ViewState["IsOriginalComment"] != null) ? (CurrentCommentDetails)ViewState["IsOriginalComment"] : null;
            }
            set
            {
                ViewState["IsOriginalComment"] = value;
            }
        }
        #endregion

        #region Page and Control Events
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidatePageOnInitialization("VIEWCOMMENTS", "VIEW COMMENT", ref _objGetSessionInfo, ref _objGroupPermission, CommonPopup))
                {
                    _objGetSessionInfo = new SessionInfo();

                    #region Validate Permission against logged in USER
                    _objGetSessionInfo = new SessionInfo();

                    if (Session["GROUPPERMISSIONS"] != null)
                    {
                        _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    }
                    if (Session["GROUPPERMISSIONS"] != null)
                    {
                        if (_objGroupPermission.VIEWCOMMENTS == false)
                        {
                            string Msg = "User does not have permissions to use this function";
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "View Comment", "PumaMessage('" + Msg + "', 'View Comment');", true);
                            return;
                        }
                        if (_objGroupPermission.ADDCOMMENT == false)
                        {
                            lnkAddComment.Enabled = false;
                        }
                        if (_objGroupPermission.REPLYTOCOMMENT == false)
                        {
                            lnkReply.Enabled = false;
                        }
                        if (_objGroupPermission.DELETECOMMENT == false || _objGroupPermission.DELETECOMMENTENTRY == false)
                        {
                            lnkDeleteComment.Enabled = false;
                        }
                    }

                    #endregion

                    if (Session["UserSessionData"] != null)
                    {
                        _objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
                        hdnCurrentUser.Value = _objGetSessionInfo.LoginName.ToUpper();
                    }

                    if (!IsPostBack)
                    {
                        //txtDueDate1.Style.Add("display", "none");
                        //img2.Style.Add("display", "none");
                        //dvDueDate.Visible = false;
                        txtResponsibleParty.Style.Add("display", "none");
                        lblResponsiblePartyText.Style.Add("display", "none");
                        //lblDueDateText.Style.Add("display", "none");

                        BindddlDepartment();
                        BindddlPriority();
                        BindAllComment();
                        BindddlLocation();
                        BindCommentType();
                    }

                    if (pnlContent.Visible)
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "", "SetCalander();", true);
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "", "ConfirmPopup();", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ViewCommentPopup", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the addComment control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void addComment_Click(object sender, EventArgs e)
        {
            try
            {
                ReloadViewMode();
                grdSelectedCommentThread.Visible = false;
                txtAddComment.Visible = true;
                ulViewComment.Visible = false;
                ulAddComment.Visible = true;
                grdAllComments.Enabled = false;
                _disableAllCommentGrid = true;
                dvCommentHistory.Visible = true;
                lblErrorMessage.Text = string.Empty;
                lblErrorMessage.Visible = false;
                txtAddComment.Focus();
                BindAllComment();
                ddlCommentType.Enabled = true;
                if (_objGroupPermission.ADDDEPARTMENTCOMMENT)
                {
                    ddlDepartments.Enabled = true;
                }
                if (_objGroupPermission.ADDPROPERTYCOMMENT)
                {
                    ddlLocations.Enabled = true;
                }
                if (_objGroupPermission.EDITCOMMENTTEXT)
                {
                    lnkEditComment.Enabled = true;
                }

                ddlPriority.Enabled = true;
                hdnIsDateTimeEnable.Value = "true";
                hdnIsDueDateEnable.Value = "true";
                txtExpirationDate.Enabled = true;
                txtResponsibleParty.Enabled = true;

                int expirationDays = StaticGlobalInfo.objConfigInfo.DefaultCommentExpirationDays;
                if (!StaticGlobalInfo.objConfigInfo.DefaultCommentExpirationDaysSet)
                {
                    //if no entry in config table, set expiration to 365 days
                    expirationDays = 365;
                }
                DateTime expirationDate = DateTime.Now.AddDays(expirationDays);

                txtExpirationDate.Text = expirationDate.ToShortDateString();

                //txtDueDate1.Style.Add("display", "none");
                //img2.Style.Add("display", "none");
                //dvDueDate.Visible = false;
                divDueDate.Style.Add("display", "none");
                txtResponsibleParty.Style.Add("display", "none");
                lblResponsiblePartyText.Style.Add("display", "none");
                //lblDueDateText.Style.Add("display", "none");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("addComment_Click", "ViewCommentPopup", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the lnkEditComment control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkEditComment_Click(object sender, EventArgs e)
        {
            DisableFilter();
            try
            {
                if (!string.IsNullOrEmpty(hdnCommentEntryID.Value))
                {
                    grdSelectedCommentThread.Visible = false;
                    txtAddComment.Visible = true;
                    ulViewComment.Visible = false;
                    ulAddComment.Visible = true;
                    grdAllComments.Enabled = false;
                    _disableAllCommentGrid = true;
                    dvCommentHistory.Visible = true;
                    CommentEntryDAL dal = new CommentEntryDAL();
                    var commentEntryDetails = dal.GetCommentEntryByKey(Convert.ToInt64(hdnCommentEntryID.Value));
                    if (commentEntryDetails != null && commentEntryDetails.Tables.Count > 0 && commentEntryDetails.Tables[0].Rows.Count > 0)
                    {
                        if (_objGroupPermission.EDITCOMMENTFLAGS && SelectedComment.CommentEntryID == Convert.ToInt64(hdnCommentEntryID.Value))
                        {
                            ddlDepartments.Enabled = true;
                            ddlLocations.Enabled = true;
                            ddlPriority.Enabled = true;
                            ddlCommentType.Enabled = true;
                            hdnIsDateTimeEnable.Value = "true";
                            hdnIsDueDateEnable.Value = "true";
                            txtExpirationDate.Enabled = true;
                            ddlCommentType.Enabled = true;
                            txtResponsibleParty.Enabled = true;
                            txtDueDate.Enabled = true;
                        }

                        ddlDepartments.SelectedValue = SelectedComment.DepartmentID.ToString();
                        ddlPriority.SelectedValue = SelectedComment.PriorityID.ToString();
                        txtExpirationDate.Text = SelectedComment.ExpireDate.ToShortDateString();
                        txtAddComment.Text = commentEntryDetails.Tables[0].Rows[0]["Comment"].ToString();
                        lblAddedBy.Text = "Added By " + commentEntryDetails.Tables[0].Rows[0]["CreatedBy"].ToString() + "On " + commentEntryDetails.Tables[0].Rows[0]["CreatedDate"].ToString();

                        if (commentEntryDetails.Tables[0].Rows[0]["UpdatedDate"] != null && commentEntryDetails.Tables[0].Rows[0]["UpdatedDate"] is DateTime)
                        {
                            lblEditedBy.Text = "Edited By " + commentEntryDetails.Tables[0].Rows[0]["UpdatedBy"].ToString() + "On " + commentEntryDetails.Tables[0].Rows[0]["UpdatedDate"].ToString();
                        }

                    }
                    else
                    {
                        ReloadViewMode();
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkEditComment_Click", "ViewCommentPopup", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the lnkDeleteComment control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkDeleteComment_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(hdnCommentEntryID.Value) && SelectedComment != null)
            {
                try
                {
                    long loginUserId;
                    var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                    long.TryParse(loginId, out loginUserId);
                    if (SelectedComment.CommentEntryID != Convert.ToInt64(hdnCommentEntryID.Value))
                    {
                        CommentEntryDAL dal = new CommentEntryDAL();
                        CurrentCommentDetails comment = SelectedComment;
                        comment.Active = false;
                        comment.UpdatedBy = _objGetSessionInfo.LoginName;
                        comment.UpdatedDate = DateTime.Now;
                        comment.CommentEntryID = Convert.ToInt64(hdnCommentEntryID.Value);
                        DataSet dsComment = new DataSet();
                        dsComment = dal.UpdateCommentEntry(comment);
                        if (dsComment != null && dsComment.Tables.Count > 0)
                        {
                            PublishHelper publishHelper = new PublishHelper();
                            publishHelper.PublishMessage(dsComment, loginUserId);
                        }
                    }
                    else if (!string.IsNullOrEmpty(hdnCommentID.Value))
                    {
                        CurrentCommentDetails comment = SelectedComment;
                        comment.Active = false;
                        comment.UpdatedDate = DateTime.Now;
                        comment.UpdatedBy = _objGetSessionInfo.LoginName;
                        CommentDAL dal = new CommentDAL();
                        DataSet dsComment = new DataSet();
                        dsComment = dal.Update_Comment(comment, false);
                        if (dsComment != null && dsComment.Tables.Count > 0)
                        {
                            PublishHelper publishHelper = new PublishHelper();
                            publishHelper.PublishMessage(dsComment, loginUserId);
                        }
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Refresh", "RefreshDashBoard();", true);
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("lnkDeleteComment_Click", "ViewCommentPopup", ex.Message);
                }
                ReloadViewMode();
            }
        }

        /// <summary>
        /// Handles the Click event of the lnkReply control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkReply_Click(object sender, EventArgs e)
        {
            grdSelectedCommentThread.Visible = false;
            txtAddComment.Visible = true;
            ulViewComment.Visible = false;
            ulAddComment.Visible = true;
            grdAllComments.Enabled = false;
            _disableAllCommentGrid = true;
            dvCommentHistory.Visible = true;
            txtAddComment.Focus();
            try
            {
                if (!string.IsNullOrEmpty(hdnCommentID.Value))
                {
                    CommentDAL dal = new CommentDAL();
                    var commentDetail = dal.GetByKey(Convert.ToInt32(hdnCommentID.Value));
                    if (commentDetail != null && commentDetail.Tables.Count > 0 && commentDetail.Tables[0].Rows.Count > 0)
                    {
                        if (!string.IsNullOrEmpty(commentDetail.Tables[0].Rows[0][2].ToString()))
                            ddlDepartments.SelectedValue = commentDetail.Tables[0].Rows[0][2].ToString();
                        if (!string.IsNullOrEmpty(commentDetail.Tables[0].Rows[0][1].ToString()))
                            ddlPriority.SelectedValue = commentDetail.Tables[0].Rows[0][1].ToString();
                        txtExpirationDate.Text = Convert.ToDateTime(commentDetail.Tables[0].Rows[0][5].ToString()).ToShortDateString();
                        ddlDepartments.Enabled = false;
                        ddlPriority.Enabled = false;
                        txtExpirationDate.Enabled = false;
                        ddlLocations.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkReply_Click", "ViewCommentPopup", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the lnkSaveComment control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkSaveComment_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateComment())
                {
                    if (!string.IsNullOrEmpty(hdnIsReply.Value))
                    {
                        long loginUserId;
                        var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                        long.TryParse(loginId, out loginUserId);
                        if (hdnIsReply.Value == "0")
                        {
                            CommentEntity comment = new CommentEntity();

                            comment.CreatedBy = _objGetSessionInfo.LoginName;
                            comment.CreatedDate = DateTime.Now;
                            comment.DepartmentID = Convert.ToInt64(ddlDepartments.SelectedValue.ToString());
                            comment.ExpireDate = Convert.ToDateTime(txtExpirationDate.Text);
                            comment.PlayerID = Convert.ToInt64(Session["PlayerId"]);
                            comment.PriorityID = Convert.ToInt64(ddlPriority.SelectedValue.ToString());
                            comment.PropertyID = Convert.ToInt64(ddlLocations.SelectedValue);
                            comment.CommentTypeID = Convert.ToInt64(ddlCommentType.SelectedValue);
                            if (!string.IsNullOrWhiteSpace(txtDueDate.Text))
                            {
                                comment.TypeDueDate = Convert.ToDateTime(txtDueDate.Text);
                            }
                            else
                            {
                                comment.TypeDueDate = (DateTime?)null;
                            }
                            comment.TypeOwner = Convert.ToString(txtResponsibleParty.Text.Trim());

                            CommentDAL dal = new CommentDAL();
                            DataSet dsComment = new DataSet();
                            dsComment = dal.Create_Comment(comment, _objGetSessionInfo.LoginName, null, txtAddComment.Text);
                            //Sending the message to Gateway
                            if (dsComment != null && dsComment.Tables.Count > 0)
                            {
                                Session["AuthenticatedUser"] = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                                PublishHelper publishHelper = new PublishHelper();
                                publishHelper.PublishMessage(dsComment, loginUserId);
                            }
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Refresh", "RefreshDashBoard();", true);

                        }
                        else if (hdnIsReply.Value == "1")
                        {
                            CommentEntryEntity comment = new CommentEntryEntity
                            {
                                CommentEntryDate = DateTime.Now,
                                CreatedDate = DateTime.Now,
                                Active = true,
                                CommentID = Convert.ToInt64(hdnCommentID.Value),
                                User = _objGetSessionInfo.LoginName,
                                Comment = txtAddComment.Text.ToString(),
                                CreatedBy = _objGetSessionInfo.LoginName,
                            };
                            CommentEntryDAL dal = new CommentEntryDAL();
                            DataSet dsComment = new DataSet();
                            dsComment = dal.InsertCommentEntry(comment);
                            if (dsComment != null && dsComment.Tables.Count > 0)
                            {
                                PublishHelper publishHelper = new PublishHelper();
                                publishHelper.PublishMessage(dsComment, loginUserId);
                            }
                        }
                        else if (hdnIsReply.Value == "2")
                        {
                            if (SelectedComment.CommentEntryID == Convert.ToInt64(hdnCommentEntryID.Value))
                            {
                                CommentDAL dal = new CommentDAL();
                                CurrentCommentDetails comment = new CurrentCommentDetails
                                {
                                    Comment = txtAddComment.Text.Trim(),
                                    CommentEntryID = Convert.ToInt64(hdnCommentEntryID.Value),
                                    UpdatedBy = _objGetSessionInfo.LoginName,
                                    UpdatedDate = DateTime.Now,
                                    User = _objGetSessionInfo.LoginName,
                                    Edited = true,
                                    Active = true,
                                    ExpireDate = Convert.ToDateTime(txtExpirationDate.Text),
                                    CommentID = SelectedComment.CommentID,
                                    PriorityID = Convert.ToInt64(ddlPriority.SelectedValue),
                                    DepartmentID = Convert.ToInt64(ddlDepartments.SelectedValue),
                                    PropertyID = Convert.ToInt64(ddlLocations.SelectedValue),
                                    CommentTypeID = Convert.ToInt64(ddlCommentType.SelectedValue),
                                    TypeDueDate = txtDueDate.Text == string.Empty ? (DateTime?)null : Convert.ToDateTime(txtDueDate.Text),
                                    TypeOwner = Convert.ToString(txtResponsibleParty.Text.Trim())
                                };
                                DataSet dsComment = new DataSet();
                                dsComment = dal.Update_Comment(comment, true);
                                if (dsComment != null && dsComment.Tables.Count > 0)
                                {
                                    PublishHelper publishHelper = new PublishHelper();
                                    publishHelper.PublishMessage(dsComment, loginUserId);
                                }
                            }
                            else
                            {
                                CommentEntryDAL dal = new CommentEntryDAL();
                                CurrentCommentDetails comment = new CurrentCommentDetails
                                {
                                    Comment = txtAddComment.Text.Trim(),
                                    CommentEntryID = Convert.ToInt64(hdnCommentEntryID.Value),
                                    UpdatedBy = _objGetSessionInfo.LoginName,
                                    UpdatedDate = DateTime.Now,
                                    User = _objGetSessionInfo.LoginName,
                                    Edited = true,
                                    Active = true
                                };
                                DataSet dsComment = new DataSet();
                                dsComment = dal.UpdateCommentEntry(comment);
                                if (dsComment != null && dsComment.Tables.Count > 0)
                                {
                                    PublishHelper publishHelper = new PublishHelper();
                                    publishHelper.PublishMessage(dsComment, loginUserId);
                                }
                            }
                        }
                        ReloadViewMode();
                    }

                }
                else
                {
                    _disableAllCommentGrid = true;
                    grdAllComments.Enabled = false;
                    lblErrorMessage.Visible = true;

                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkSaveComment_Click", "ViewCommentPopup", ex.Message);
            }

        }

        /// <summary>
        /// Handles the Click event of the lnkViewAll control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkViewAll_Click(object sender, EventArgs e)
        {
            ReloadViewMode();
        }

        /// <summary>
        /// Handles the Click event of the lnkTopPriority control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkTopPriority_Click(object sender, EventArgs e)
        {
            ReloadViewMode();
            CommentDAL dal = new CommentDAL();
            try
            {
                DataSet comments = dal.GetActive(Convert.ToInt64(Session["PlayerId"]), _objGetSessionInfo.ADGroups, _objGetSessionInfo.LoginName);
                if (comments != null && comments.Tables.Count > 0 && comments.Tables[0].Rows.Count > 0)
                {
                    DataView dv = new DataView();
                    dv.Table = comments.Tables[0];
                    dv.RowFilter = "Preview <> '' and TopPriority = 1";
                    grdAllComments.DataSource = dv;
                    grdAllComments.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkTopPriority_Click", "ViewCommentPopup", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the lnkClose control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkClose_Click(object sender, EventArgs e)
        {
            try
            {
                if (_viewedCommentIDs != null)
                {
                    string[] viewedCommentID = _viewedCommentIDs.Split(',');
                    string[] allCommentID = _allCommentIDs.Split(',');
                    foreach (string commentID in allCommentID)
                    {
                        if (!viewedCommentID.Contains(commentID))
                        {
                            if (!string.IsNullOrEmpty(commentID))
                                AuditLog(Convert.ToInt64(commentID), 2);
                        }
                    }
                }
                else if (_allCommentIDs != null)
                {
                    string[] allCommentID = _allCommentIDs.Split(',');
                    foreach (string commentID in allCommentID)
                    {
                        if (!string.IsNullOrEmpty(commentID))
                            AuditLog(Convert.ToInt64(commentID), 2);

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkClose_Click", "ViewCommentPopup", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the lnkCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkCancel_Click(object sender, EventArgs e)
        {
            ReloadViewMode();
        }

        /// <summary>
        /// Initializes the <see cref="T:System.Web.UI.HtmlTextWriter" /> object and calls on the child controls of the <see cref="T:System.Web.UI.Page" /> to render.
        /// </summary>
        /// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the page content.</param>
        protected override void Render(HtmlTextWriter writer)
        {

            try
            {
                int rowIndex = 0;
                foreach (GridViewRow row in grdAllComments.Rows)
                {
                    if (_disableAllCommentGrid != true)
                    {
                        if (row.RowType == DataControlRowType.DataRow)
                        {
                            row.Attributes["onmouseover"] = "this.style.cursor='hand';";
                            row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
                            row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(grdAllComments,
                                "Select$" + rowIndex.ToString(), true);
                            rowIndex++;
                        }
                    }
                }

                rowIndex = 0;
                foreach (GridViewRow row in grdSelectedCommentThread.Rows)
                {
                    if (_disableAllCommentGrid != true)
                    {
                        if (row.RowType == DataControlRowType.DataRow)
                        {
                            row.Attributes["onmouseover"] = "this.style.cursor='hand';";
                            row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
                            row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(grdSelectedCommentThread,
                                "Select$" + rowIndex, true);
                            rowIndex++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Render", "ViewCommentPopup", ex.Message);
            }

            base.Render(writer);
        }

        /// <summary>
        /// Handles the OnRowCommand event of the grdAllComments control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="GridViewCommandEventArgs"/> instance containing the event data.</param>
        protected void grdAllComments_OnRowCommand(object sender, GridViewCommandEventArgs e)
        {            
            try
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetScroll", "setMessageDivScroll();", true);
                AuditLog(Convert.ToInt64(e.CommandArgument), 1);
                if (e.CommandName == "Select")
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "", "SetCalander();", true);
                    SelectGridRow(Convert.ToInt32(e.CommandArgument));
                    _viewedCommentIDs += hdnCommentID.Value + ',';
                    BindOriginalComments(Convert.ToInt64(hdnCommentID.Value));                    
                    grdSelectedCommentThread.Visible = true;
                    if (_objGroupPermission.REPLYTOCOMMENT)
                    {
                        lnkReply.Enabled = true;
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("grdAllComments_OnRowCommand", "ViewCommentPopup", ex.Message);
            }
        }

        /// <summary>
        /// Handles the OnRowCommand event of the grdSelectedCommentThread control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="GridViewCommandEventArgs"/> instance containing the event data.</param>
        protected void grdSelectedCommentThread_OnRowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Select")
                {
                    SelectCommentEntryGridRow(Convert.ToInt32(e.CommandArgument));
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "", "SetCalander();", true);
                    if (SelectedComment.CommentEntryID == Convert.ToInt64(hdnCommentEntryID.Value))
                    {
                        if (_objGroupPermission.DELETECOMMENT)
                            lnkDeleteComment.Enabled = true;
                    }
                    else if (_objGroupPermission.DELETECOMMENTENTRY)
                        lnkDeleteComment.Enabled = true;
                    if (_objGroupPermission.EDITCOMMENTTEXT)
                    {
                        lnkEditComment.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("grdSelectedCommentThread_OnRowCommand", "ViewCommentPopup", ex.Message);
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #endregion

        #region Private Methods
        /// <summary>
        /// Bindddls the department.
        /// </summary>
        private void BindddlDepartment()
        {
            ADGroupDepartmentDal dal = new ADGroupDepartmentDal();
            try
            {
                var departments = dal.GetADGroupDepartmentXref(null, _objGetSessionInfo.ADGroups);
                if (departments != null && departments.Tables.Count > 0 && departments.Tables[0].Rows.Count > 0)
                {
                    ddlDepartments.DataSource = departments.Tables[0];
                    ddlDepartments.DataTextField = "Name";
                    ddlDepartments.DataValueField = "DepartmentID";
                    ddlDepartments.DataBind();
                }
                ddlDepartments.Items.Insert(0, new ListItem("ALL", "0"));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindddlDepartment", "ViewCommentPopup", ex.Message);
            }
        }

        /// <summary>
        /// Bindddls the priority.
        /// </summary>
        private void BindddlPriority()
        {
            CommentPriorityDAL dal = new CommentPriorityDAL();
            try
            {
                var source = dal.GetAllCommentPriority();
                if (source != null && source.Tables.Count > 0 && source.Tables[0].Rows.Count > 0)
                {
                    ddlPriority.DataSource = source.Tables[0];
                    ddlPriority.DataTextField = "Name";
                    ddlPriority.DataValueField = "ID";
                    ddlPriority.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindddlPriority", "ViewCommentPopup", ex.Message);
            }
        }

        /// <summary>
        /// Bindddls the location.
        /// </summary>
        private void BindddlLocation()
        {
            ADGroupLocationDAL dal = new ADGroupLocationDAL();
            try
            {
                var locations = dal.ADGroupUserPropertyAccess(_objGetSessionInfo.ADGroups);
                ddlLocations.DataTextField = "PropertyName";
                ddlLocations.DataValueField = "PropertyID";
                ddlLocations.DataSource = locations;
                ddlLocations.DataBind();
                ddlLocations.Items.Insert(0, new ListItem("ALL", "0"));
            }

            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindddlLocation", "ViewCommentPopup", ex.Message);
            }
        }

        /// <summary>
        /// Binds the type of the comment.
        /// </summary>
        private void BindCommentType()
        {
            CommentTypeDal dal = new CommentTypeDal();
            try
            {

                var locations = dal.GetActiveCommentTypes();
                ddlCommentType.DataTextField = "Name";
                ddlCommentType.DataValueField = "ID";
                ddlCommentType.DataSource = locations;
                ddlCommentType.DataBind();
                ddlCommentType.SelectedValue = ddlCommentType.Items.FindByText("User Comment").Value;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindCommentType", "ViewCommentPopup", ex.Message);
            }
        }

        /// <summary>
        /// Binds the original comments.
        /// </summary>
        /// <param name="CommentID">The comment identifier.</param>
        private void BindOriginalComments(long CommentID)
        {
            CommentEntryDAL dal = new CommentEntryDAL();
            try
            {
                var originalComments = dal.GetCommentEntryByComment(CommentID);
                if (originalComments != null && originalComments.Tables.Count > 0 && originalComments.Tables[0].Rows.Count > 0)
                {
                    grdSelectedCommentThread.DataSource = originalComments;
                    grdSelectedCommentThread.DataBind();
                }

                if (originalComments != null && originalComments.Tables.Count > 0 && originalComments.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(originalComments.Tables[0].Rows[0]["IsOriginalComment"].ToString()))
                    {
                        SelectedComment = new CurrentCommentDetails();
                        SelectedComment.IsOriginalComment = Convert.ToBoolean(originalComments.Tables[0].Rows[0]["IsOriginalComment"].ToString());
                        if (!string.IsNullOrEmpty(originalComments.Tables[0].Rows[0]["Comment"].ToString()))
                            SelectedComment.Comment = originalComments.Tables[0].Rows[0]["Comment"].ToString();
                        SelectedComment.CommentID = Convert.ToInt64(originalComments.Tables[0].Rows[0]["CommentID"].ToString());
                        SelectedComment.CommentEntryID = Convert.ToInt64(originalComments.Tables[0].Rows[0]["ID"].ToString());
                        if (!string.IsNullOrEmpty(originalComments.Tables[0].Rows[0]["PriorityID"].ToString()))
                        {
                            SelectedComment.PriorityID = Convert.ToInt64(originalComments.Tables[0].Rows[0]["PriorityID"].ToString());
                            ddlPriority.SelectedValue = originalComments.Tables[0].Rows[0]["PriorityID"].ToString();
                        }
                        if (!string.IsNullOrEmpty(originalComments.Tables[0].Rows[0]["DepartmentID"].ToString()))
                        {
                            SelectedComment.DepartmentID = Convert.ToInt64(originalComments.Tables[0].Rows[0]["DepartmentID"].ToString());
                            ddlDepartments.SelectedValue = originalComments.Tables[0].Rows[0]["DepartmentID"].ToString();
                        }
                        SelectedComment.ExpireDate = Convert.ToDateTime(originalComments.Tables[0].Rows[0]["ExpireDate"].ToString());
                        txtExpirationDate.Text = Convert.ToDateTime(originalComments.Tables[0].Rows[0]["ExpireDate"].ToString()).ToShortDateString();
                        SelectedComment.Active = Convert.ToBoolean(originalComments.Tables[0].Rows[0]["Active"].ToString());
                        if (!string.IsNullOrEmpty(originalComments.Tables[0].Rows[0]["PropertyID"].ToString()))
                        {
                            SelectedComment.PropertyID = Convert.ToInt64(originalComments.Tables[0].Rows[0]["PropertyID"].ToString());
                            ddlLocations.SelectedValue = originalComments.Tables[0].Rows[0]["PropertyID"].ToString();
                        }
                        string user = originalComments.Tables[0].Rows[0]["User"].ToString();
                        if (!string.IsNullOrEmpty(user))
                            hdnOriginalCommentBy.Value = user.Split('[')[0].Trim().ToUpper();

                        ddlCommentType.SelectedIndex = 0;
                        divDueDate.Style.Add("display", "none");
                        //txtDueDate1.Style.Add("display", "none");
                        //img2.Style.Add("display", "none");
                        //dvDueDate.Visible = false;
                        //lblDueDateText.Style.Add("display", "none");
                        txtResponsibleParty.Style.Add("display", "none");
                        lblResponsiblePartyText.Style.Add("display", "none");
                        if (!string.IsNullOrEmpty(originalComments.Tables[0].Rows[0]["CommentType"].ToString()))
                        {
                            ddlCommentType.SelectedValue = (string.IsNullOrEmpty(originalComments.Tables[0].Rows[0]["CommentType"].ToString())) ? "0" : originalComments.Tables[0].Rows[0]["CommentType"].ToString();
                        }

                        if (!string.IsNullOrEmpty(originalComments.Tables[0].Rows[0]["CommentType"].ToString()))
                        {
                            CommentTypeDal objCommentTypeDal = new CommentTypeDal();
                            CommentType commentType = objCommentTypeDal.GetCommentTypesByID(Convert.ToInt64(ddlCommentType.SelectedValue));
                            bool validDate = DateTime.TryParse(originalComments.Tables[0].Rows[0]["TypeDueDate"].ToString(), out DateTime dueDate);
                            txtDueDate.Text = validDate ? dueDate.ToString() : string.Empty;
                            txtResponsibleParty.Text = Convert.ToString(originalComments.Tables[0].Rows[0]["TypeOwner"].ToString());

                            if (commentType.HasDueDate == true)
                            {
                                divDueDate.Style.Add("display", "");
                                hdnIsDueDateEnable.Value = "true";
                            }
                            if (commentType.HasOwner == true)
                            {
                                txtResponsibleParty.Style.Add("display", "");
                                lblResponsiblePartyText.Style.Add("display", "");
                            }
                        }

                    }
                    else
                        SelectedComment.IsOriginalComment = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindOriginalComments", "ViewCommentPopup", ex.Message);
            }

        }

        /// <summary>
        /// Binds all comment.
        /// </summary>
        private void BindAllComment()
        {
            CommentDAL dal = new CommentDAL();
            try
            {
                DataSet comments = dal.GetActive(Convert.ToInt64(Session["PlayerId"]), _objGetSessionInfo.ADGroups, _objGetSessionInfo.LoginName);
                ADGroupDepartmentDal departmentDal = new ADGroupDepartmentDal();
                var departments = departmentDal.GetADGroupDepartmentXref(null, _objGetSessionInfo.ADGroups);

                if (departments == null || departments.Tables.Count == 0 || departments.Tables[0].Rows.Count == 0 && (comments == null || comments.Tables.Count == 0 || comments.Tables[0].Rows.Count < 1))
                {
                    pnlContent.Visible = false;
                    pnlMessage.Visible = true;
                    return;
                }


                if (comments != null && comments.Tables.Count > 0 && comments.Tables[0].Rows.Count > 0)
                {
                    if (departments == null || departments.Tables.Count == 0 || departments.Tables[0].Rows.Count == 0)
                    {
                        pnlContent.Visible = false;
                        pnlMessage.Visible = true;
                        DataView dvComment = new DataView();
                        dvComment.Table = comments.Tables[0];
                        dvComment.RowFilter = "Preview <> '' and TopPriority = 1";
                        DataTable dt = dvComment.ToTable();

                        foreach (DataRow row in dt.Rows)
                        {
                            AuditLog(Convert.ToInt64(row["ID"]), 3);
                        }
                    }
                    else
                    {
                        DataTable dt = new DataTable();
                        dt = comments.Tables[0];

                        foreach (DataRow row in dt.Rows)
                        {
                            if (row["TopPriority"].ToString() == "1")
                                _allCommentIDs += row["ID"].ToString() + ',';
                        }
                        DataView dv = new DataView();
                        dv.Table = comments.Tables[0];
                        if (Session["IsTopPriorityComments"] != null && Convert.ToBoolean(Session["IsTopPriorityComments"].ToString()))
                            dv.RowFilter = "Preview <> '' AND TopPriority = 1 ";
                        else
                            dv.RowFilter = "Preview <> ''";
                        grdAllComments.DataSource = dv;
                        grdAllComments.DataBind();
                        Session["IsTopPriorityComments"] = null;
                        pnlContent.Visible = true;
                        pnlMessage.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindAllComment", "ViewCommentPopup", ex.Message);
            }
        }

        /// <summary>
        /// Selects the grid row.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="isEventGrid">if set to <c>true</c> [is event grid].</param>
        private void SelectGridRow(int id, bool isEventGrid = true)
        {
            try
            {
                if (isEventGrid)
                {
                    grdAllComments.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
                    {
                        if (x.RowType == DataControlRowType.DataRow)
                        {
                            
                            var hdnId = x.FindControl("hdnID") as HiddenField;
                            if (hdnId != null && x.RowIndex == id)
                            {
                                hdnCommentID.Value = hdnId.Value;
                                x.Cells[0].BackColor = Color.LightGray;
                            }
                            else
                            {
                                x.Cells[0].BackColor = Color.White;
                            }
                        }
                    });
                }
                else
                {
                    grdAllComments.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
                    {
                        if (x.RowType == DataControlRowType.DataRow)
                        {
                            var hdnId = Convert.ToInt64(grdAllComments.DataKeys[x.RowIndex].Value);
                            x.Cells[0].BackColor = hdnId == id ? Color.LightGray : Color.White;
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SelectGridRow", "ViewCommentPopup", ex.Message);
            }
        }

        /// <summary>
        /// Selects the comment entry grid row.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="isEventGrid">if set to <c>true</c> [is event grid].</param>
        private void SelectCommentEntryGridRow(int id, bool isEventGrid = true)
        {
            try
            {
                if (isEventGrid)
                {
                    grdSelectedCommentThread.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
                    {
                        if (x.RowType == DataControlRowType.DataRow)
                        {
                            var hdnId = x.FindControl("hdnCommentEntryID") as HiddenField;
                            if (hdnId != null && x.RowIndex == id)
                            {
                                hdnCommentEntryID.Value = hdnId.Value;
                                x.Cells[0].BackColor = Color.LightGray;
                                var hdnUser = x.FindControl("hdnOrignator") as HiddenField;
                                hdnOriginalCommentBy.Value = hdnId != null ? hdnUser.Value.Split('[')[0].Trim().ToUpper() : hdnOriginalCommentBy.Value;
                            }
                            else
                            {
                                x.Cells[0].BackColor = Color.White;
                            }
                        }
                    });
                }
                else
                {
                    grdSelectedCommentThread.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
                    {
                        if (x.RowType == DataControlRowType.DataRow)
                        {
                            var hdnId = Convert.ToInt64(grdSelectedCommentThread.DataKeys[x.RowIndex].Value);
                            x.Cells[0].BackColor = hdnId == id ? Color.LightGray : Color.White;
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SelectCommentEntryGridRow", "ViewCommentPopup", ex.Message);
            }
        }

        /// <summary>
        /// Reloads the view mode.
        /// </summary>
        private void ReloadViewMode()
        {
            try
            {
                ulViewComment.Visible = true;
                ulAddComment.Visible = false;
                BindAllComment();
                BindddlDepartment();
                BindddlPriority();
                BindddlLocation();
                BindCommentType();
                txtAddComment.Text = string.Empty;
                txtAddComment.Visible = false;
                grdSelectedCommentThread.DataSource = null;
                grdSelectedCommentThread.DataBind();
                grdSelectedCommentThread.Visible = true;
                _disableAllCommentGrid = false;
                grdAllComments.Enabled = true;
                lnkEditComment.Enabled = false;
                lnkDeleteComment.Enabled = false;
                lnkReply.Enabled = false;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "", "SetCalander();", true);
                DisableFilter();
                txtExpirationDate.Text = string.Empty;
                dvCommentHistory.Visible = false;
                lblEditedBy.Text = string.Empty;
                lblAddedBy.Text = string.Empty;
                lblErrorMessage.Text = string.Empty;
                hdnIsDateTimeEnable.Value = "false";
                txtExpirationDate.Enabled = false;

                hdnIsDueDateEnable.Value = "false";

                divDueDate.Style.Add("display", "none");
                txtResponsibleParty.Style.Add("display", "none");
                lblResponsiblePartyText.Style.Add("display", "none");

                txtResponsibleParty.Text = string.Empty;
                txtDueDate.Text = string.Empty;
                txtDueDate.Enabled = false;
                txtResponsibleParty.Enabled = false;

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReloadViewMode", "ViewCommentPopup", ex.Message);
            }
        }

        /// <summary>
        /// Disables the filter.
        /// </summary>
        private void DisableFilter()
        {
            ddlDepartments.Enabled = false;
            ddlLocations.Enabled = false;
            ddlPriority.Enabled = false;
            ddlCommentType.Enabled = false;
            txtExpirationDate.Enabled = false;
            txtDueDate.Enabled = false;
        }

        /// <summary>
        /// Validates the comment.
        /// </summary>
        /// <returns></returns>
        private bool ValidateComment()
        {
            bool success = true;
            try
            {
                if (FormValidator.IsRequired(txtAddComment, lblErrorMessage, "Comment text")) success = false;
                if (FormValidator.IsRequired(txtExpirationDate, lblErrorMessage, "Expiration Date")) success = false;
                if (FormValidator.IsDropdownSelected(ddlCommentType, lblErrorMessage, "Comment Type")) success = false;
                if (IsValidDateTime(txtExpirationDate.Text, lblErrorMessage, "Expiration Date")) success = false;
                if (!string.IsNullOrEmpty(txtDueDate.Text) && !DateTime.TryParse(txtDueDate.Text, out DateTime dueDate))
                {
                    lblErrorMessage.Text = "Due Date is Invalid.";
                    success = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ValidateComment", "ViewCommentPopup", ex.Message);
            }
            return success;
        }

        /// <summary>
        /// Determines whether [is dropdown selected] [the specified control to validate].
        /// </summary>
        /// <param name="ControlToValidate">The control to validate.</param>
        /// <param name="ControlToShowMessage">The control to show message.</param>
        /// <param name="msg">The MSG.</param>
        /// <returns>
        ///   <c>true</c> if [is dropdown selected] [the specified control to validate]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsDropdownSelected(DropDownList ControlToValidate, Label ControlToShowMessage, string msg)
        {
            if (ControlToValidate.SelectedIndex < 1)
            {
                ControlToShowMessage.Text = "Please select an option in " + msg;
                return true;
            }
            return false;
        }


        /// <summary>
        /// Determines whether [is valid date time] [the specified value to validate].
        /// </summary>
        /// <param name="ValueToValidate">The value to validate.</param>
        /// <param name="ControlToShowMessage">The control to show message.</param>
        /// <param name="msg">The MSG.</param>
        /// <returns>
        ///   <c>true</c> if [is valid date time] [the specified value to validate]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsValidDateTime(string ValueToValidate, Label ControlToShowMessage, string msg)
        {
            DateTime value;
            if (!DateTime.TryParse(ValueToValidate, out value) || Convert.ToDateTime(ValueToValidate) < DateTime.Now)
            {
                ControlToShowMessage.Text = "Value in " + msg + " is Invalid";
                return true;
            }
            return false;
        }

        /// <summary>
        /// Audits the log.
        /// </summary>
        /// <param name="commentEntryID">The comment entry identifier.</param>
        /// <param name="viewActionID">The view action identifier.</param>
        private void AuditLog(long commentEntryID, int viewActionID)
        {
            try
            {
                CommentAuditLogEntity log = new CommentAuditLogEntity
                {
                    AuditDate = DateTime.Now,
                    CommentID = commentEntryID,
                    Location = "",
                    User = _objGetSessionInfo.LoginName,
                    ViewActionID = viewActionID
                };
                CommentAuditLogDAL dal = new CommentAuditLogDAL();
                long result = dal.InsertCommentAuditLogEntity(log);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("AuditLog", "ViewCommentPopup", ex.Message);
            }

        }
        #endregion

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlCommentType control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlCommentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            CommentTypeDal dal = new CommentTypeDal();

            try
            {
                CommentType commentType = dal.GetCommentTypesByID(Convert.ToInt64(ddlCommentType.SelectedValue));
                txtResponsibleParty.Text = string.Empty;
                divDueDate.Style.Add("display", "none");
                txtResponsibleParty.Style.Add("display", "none");
                lblResponsiblePartyText.Style.Add("display", "none");
                if (commentType != null)
                {
                    if (commentType.HasOwner == true)
                    {
                        txtResponsibleParty.Style.Add("display", "");
                        lblResponsiblePartyText.Style.Add("display", "");
                    }
                    if (commentType.HasDueDate == true)
                    {
                        divDueDate.Style.Add("display", "");
                        txtDueDate.Text = DateTime.Now.ToShortDateString();
                        txtDueDate.Enabled = true;
                        hdnIsDueDateEnable.Value = "true";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlCommentType_SelectedIndexChanged", "ViewCommentPopup", ex.Message);
            }
        }
    }
}