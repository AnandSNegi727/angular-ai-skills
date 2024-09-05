using Ati.Buckets.Models.BO.BucketView;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared.BucketApiEnums;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.Rewards.DAL;
using TripsModelsRef = Ati.Buckets.Models.BO.TripConfiguration;
using CommonSharedRef = ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Common;
using Api.ResponseModel;
using System.Web;
using System.Web.UI;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageTripType : BasePage
    {
        private GroupPermissionInfo groupPermission = null;
        private SessionInfo objSessionInfo;

        #region " Page Events "

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (this.ValidatePageOnInitialization("MANAGETRIPDEFINITION", "Manage Trip Type", ref objSessionInfo, ref groupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    SearchTripType();
                }
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        protected void lstTripTypeSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                long selectedTripTypeId = Convert.ToInt64(lstTripTypeSearch.SelectedValue);
                if (selectedTripTypeId > 0)
                {
                    TripsModelsRef.TripType tripTypeEntity = ApiHelper.RestApiAccess.GetTripTypeById(selectedTripTypeId);
                    if (tripTypeEntity != null)
                    {
                        ResetControls();
                        PopulateTripType(tripTypeEntity);
                    }
                }
            }
            catch (Exception ex)
            {
                CommonSharedRef.LoggingManager.WriteError(ex.Message);
            }
        }

        private void PopulateTripType(TripsModelsRef.TripType tripType)
        {
            txtTripTypeMain.Text = tripType.Name;
            txtTripTypeMain.ToolTip = txtTripTypeMain.Text;
            txtTripTypeDescriptionMain.Text = tripType.Description;
            txtTripTypeDescriptionMain.ToolTip = txtTripTypeDescriptionMain.Text;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControls();
            lstTripTypeSearch.SelectedIndex = -1;
        }

        #endregion

        #region " Page level functions "

        private void SearchTripType()
        {
            try
            {
                List<TripsModelsRef.TripType> list = ApiHelper.RestApiAccess.GetAllTripTypes();
                if (txtTripTypeSearch.Text != "") list = list.FindAll(x => x.Name.ToLower().Contains(txtTripTypeSearch.Text.ToLower()));
                lstTripTypeSearch.DataSource = list.OrderBy(p => p.Name);
                lstTripTypeSearch.DataTextField = CommonSharedRef.GlobalConstants.NAME;
                lstTripTypeSearch.DataValueField = CommonSharedRef.GlobalConstants.ID;
                lstTripTypeSearch.DataBind();

                //Tooltip for all items of listbox
                foreach (ListItem lst in lstTripTypeSearch.Items)
                {
                    lst.Attributes.Add("title", lst.Text);
                }
            }
            catch (Exception ex)
            {
                CommonSharedRef.LoggingManager.WriteError(ex.Message);
            }
        }

        private bool ValidateTriptTypeSetup()
        {
            if (string.IsNullOrWhiteSpace(txtTripTypeMain.Text))
            {
                lblTripTypeErrorMessage.Text = Localize("TRIP_TYPE_NAME_CANNOT_BE_LEFT_BLANK");
                lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (txtTripTypeMain.Text.ContainsSpecificSpecialCharacters())
            {
                lblTripTypeErrorMessage.Text = Localize("TRIP_TYPE_NAME_CANNOT_CONTAIN_SPECIAL_CHARACTERS");
                lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (txtTripTypeMain.Text.Length > 50)
            {
                lblTripTypeErrorMessage.Text = Localize("TRIP_TYPE_NAME_CHARACTERS_MAXIMUM_LENGTH");
                lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (txtTripTypeDescriptionMain.Text.Length > 50)
            {
                lblTripTypeErrorMessage.Text = Localize("TRIP_TYPE_DESC_CHARACTERS_MAXIMUM_LENGTH");
                lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (txtTripTypeDescriptionMain.Text.ContainsSpecificSpecialCharacters())
            {
                lblTripTypeErrorMessage.Text = Localize("TRIP_TYPE_DESC_CANNOT_CONTAIN_SPECIAL_CHARACTERS");
                lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (IsTripTypesUnChanged())
            {
                lblTripTypeErrorMessage.Text = Localize("NO_CHANGES_TO_SAVE");
                lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            return true;
        }

        public bool IsTripTypesUnChanged()
        {
            bool isChanged = false;
            try
            {
                if (lstTripTypeSearch.SelectedIndex >= 0)
                {
                    TripsModelsRef.TripType tripTypeEntity = ApiHelper.RestApiAccess.GetTripTypeById(Convert.ToInt64(lstTripTypeSearch.SelectedValue));
                    if (tripTypeEntity != null)
                    {
                        if (string.Equals(tripTypeEntity.Name, txtTripTypeMain.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                            && string.Equals(tripTypeEntity.Description, txtTripTypeDescriptionMain.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                        {
                            isChanged = true;
                        }
                    }
                }
                else
                {
                    isChanged = txtTripTypeMain.Text.Trim() == string.Empty && txtTripTypeDescriptionMain.Text.Trim() == string.Empty;
                }
            }
            catch (Exception ex)
            {
                CommonSharedRef.LoggingManager.WriteError(ex.Message);
            }
            return isChanged;
        }



        private void ResetControls()
        {
            txtTripTypeMain.Text = string.Empty;
            txtTripTypeDescriptionMain.Text = string.Empty;
            txtTripTypeMain.ToolTip = string.Empty;
            txtTripTypeDescriptionMain.ToolTip = string.Empty;
            txtTripTypeDescriptionMain.Enabled = true;
            txtTripTypeMain.Enabled = true;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;
            lblTripTypeErrorMessage.Text = string.Empty;
        }

        private void DisableControls()
        {
            lstTripTypeSearch.SelectedIndex = -1;
            txtTripTypeMain.Text = string.Empty;
            txtTripTypeMain.Enabled = false;
            txtTripTypeDescriptionMain.Text = string.Empty;
            txtTripTypeDescriptionMain.Enabled = false;
            lblTripTypeErrorMessage.Text = string.Empty;
        }

        #endregion

        #region " CRUD Operation Events "

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string errorMsg = string.Empty;
            if (ValidateTriptTypeSetup())
            {
                TripsModelsRef.TripType tripTypeEntity = new TripsModelsRef.TripType();
                tripTypeEntity.Name = txtTripTypeMain.Text.Trim();
                tripTypeEntity.Description = txtTripTypeDescriptionMain.Text.Trim();
                InsertUpdateTripType(tripTypeEntity);
            }
        }

        private void InsertUpdateTripType(TripsModelsRef.TripType tripTypeEntity, bool isUpdateOnly = false)
        {
            try
            {
                long result = -1;
                if (lstTripTypeSearch.SelectedIndex != -1)
                {
                    tripTypeEntity.ID = Convert.ToInt64(lstTripTypeSearch.SelectedValue);
                    result = ApiHelper.RestApiAccess.UpdateTripType(tripTypeEntity.ID, tripTypeEntity);
                }
                else
                {
                    result = ApiHelper.RestApiAccess.CreateTripType(tripTypeEntity);
                }

                if (result > 0)
                {
                    SearchTripType();

                    lstTripTypeSearch.SelectedValue = tripTypeEntity.ID != 0 ? tripTypeEntity.ID.ToString() : result.ToString();
                    lstTripTypeSearch_SelectedIndexChanged(null, null);

                    lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Green;
                    lblTripTypeErrorMessage.Text = Localize("TRIP_TYPE_SAVED_SUCCESSFULLY");
                }
                else
                {
                    lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblTripTypeErrorMessage.Text = Localize("ERROR_IN_SAVING_TRIP_TYPE");
                }
            }
            catch (Exception ex)
            {
                ErrorModel errorModel = null;
                bool IsSucess = TryParseHttpResponseExceptionMessage(ex.Message, out errorModel);
                if (IsSucess && errorModel != null)
                {
                    lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblTripTypeErrorMessage.Text = errorModel.Detail;
                }
                else
                {
                    lblTripTypeErrorMessage.Text = Localize("ERROR_SEE_LOG_FOR_MORE_DETAILS");
                    lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                    CommonSharedRef.LoggingManager.WriteError(ex.Message);
                }
            }
        }

        private bool TryParseHttpResponseExceptionMessage(string ExceptionMessage, out ErrorModel errorModel)
        {
            bool ParseSucess = false;
            errorModel = null;
            try
            {
                if (!string.IsNullOrEmpty(ExceptionMessage))
                {
                    string[] errors = ExceptionMessage.Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
                    if (errors != null && errors.Length == 3)
                    {
                        var apiResponseModelInstance = Newtonsoft.Json.JsonConvert.DeserializeObject<ApiResponseModel<string>>(errors[2]);
                        if (apiResponseModelInstance != null && !apiResponseModelInstance.Success && apiResponseModelInstance.Errors.Count > 0)
                        {
                            ErrorModel errorModelInstance = apiResponseModelInstance.Errors[0];
                            if (errorModelInstance != null && (Convert.ToInt32(errorModelInstance.ErrorCode) == 90058 || Convert.ToInt32(errorModelInstance.ErrorCode) == 90059 || Convert.ToInt32(errorModelInstance.ErrorCode) == 90060))
                            {
                                errorModel = errorModelInstance;
                                ParseSucess = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CommonSharedRef.LoggingManager.WriteError(ex);
            }
            return ParseSucess;
        }

        #endregion

        protected void btnAddTripType_Click(object sender, EventArgs e)
        {
            lstTripTypeSearch.SelectedIndex = -1;
            txtTripTypeMain.Enabled = true;
            txtTripTypeDescriptionMain.Enabled = true;
            ResetControls();
        }
    }
}