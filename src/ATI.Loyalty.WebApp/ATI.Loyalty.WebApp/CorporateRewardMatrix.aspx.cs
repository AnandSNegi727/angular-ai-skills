using BUSINESS.Manager;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class CorporateRewardMatrix : System.Web.UI.Page
    {
        /// <summary>
        /// The object corporate reward
        /// </summary>
        CorporateRewardManager ObjCorporateReward = new CorporateRewardManager();
        /// <summary>
        /// The object session information
        /// </summary>
        SessionInfo objSessionInfo = new SessionInfo();
        /// <summary>
        /// The group permission
        /// </summary>
        GroupPermissionInfo groupPermission = new GroupPermissionInfo();
        /// <summary>
        /// The rating type identifier
        /// </summary>
        long ratingTypeID = 0;
        /// <summary>
        /// The void table
        /// </summary>
        private const string VOID_TABLE = "Void Table";
        /// <summary>
        /// The rating type name
        /// </summary>
        private const string RATING_TYPE_NAME = "RatingTypeName";
        /// <summary>
        /// The rating type identifier
        /// </summary>
        private const string RATING_TYPE_ID = "RatingTypeID";
        /// <summary>
        /// The select
        /// </summary>
        private const string SELECT = "Select";

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                    groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

                if (!IsPostBack)
                {
                    ResetControls();
                    DisableControls(false);
                    ddlStatus_SelectedIndexChanged(null, null);
                    BindEarningSource(ratingTypeID);
                    BindRatingType();
                }
                System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "CorporateRewardMatrix.aspx.cs", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateControls())
                {
                    long res = 0;
                    SessionInfo objSessionInfo = new SessionInfo();
                    objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    CorpRewardMatrix objCorporateRewardMatrix = new CorpRewardMatrix();
                    objCorporateRewardMatrix.RewardMatrixName = txtRewardMatrixName.Text;
                    if (lstRatingMatrix.SelectedValue != null && lstRatingMatrix.SelectedValue != "")
                        objCorporateRewardMatrix.ID = Convert.ToInt64(lstRatingMatrix.SelectedValue);
                    if (ddlRatingType.SelectedValue != null)
                        objCorporateRewardMatrix.RatingTypeID = Convert.ToInt64(ddlRatingType.SelectedValue);
                    if (ddlEarningSource.SelectedValue != null)
                        objCorporateRewardMatrix.RatingEarningSourceId = Convert.ToInt64(ddlEarningSource.SelectedValue);
                    objCorporateRewardMatrix.CorporateRewardID = Convert.ToInt64(Session["CorporateRewardID"].ToString());
                    if (txtFactor.Text != "")
                        objCorporateRewardMatrix.Factor = Convert.ToInt64(txtFactor.Text);
                    if (txtBasis.Text != "")
                        objCorporateRewardMatrix.Basis = Convert.ToInt64(txtBasis.Text);
                    objCorporateRewardMatrix.Active = chkActive.Checked;
                    objCorporateRewardMatrix.CreatedBy = objSessionInfo.LoginName;
                    objCorporateRewardMatrix.UpdatedBy = objSessionInfo.LoginName;
                    res = ObjCorporateReward.CorporateRewardMatrixInsUpd(objCorporateRewardMatrix);
                    if (res != 0)
                    {
                        ResetControls();
                        DisableControls(false);
                        ddlStatus_SelectedIndexChanged(null, null);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "CorporateRewardMatrix.aspx.cs", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControls();
            DisableControls(false);
            ddlStatus_SelectedIndexChanged(null, null);
        }

        #region RatingType List
        /// <summary>
        /// Binds the type of the rating.
        /// </summary>
        private void BindRatingType()
        {
            List<CorpRewardMatrix> lstRatingType = ObjCorporateReward.GetAllRatingType();
            lstRatingType = lstRatingType.Where(x => x.RatingTypeName != VOID_TABLE).ToList();
            if (lstRatingType.Count > 0 && lstRatingType != null)
            {
                lstRatingType.Insert(0, new CorpRewardMatrix() { RatingTypeID = 0, RatingTypeName = SELECT });
                ddlRatingType.DataSource = lstRatingType;
                ddlRatingType.DataTextField = RATING_TYPE_NAME;
                ddlRatingType.DataValueField = RATING_TYPE_ID;
                ddlRatingType.DataBind();
            }
        }

        /// <summary>
        /// Binds the rating matrix.
        /// </summary>
        private void BindRatingMatrix()
        {
            lstRatingMatrix.DataSource = ObjCorporateReward.GetCorpRewardMatrix(null, null);
            lstRatingMatrix.DataTextField = "RewardMatrixName";
            lstRatingMatrix.DataValueField = "ID";
            lstRatingMatrix.DataBind();
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstRatingMatrix control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstRatingMatrix_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetControls();
            DisableControls(true);
            if (Session["CorporateRewardID"] != null)
                DisplayRatingMatrix(Convert.ToInt64(lstRatingMatrix.SelectedValue), Convert.ToInt64(Session["CorporateRewardID"].ToString()));
        }
        #endregion

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlRatingType control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlRatingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ratingTypeID = Convert.ToInt64(ddlRatingType.SelectedValue);
            BindEarningSource(ratingTypeID);
        }

        #region Earning Source
        /// <summary>
        /// Binds the earning source.
        /// </summary>
        /// <param name="ratingTypeID">The rating type identifier.</param>
        private void BindEarningSource(long ratingTypeID)
        {
            List<CorpRewardEarningSource> liEarnings = ObjCorporateReward.GetCorporateRewardEarningSource(ratingTypeID);
            liEarnings.Insert(0, new CorpRewardEarningSource() { RatingTypeID = 0, RatingSource = "Select" });
            ddlEarningSource.DataSource = liEarnings;
            ddlEarningSource.DataTextField = "RatingSource";
            ddlEarningSource.DataValueField = "ID";
            ddlEarningSource.DataBind();
        }
        #endregion

        /// <summary>
        /// Displays the rating matrix.
        /// </summary>
        /// <param name="RewardMatrix">The reward matrix.</param>
        /// <param name="corporateRewardID">The corporate reward identifier.</param>
        private void DisplayRatingMatrix(long RewardMatrix, long corporateRewardID)
        {
            try
            {
                List<CorpRewardMatrix> lstCorpRewardMatrix = new List<CorpRewardMatrix>();
                lstCorpRewardMatrix = ObjCorporateReward.GetCorpRewardMatrix(RewardMatrix, corporateRewardID);
                if (lstCorpRewardMatrix.Count > 0)
                {
                    txtRewardMatrixName.Text = lstCorpRewardMatrix[0].RewardMatrixName.Trim();
                    if (lstCorpRewardMatrix[0].RatingTypeID.ToString() != null)
                    {
                        ddlRatingType.SelectedValue = lstCorpRewardMatrix[0].RatingTypeID.ToString();
                        ratingTypeID = Convert.ToInt64(ddlRatingType.SelectedValue);
                        BindEarningSource(ratingTypeID);

                        if (lstCorpRewardMatrix[0].RatingEarningSourceId.ToString() != null)
                            ddlEarningSource.SelectedValue = lstCorpRewardMatrix[0].RatingEarningSourceId.ToString();
                    }

                    chkActive.Checked = lstCorpRewardMatrix[0].Active;
                    if (lstCorpRewardMatrix[0].Basis.ToString() != "0")
                        txtBasis.Text = lstCorpRewardMatrix[0].Basis.ToString();
                    if (lstCorpRewardMatrix[0].Factor.ToString() != "0")
                        txtFactor.Text = lstCorpRewardMatrix[0].Factor.ToString();
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGroupProperty", "RainmakerPropertyGroup.aspx.cs", ex.Message);
            }
        }

        /// <summary>
        /// Validates the controls.
        /// </summary>
        /// <returns></returns>
        private bool ValidateControls()
        {
            if (string.IsNullOrEmpty(txtRewardMatrixName.Text))
            {
                lblError.Text = "Please provide Reward Matrix Name.";
                return true;
            }
            if (ddlRatingType.SelectedIndex <= 0)
            {
                lblError.Text = "Please provide Rating Type.";
                return true;
            }

            if (string.IsNullOrEmpty(txtBasis.Text))
            {
                lblError.Text = "Please provide Basis value.";
                return true;
            }
            else if (Convert.ToInt64(txtBasis.Text) <= 0)
            {
                lblError.Text = "Basis value should be greater than 0.";
                return true;
            }

            if (string.IsNullOrEmpty(txtFactor.Text))
            {
                lblError.Text = "Please provide Factor value.";
                return true;
            }
            else if (Convert.ToInt64(txtFactor.Text) <= 0)
            {
                lblError.Text = "Factor value should be greater than 0.";
                return true;
            }

            if (ddlEarningSource.SelectedIndex <= 0)
            {
                lblError.Text = "Please provide Earning Source.";
                return true;
            }

            #region CheckFor Duplicate RatingType
            List<CorpRewardMatrix> lstCorpRewardMatrix = new List<CorpRewardMatrix>();
            lstCorpRewardMatrix = ObjCorporateReward.GetCorpRewardMatrix(null, Convert.ToInt64(Session["CorporateRewardID"].ToString()));
            if (lstCorpRewardMatrix.Count > 0 && lstCorpRewardMatrix != null)
            {
                lstCorpRewardMatrix = lstCorpRewardMatrix.FindAll(x => x.RatingTypeName.ToLower().Contains(ddlRatingType.SelectedItem.Text.ToLower()) && x.Active == true);
                if (lstCorpRewardMatrix.Count > 0)
                {
                    if (lstRatingMatrix.SelectedValue != null && lstRatingMatrix.SelectedValue != "")
                    {
                        if (lstCorpRewardMatrix[0].ID != Convert.ToInt64(lstRatingMatrix.SelectedValue))
                        {
                            lblError.Text = "Rating Type already exists.";
                            return true;
                        }
                    }
                    else
                    {
                        lblError.Text = "Rating Type already exists.";
                        return true;
                    }
                }
            }
            #endregion

            return false;
        }

        /// <summary>
        /// Resets the controls.
        /// </summary>
        private void ResetControls()
        {
            txtRewardMatrixName.Text = string.Empty;
            txtFactor.Text = string.Empty;
            txtBasis.Text = string.Empty;
            lblError.Text = string.Empty;
            chkActive.Checked = true;
            ddlRatingType.SelectedIndex = 0;
            ddlEarningSource.SelectedIndex = 0;
        }

        /// <summary>
        /// Disables the controls.
        /// </summary>
        /// <param name="value">if set to <c>true</c> [value].</param>
        private void DisableControls(bool value)
        {
            txtRewardMatrixName.Enabled = value;
            txtFactor.Enabled = value;
            txtBasis.Enabled = value;
            chkActive.Enabled = value;
            ddlRatingType.Enabled = value;
            ddlEarningSource.Enabled = value;
            if (groupPermission.ADJUSTREWARDMATRIX == false)
            {
                btnSave.Enabled = false;
                btnAddRewardMatrix.Enabled = false;
            }
            else
            {
                btnSave.Enabled = value;
                btnAddRewardMatrix.Enabled = true;
            }

            btnCancel.Enabled = value;
        }

        /// <summary>
        /// Handles the Click event of the btnAddRewardMatrix control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddRewardMatrix_Click(object sender, EventArgs e)
        {
            DisableControls(true);
            ResetControls();
            lstRatingMatrix.ClearSelection();
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetControls();

            List<CorpRewardMatrix> lstAllRewardMatrix = ObjCorporateReward.GetCorpRewardMatrix(null, Convert.ToInt64(Session["CorporateRewardID"].ToString()));

            if (ddlStatus.SelectedItem.Text.Equals("Active", StringComparison.InvariantCultureIgnoreCase))
            {
                lstAllRewardMatrix = lstAllRewardMatrix.Where(x => x.Active == true).ToList();
            }
            else if (ddlStatus.SelectedItem.Text.Equals("Inactive", StringComparison.InvariantCultureIgnoreCase))
            {
                lstAllRewardMatrix = lstAllRewardMatrix.Where(x => x.Active == false).ToList();
            }

            lstRatingMatrix.DataSource = lstAllRewardMatrix;
            lstRatingMatrix.DataTextField = "RewardMatrixName";
            lstRatingMatrix.DataValueField = "ID";
            lstRatingMatrix.DataBind();

            ResetControls();
            DisableControls(false);
        }
    }
}