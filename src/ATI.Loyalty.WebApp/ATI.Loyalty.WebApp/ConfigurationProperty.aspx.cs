using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class ConfigurationProperty : BasePage
    {
        #region Private constants
        private const string PBT_PROMO_METHOD = "PBTPromoMethod";
        private const string PROMO_LOCAL_CONTROLLED = "N";
        private const string REGION_ID = "RegionID";
        private const string PROP_CODE = "PropCode";
        private const string TIME_ZONE = "TimeZone";
        private const string IS_PROMO_PLAYED_MGMD = "IsPromoPlayedMGMD";
        private const string ID_ALREADY_EXISTS = "ID_ALREADY_EXISTS";
        private const string PROPERTY_ADDED = "PROPERTY_ADDED";
        private const string PROPERTY_UPDATED = "PROPERTY_UPDATED";
        private const string Delete_Alert_Key = "DeleteAlert";
        private const string InvalidPromoMethod_Key = "InvalidPromoMethod";
        private const string PromoLocalControlled_Key = "PromoLocalControlled";
        private const string UniversalPromoControlledUniverse_Key = "UniversalPromoControlledUniverse";
        private const string UniversalPromoControlledLocal_Key = "UniversalPromoControlledLocal";
        private const string NoPropertyMsg_Key = "NoPropertyMsg";
        private const string OasisCasinoCode_Key = "OasisCasinoCode";
        private const string CompExchangeLevel_Key = "CompExchangeLevel";
        private const string CorpPropID_Key = "CorpPropID";
        private const string PropCode_Key = "PropCode";
        private const string ZipCode_Key = "ZipCode";
        private const string PropertyDescription_Key = "PropertyDescription";
        private const string PropertyName_Key = "PropertyName";
        private const string PropertyID_Key = "PropertyID";
        private const string CorpPropIDValidationMsg_Key = "CorpPropIDValidationMsg";
        private const string PropCodeValidationMsg_Key = "PropCodeValidationMsg";
        private const string DiscretionaryCompMethodValidationMsg_Key = "DiscretionaryCompMethodValidationMsg";
        private const string CompExchangeLevelValidationMsg_Key = "CompExchangeLevelValidationMsg";
        private const string ZipCodeValidationMsg_Key = "ZipCodeValidationMsg";
        private const string PropertyInfo = "PropertyInfo";
        private const string InvalidPropertyCode = "InvalidPropertyCode";
        private const string InvalidPropertyCodeMessage = "InvalidPropertyCodeMessage";
        #endregion

        /// <summary>
        /// The object session information
        /// </summary>
        SessionInfo objSessionInfo;

        #region private variables

        private const long UNIVERSAL_PROPERTY_ID = 21;
        private const string PROPERTIESINFO = "PropertiesInfo";

        /// <summary>
        /// The sb
        /// </summary>
        private static string sb, adsgroup;
        /// <summary>
        /// The global privillage
        /// </summary>
        private static bool _GlobalPrivillage;
        /// <summary>
        /// currentSavedPromoMethod
        /// </summary>
        private static string currentSavedPromoMethod = string.Empty;

        private Dictionary<string, string> promo_methods = new Dictionary<string, string>();
        /// <summary>
        /// The object group permission
        /// </summary>
        GroupPermissionInfo objGroupPermission;
        /// <summary>
        /// The object configuration property manager
        /// </summary>
        ConfigurationPropertyManager objConfigurationPropertyManager = new ConfigurationPropertyManager();
        
        #endregion

        #region SET PERMISSIONS

        /// <summary>
        /// Sets the permissions.
        /// </summary>
        private void SetPermissions()
        {
            try
            {
                lnkAddProperty.Visible = objGroupPermission.ADDPROPCONFIG && objGroupPermission.EDITPROPCONFIG;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        #endregion

        #region private Methods

        /// <summary>
        /// Binds the region.
        /// </summary>
        private void BindRegion()
        {
            DataSet dsRegion = new DataSet();
            dsRegion = objConfigurationPropertyManager.getRegions();
            if (dsRegion.Tables.Count > 0)
            {
                if (dsRegion.Tables[0].Rows.Count > 0)
                {
                    ddlRegion.DataSource = dsRegion.Tables[0];
                    ddlRegion.DataTextField = "RegionName";
                    ddlRegion.DataValueField = "RegionID";
                    ddlRegion.DataBind();
                }
            }
        }

        private void BindTimeZone()
        {
            DataSet dsTimeZone = objConfigurationPropertyManager.GetTimeZones();
            if (dsTimeZone.Tables.Count > 0)
            {
                if (dsTimeZone.Tables[0].Rows.Count > 0)
                {
                    dsTimeZone.Tables[0].DefaultView.Sort = "StandardName ASC";
                    ddlTimeZone.DataSource = dsTimeZone.Tables[0];
                    ddlTimeZone.DataTextField = "StandardName";
                    ddlTimeZone.DataValueField = "StandardName";
                    ddlTimeZone.DataBind();
                }
            }
        }

        /// <summary>
        /// Displays the property.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        private void DisplayProperty(long PropertyID)
        {
            ResetProperty();
            // local variable to hold temporary value for any column.
            string tempStringValue = string.Empty;
            DataSet dsProperty = new DataSet();

            //dsProperty = objConfigurationPropertyManager.getConfigurationPropertyWithCasinoCode(PropertyID.ToString(), _GlobalPrivillage);

            dsProperty = objConfigurationPropertyManager.getSingleConfigurationPropertyWithCasinoCode(PropertyID);

            //hidPropertyID.Value = PropertyID.ToString();
            txtID.Enabled = false;
            txtID.Text = Convert.ToString(dsProperty.Tables[0].Rows[0]["PropertyID"]);
            txtPropertyName.Text = Convert.ToString(dsProperty.Tables[0].Rows[0]["PropertyName"]);
            txtPropertyDescription.Text = Convert.ToString(dsProperty.Tables[0].Rows[0]["PropertyDesc"]);


            tempStringValue = dsProperty.Tables[0].Rows[0][REGION_ID].ToString(); // overriding tempValue for RegionID.
            if (!string.IsNullOrWhiteSpace(tempStringValue))
            {
                ddlRegion.SelectedValue = tempStringValue;
            }

            txtZip.Text = Convert.ToString(dsProperty.Tables[0].Rows[0]["ZipCode"]);
            txtPropCode.Text = Convert.ToString(dsProperty.Tables[0].Rows[0][PROP_CODE]);
            txtCorpProp.Text = Convert.ToString(dsProperty.Tables[0].Rows[0]["CorpProp"]);
            txtCorpPropMsg.Text = Convert.ToString(dsProperty.Tables[0].Rows[0]["CorpPropMsg"]);
            tempStringValue = Convert.ToString(dsProperty.Tables[0].Rows[0][TIME_ZONE]); // overriding tempValue for TimeZOne.
            if (!string.IsNullOrWhiteSpace(tempStringValue))
            {
                ddlTimeZone.SelectedValue = tempStringValue;
            }


            txtCompXchLevel.Text = Convert.ToString(dsProperty.Tables[0].Rows[0]["CompXchLevel"]);
            txtTimeZoneDiff.Text = Convert.ToString(dsProperty.Tables[0].Rows[0]["TimeZoneDiff"]);
            chkActive.Checked = lnkDeleteProperty.Visible = Convert.ToBoolean(dsProperty.Tables[0].Rows[0]["Active"]);
            chkCalcComps.Checked = Convert.ToBoolean(dsProperty.Tables[0].Rows[0]["CalcComps"]);
            chkCalcPoints.Checked = Convert.ToBoolean(dsProperty.Tables[0].Rows[0]["CalcPoints"]);
            chkCalcTierPoints.Checked = Convert.ToBoolean(dsProperty.Tables[0].Rows[0]["CalcTierPoints"]);
            chkIncludeFreePlay.Checked = Convert.ToBoolean(dsProperty.Tables[0].Rows[0]["IncludeFreePlay"]);
            chkCompOnDAP.Checked = Convert.ToBoolean(dsProperty.Tables[0].Rows[0]["CompOnDAP"]);
            chkCompXchContributeForeign.Checked = Convert.ToBoolean(dsProperty.Tables[0].Rows[0]["CompXchContributeForeign"]);
            chkDaylightSavingEnabled.Checked = Convert.ToBoolean(dsProperty.Tables[0].Rows[0]["DaylightSavingEnabled"]);
            chkCompXchEnabled.Checked = Convert.ToBoolean(dsProperty.Tables[0].Rows[0]["CompXchEnabled"]);
            chkDiscComp.Checked = Convert.ToBoolean(dsProperty.Tables[0].Rows[0]["DiscComp"]);
            txtboxOasisCasinoCode.Text = dsProperty.Tables[0].Rows[0]["OasisCasinoCode"].ToString();
            IncludePromoPlayedCheckBox.Checked = DataParser.CastToBool(dsProperty.Tables[0].Rows[0][IS_PROMO_PLAYED_MGMD]);
            tempStringValue = MapPromoMethodValueToDisplay(dsProperty.Tables[0].Rows[0][PBT_PROMO_METHOD].ToString());// overriding tempValue for PromoMethod.
            chkNonCasino.Checked = dsProperty.Tables[0].Rows[0]["IsNonCasino"] != DBNull.Value && Convert.ToBoolean(dsProperty.Tables[0].Rows[0]["IsNonCasino"]);

            if (!string.IsNullOrWhiteSpace(tempStringValue))
            {
                ddPromoMethod.SelectedValue = tempStringValue;
            }

            currentSavedPromoMethod = MapPromoMethodDisplayToValue(ddPromoMethod.SelectedValue);

            if (dsProperty.Tables[0].Rows[0]["ChildProperty"] != DBNull.Value)
            {
                //Current property is a child property

                chkChildProperty.Checked = Convert.ToBoolean(dsProperty.Tables[0].Rows[0]["ChildProperty"]);

                if (chkChildProperty.Checked)
                {
                    //Property is a child property
                    //Disable user from checking the child property check box again
                    chkChildProperty.Enabled = false;

                    //Display the parent property
                    lblParentProperty.Visible = !lblParentProperty.Visible;
                    dropDownListParentProperty.Visible = !dropDownListParentProperty.Visible;
                    try
                    {
                        if (dsProperty != null && dsProperty.Tables.Count > 0 && dsProperty.Tables[0].Rows.Count > 0 && dsProperty.Tables[0].Rows[0]["ParentPropertyID"] != null)
                            dropDownListParentProperty.SelectedValue = dsProperty.Tables[0].Rows[0]["ParentPropertyID"].ToString();
                    }
                    catch(Exception ex)
                    {                        
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                    }
                    
                    dropDownListParentProperty.Enabled = false;
                }
                else
                {
                    //Enable the option to update the current property to be a child property
                    //Update the possible items in the drop down list not to include itself.
                    SetParentPropertyDropdownList(Convert.ToInt64(txtID.Text));
                    chkChildProperty.Enabled = true;
                }
            }
            else
            {
                //Current property is not a child property
                long propertyId = Convert.ToInt64(txtID.Text);
                //If it has a child, then it can't become a child
                if (PropertyHasChildProperty(propertyId))
                {
                    //Property has a child property.  Therefore it can't be child property
                    chkChildProperty.Checked = false;
                    chkChildProperty.Enabled = false;
                }
                else
                {
                    //Property is eligible to be updated to child property.
                    //Enable the option to update the current property to be a child property
                    //Update the possible items in the drop down list not to include itself.
                    SetParentPropertyDropdownList(propertyId);
                    chkChildProperty.Checked = false;
                    chkChildProperty.Enabled = true;
                }
            }
        }


        private bool PropertyHasChildProperty(long propertyId)
        {
            bool response = false;

            DataSet dsProperty = objConfigurationPropertyManager.getConfigurationPropertyWithCasinoCode(sb, _GlobalPrivillage);

            DataTable dtFilteredTable = new DataTable();
            foreach (DataRow dr in dsProperty.Tables[0].Rows)
            {
                //adding rows that contain filter to new datarow which gets added to new datable which gets added to new dataset
                if (dr["PropertyName"].ToString().ToLower().Contains(txtFilter.Text.ToLower()))
                {
                    if (dr["ParentPropertyID"] != DBNull.Value)
                    {
                        long currParentPropertyId = Convert.ToInt64(dr["ParentPropertyID"].ToString());

                        if (currParentPropertyId == propertyId)
                        {
                            return true;
                        }
                    }
                }
            }

            return response;
        }



        #region Saving & Validation
        /// <summary>
        /// Determines whether the specified one is required.
        /// </summary>
        /// <param name="one">The one.</param>
        /// <param name="Msg">The MSG.</param>
        /// <returns>
        ///   <c>true</c> if the specified one is required; otherwise, <c>false</c>.
        /// </returns>
        private bool IsRequired(TextBox one, string Msg)
        {
            if (string.IsNullOrWhiteSpace(one.Text))
            {
                
                lblMessage.Text = $"{Msg}{Globalize(GlobalResourceKeys.IS_REQUIRED_KEY)}";
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>
        /// Determines whether [is valid int] [the specified one].
        /// </summary>
        /// <param name="one">The one.</param>
        /// <param name="Msg">The MSG.</param>
        /// <returns>
        ///   <c>true</c> if [is valid int] [the specified one]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsValidInt(TextBox one, string Msg)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = $"{Msg}{Globalize(GlobalResourceKeys.IS_INVALID_KEY)}";
                return true;
            }
            else
            {
                if (tmp <= 0)
                {
                    lblMessage.Text = $"{Msg}{Globalize(GlobalResourceKeys.IS_INVALID_KEY)}";
                    return true;
                }
                return false;
            }
        }
        /// <summary>
        /// Determines whether [is invalid zip code] [the specified one].
        /// </summary>
        /// <param name="one">The one.</param>
        /// <param name="Msg">The MSG.</param>
        /// <returns>
        ///   <c>true</c> if [is invalid zip code] [the specified one]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsInvalidZipCode(TextBox one, string Msg)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = $"{Msg}{Globalize(GlobalResourceKeys.IS_INVALID_KEY)}";
                return true;
            }
            else if (one.Text.Length != 5)
            {
                lblMessage.Text = $"{Msg}{Globalize(GlobalResourceKeys.IS_INVALID_KEY)} {Localize(ZipCodeValidationMsg_Key)}";
                return true;
            }
            else
            {
                if (tmp <= 0)
                {
                    lblMessage.Text = $"{Msg}{Globalize(GlobalResourceKeys.IS_INVALID_KEY)}";
                    return true;
                }
                return false;
            }
        }
        /// <summary>
        /// Determines whether [is invalid offset] [the specified one].
        /// </summary>
        /// <param name="one">The one.</param>
        /// <param name="Msg">The MSG.</param>
        /// <returns>
        ///   <c>true</c> if [is invalid offset] [the specified one]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsInvalidOffset(TextBox one, string Msg)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = $"{Msg}{Globalize(GlobalResourceKeys.IS_INVALID_KEY)}";
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Determines whether [is invalid comp exchange level] [the specified one].
        /// </summary>
        /// <param name="one">The one.</param>
        /// <param name="Msg">The MSG.</param>
        /// <returns>
        ///   <c>true</c> if [is invalid comp exchange level] [the specified one]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsInvalidCompExchangeLevel(TextBox one, string Msg)
        {
            if (one.Text.Length != 1)
            {
                lblMessage.Text = $"{Msg}{Globalize(GlobalResourceKeys.IS_INVALID_KEY)} {Localize(CompExchangeLevelValidationMsg_Key)}";
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Validate if Property CorpProp & CorpProp Message is valid.
        /// </summary>
        /// <param name="corpProp"></param>
        /// <param name="corpPropMessage"></param>
        /// <returns></returns>
        private bool IsValidPropertyCode(string corpProp, string corpPropMessage)
        {
            var configurationPropertyManager = new ConfigurationPropertyManager();
            var prefixes = configurationPropertyManager.GetCardPrefix(null);
            if(prefixes?.Exists(x => x.CardPrefix.Equals(corpProp, StringComparison.InvariantCultureIgnoreCase)) == true)
            {
                string safeCorpProp = WebUtility.HtmlEncode(corpProp);
                lblMessage.Text = string.Format(Localize(InvalidPropertyCode), safeCorpProp);
            }
            else if (prefixes?.Exists(x => x.CardPrefix.Equals(corpPropMessage, StringComparison.InvariantCultureIgnoreCase)) == true)
            {
                string safeMessage = WebUtility.HtmlEncode(corpPropMessage);
                lblMessage.Text = string.Format(Localize(InvalidPropertyCodeMessage), safeMessage);
            }
            else
            {
                lblMessage.Text = string.Empty;
            }
            
            return !(prefixes?.Exists(x => x.CardPrefix.Equals(corpProp, StringComparison.InvariantCultureIgnoreCase) || x.CardPrefix.Equals(corpPropMessage, StringComparison.InvariantCultureIgnoreCase)) == true);
        }
        

        /// <summary>
        /// Determines whether [is invalid property code] [the specified one].
        /// </summary>
        /// <param name="one">The one.</param>
        /// <param name="Msg">The MSG.</param>
        /// <returns>
        ///   <c>true</c> if [is invalid property code] [the specified one]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsInvalidPropCode(TextBox one, string Msg)
        {
            if (one.Text.Length > 5)
            {
                lblMessage.Text = $"{Msg}{Globalize(GlobalResourceKeys.IS_INVALID_KEY)} {Localize(PropCodeValidationMsg_Key)}";
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>
        /// Determines whether [is invalid corp property identifier] [the specified one].
        /// </summary>
        /// <param name="one">The one.</param>
        /// <param name="Msg">The MSG.</param>
        /// <returns>
        ///   <c>true</c> if [is invalid corp property identifier] [the specified one]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsInvalidCorpPropID(TextBox one, string Msg)
        {
            if (one.Text.Length > 4)
            {
                lblMessage.Text = $"{Msg}{Globalize(GlobalResourceKeys.IS_INVALID_KEY)} {Localize(CorpPropIDValidationMsg_Key)}";
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Valids the property.
        /// </summary>
        /// <returns></returns>
        private bool ValidProperty()
        {
            if (IsValidInt(txtID, Localize(PropertyID_Key))) return false;
            if (IsRequired(txtPropertyName, Localize(PropertyName_Key))) return false;
            if (IsRequired(txtPropertyDescription, Localize(PropertyDescription_Key))) return false;
            if (IsInvalidZipCode(txtZip, Localize(ZipCode_Key))) return false;
            if (IsInvalidPropCode(txtPropCode, Localize(PropCode_Key))) return false;
            if (IsInvalidCorpPropID(txtCorpProp, Localize(CorpPropID_Key))) return false;
            if (IsInvalidOffset(txtTimeZoneDiff, Globalize(GlobalResourceKeys.Offset_Key))) return false;
            if (IsInvalidCompExchangeLevel(txtCompXchLevel, Localize(CompExchangeLevel_Key))) return false;
            if (IsRequired(txtboxOasisCasinoCode, Localize(OasisCasinoCode_Key)))  return false;
            if (!IsValidPropertyCode(txtCorpProp.Text, txtCorpPropMsg.Text)) return false;

            return true;
        }

        #endregion

        /// <summary>
        /// Resets the property.
        /// </summary>
        private void ResetProperty()
        {
            txtID.Enabled = false;
            txtID.Text = string.Empty;
            txtPropertyName.Text = string.Empty;
            txtPropertyDescription.Text = string.Empty;
            ddlRegion.SelectedIndex = -1;
            txtZip.Text = string.Empty;
            txtPropCode.Text = string.Empty;
            txtCorpProp.Text = string.Empty;
            txtCorpPropMsg.Text = string.Empty;
            ddlTimeZone.SelectedIndex = 0;
            txtCompXchLevel.Text = string.Empty;
            txtTimeZoneDiff.Text = string.Empty;
            chkActive.Checked = false;
            IncludePromoPlayedCheckBox.Checked = false;
            chkCalcComps.Checked = false;
            chkCalcPoints.Checked = false;
            chkCalcTierPoints.Checked = false;
            chkIncludeFreePlay.Checked = false;
            chkCompOnDAP.Checked = false;
            chkCompXchContributeForeign.Checked = false;
            chkDaylightSavingEnabled.Checked = false;
            chkCompXchEnabled.Checked = false;
            chkDiscComp.Checked = false;
            chkChildProperty.Checked = false;
            chkChildProperty.Enabled = true;
            lblParentProperty.Visible = false;
            dropDownListParentProperty.Visible = false;
            txtboxOasisCasinoCode.Text = string.Empty;
            ddPromoMethod.SelectedIndex = 0;
            currentSavedPromoMethod = string.Empty;
            chkNonCasino.Checked = false;
            lnkDeleteProperty.Visible = false;
        }
        /// <summary>
        /// Searches the property.
        /// </summary>
        private void SearchProperty()
        {
            DataSet dsProperty = new DataSet();
            DataSet dsFilteredProperty = new DataSet();
            DataTable dtFilteredTable = new DataTable();

            DataColumn dc1 = new DataColumn("PropertyID", typeof(long));
            dtFilteredTable.Columns.Add(dc1);

            DataColumn dc2 = new DataColumn("PropertyTypeDesc", typeof(string));
            dtFilteredTable.Columns.Add(dc2);

            DataColumn dc3 = new DataColumn("ChildProperty", typeof(bool));
            dtFilteredTable.Columns.Add(dc3);

            DataColumn dc4 = new DataColumn("ParentPropertyID", typeof(long));
            dtFilteredTable.Columns.Add(dc4);


            DataTable dtParentProperties = dtFilteredTable.Clone();

            try
            {

                dsProperty = objConfigurationPropertyManager.getConfigurationPropertyWithCasinoCode(sb, _GlobalPrivillage);

                DataRow row;
                foreach (DataRow dr in dsProperty.Tables[0].Rows)
                {
                    if (dr["PropertyName"].ToString().ToLower().Contains(txtFilter.Text.ToLower()))
                    {
                        row = dtFilteredTable.NewRow();
                        row["PropertyID"] = Convert.ToInt64(dr["PropertyID"].ToString());
                        row["PropertyTypeDesc"] = dr["PropertyName"].ToString();

                        if (dr["ChildProperty"] != DBNull.Value)
                        {
                            row["ChildProperty"] = Convert.ToBoolean(dr["ChildProperty"].ToString());
                        }
                        else
                        {
                            row["ChildProperty"] = false;
                        }

                        if (dr["ParentPropertyID"] != DBNull.Value)
                        {
                            row["ParentPropertyID"] = Convert.ToInt64(dr["ParentPropertyID"].ToString());
                        }
                        else
                        {
                            if (Convert.ToInt64(dr["PropertyID"].ToString()) != UNIVERSAL_PROPERTY_ID)
                            {
                                //This property is not a child.
                                row["ParentPropertyID"] = -1;

                            }
                            DataRow parentRow = dtParentProperties.NewRow();
                            parentRow["PropertyID"] = Convert.ToInt64(dr["PropertyID"].ToString());
                            parentRow["PropertyTypeDesc"] = dr["PropertyName"].ToString();
                            dtParentProperties.Rows.Add(parentRow);
                        }

                        dtFilteredTable.Rows.Add(row);
                    }
                }

                dsFilteredProperty.Tables.Add(dtFilteredTable);


                if (dsFilteredProperty.Tables[0].Rows.Count > 0)
                {
                    lstProperty.DataSource = dsFilteredProperty;
                    lstProperty.DataTextField = "PropertyTypeDesc";
                    lstProperty.DataValueField = "PropertyID";
                    lstProperty.DataBind();

                    dropDownListParentProperty.DataSource = dtParentProperties;
                    dropDownListParentProperty.DataTextField = "PropertyTypeDesc";
                    dropDownListParentProperty.DataValueField = "PropertyID";
                    dropDownListParentProperty.DataBind();
                }
                else
                {
                    lblMessage.Text = Localize(NoPropertyMsg_Key);
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                dsProperty = null;
                dsFilteredProperty = null;
            }

            ResetProperty();
            btnSave.Visible = false;
        }

        private void SetParentPropertyDropdownList(long currentPropertyIdSelected)
        {
            DataSet dsProperty = objConfigurationPropertyManager.getConfigurationPropertyWithCasinoCode(sb, _GlobalPrivillage);

            DataTable dtFilteredTable = new DataTable();
            DataSet dsFilteredProperty = new DataSet();

            DataColumn dc1 = new DataColumn("PropertyID", typeof(long));
            dtFilteredTable.Columns.Add(dc1);

            DataColumn dc2 = new DataColumn("PropertyTypeDesc", typeof(string));
            dtFilteredTable.Columns.Add(dc2);

            DataColumn dc3 = new DataColumn("ChildProperty", typeof(bool));
            dtFilteredTable.Columns.Add(dc3);

            DataColumn dc4 = new DataColumn("ParentPropertyID", typeof(long));
            dtFilteredTable.Columns.Add(dc4);

            DataRow row;
            foreach (DataRow dr in dsProperty.Tables[0].Rows)
            {
                //adding rows that contain filter to new datarow which gets added to new datable which gets added to new dataset
                if (dr["PropertyName"].ToString().ToLower().Contains(txtFilter.Text.ToLower()))
                {
                    row = dtFilteredTable.NewRow();
                    row["PropertyID"] = Convert.ToInt64(dr["PropertyID"].ToString());

                    if ((Convert.ToInt64(dr["PropertyID"].ToString()) != currentPropertyIdSelected) || (currentPropertyIdSelected == -1))
                    {
                        row["PropertyTypeDesc"] = dr["PropertyName"].ToString();

                        if (dr["ChildProperty"] != DBNull.Value)
                        {
                            row["ChildProperty"] = Convert.ToBoolean(dr["ChildProperty"].ToString());
                        }
                        else
                        {
                            row["ChildProperty"] = false;
                        }

                        if (dr["ParentPropertyID"] != DBNull.Value)
                        {
                            row["ParentPropertyID"] = Convert.ToInt64(dr["ParentPropertyID"].ToString());
                        }
                        else
                        {
                            if (Convert.ToInt64(dr["PropertyID"].ToString()) != UNIVERSAL_PROPERTY_ID)
                            {
                                //This property is not a child.
                                row["ParentPropertyID"] = -1;
                            }
                        }
                        dtFilteredTable.Rows.Add(row);
                    }
                }
            }


            dsFilteredProperty.Tables.Add(dtFilteredTable);

            dropDownListParentProperty.DataSource = dsFilteredProperty;
            dropDownListParentProperty.DataTextField = "PropertyTypeDesc";
            dropDownListParentProperty.DataValueField = "PropertyID";
            dropDownListParentProperty.DataBind();

        }

        /// <summary>
        /// If promo user select promo method from Universal Promo controlled either (L or U), to
        /// Oasis Promo Controlled, then that is not valid.
        /// </summary>
        /// <returns></returns>
        private bool IsPromoMethodValid(string updatedPromoMethod)
        {
            bool resp = true;
            if (!string.IsNullOrEmpty(currentSavedPromoMethod))
            {
                if (currentSavedPromoMethod != PROMO_LOCAL_CONTROLLED && updatedPromoMethod == PROMO_LOCAL_CONTROLLED)
                {
                    resp = false;
                }
            }

            return resp;
        }

        /// <summary>
        /// Get the promo method from display name
        /// </summary>
        /// <param name="display"></param>
        /// <returns></returns>
        private string MapPromoMethodDisplayToValue(string display)
        {
            string value = string.Empty;
            promo_methods.TryGetValue(display, out value);
            return value;
        }

        /// <summary>
        /// Get the promo display name by promo method value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private string MapPromoMethodValueToDisplay(string value)
        {
            string displayKey = string.Empty;
            foreach (KeyValuePair<string, string> promoMethod in promo_methods)
            {
                if (promoMethod.Value == value)
                {
                    displayKey = promoMethod.Key;
                    break;
                }
            }
            return displayKey;
        }

        /// <summary>
        /// Set the dictionary value promo method drop down
        /// </summary>
        /// <param name="currMethod"></param>
        private void InitializePromoMethodDropDown()
        {
            if (promo_methods != null && promo_methods.Count == 0)
            {
                promo_methods.Add(Localize(PromoLocalControlled_Key), PROMO_LOCAL_CONTROLLED);
                promo_methods.Add(Localize(UniversalPromoControlledUniverse_Key), "U");
                promo_methods.Add(Localize(UniversalPromoControlledLocal_Key), "L");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="saveStatus"></param>
        /// <param name="propID"></param>
        private void AddUpdatePropertyConfiguration(string saveStatus)
        {
            string promoMethodSelected = MapPromoMethodDisplayToValue(ddPromoMethod.SelectedValue);
            if (IsPromoMethodValid(promoMethodSelected))
            {
                string errorMessage = Localize("ERROR_SEE_LOG_FOR_MORE_DETAILS");
                ConfigurationPropertyManager configManager = new ConfigurationPropertyManager();
                long propID = Convert.ToInt64(txtID.Text);

                if (Localize(PROPERTY_ADDED).Equals(saveStatus))
                {                    
                    bool result = configManager.AddConfigurationProperty(propID, txtPropertyName.Text, txtPropertyDescription.Text, ddlRegion.SelectedItem.Text,
                                    chkCalcTierPoints.Checked, chkCalcComps.Checked, chkCalcPoints.Checked, chkIncludeFreePlay.Checked,
                                    ddlTimeZone.SelectedValue, txtTimeZoneDiff.Text,
                                    String.Empty, chkActive.Checked.ToString(), DateTime.Now, objSessionInfo.LoginName,
                                    chkDaylightSavingEnabled.Checked, chkCompOnDAP.Checked, chkCompXchEnabled.Checked, txtCompXchLevel.Text, chkCompXchContributeForeign.Checked,
                                    txtZip.Text, null, chkDiscComp.Checked, txtPropCode.Text, txtCorpProp.Text, txtCorpPropMsg.Text, null,
                                    chkChildProperty.Checked, Convert.ToInt64(dropDownListParentProperty.SelectedValue), txtboxOasisCasinoCode.Text,
                                    promoMethodSelected, IncludePromoPlayedCheckBox.Checked, chkNonCasino.Checked, out errorMessage);
                    if (result)
                    {
                        configManager.UpdateExclusionPropertyGroup(propID, chkActive.Checked, objSessionInfo.LoginName);
                        lblMessage.Text = Localize(PROPERTY_ADDED);
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        this.SearchProperty();
                        lstProperty.SelectedValue = propID.ToString();
                        this.DisplayProperty(propID);
                        btnSave.Visible = objGroupPermission.EDITPROPCONFIG;
                        InvalidateCache();
                    }
                    else
                    {
                        lblMessage.Text = errorMessage;
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }                    
                }
                else
                {
                    bool result = configManager.updateConfigurationProperty(propID, txtPropertyName.Text, txtPropertyDescription.Text, ddlRegion.SelectedItem.Text,
                            chkCalcTierPoints.Checked, chkCalcComps.Checked, chkCalcPoints.Checked, chkIncludeFreePlay.Checked,
                            ddlTimeZone.SelectedValue, txtTimeZoneDiff.Text,
                            String.Empty, chkActive.Checked.ToString(), DateTime.Now, objSessionInfo.LoginName,
                            chkDaylightSavingEnabled.Checked, chkCompOnDAP.Checked, chkCompXchEnabled.Checked, txtCompXchLevel.Text, chkCompXchContributeForeign.Checked,
                            txtZip.Text, null, chkDiscComp.Checked, txtPropCode.Text, txtCorpProp.Text, txtCorpPropMsg.Text, null,
                            chkChildProperty.Checked, chkChildProperty.Checked ? Convert.ToInt64(dropDownListParentProperty.SelectedValue) : -1, txtboxOasisCasinoCode.Text,
                            promoMethodSelected, IncludePromoPlayedCheckBox.Checked, chkNonCasino.Checked, out errorMessage);
                    if (result)
                    {
                        configManager.UpdateExclusionPropertyGroup(propID, chkActive.Checked, objSessionInfo.LoginName);
                        lblMessage.Text = Localize(PROPERTY_UPDATED);
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        currentSavedPromoMethod = promoMethodSelected;
                        InvalidateCache();
                    }
                    else
                    {
                        lblMessage.Text = errorMessage;
                        lblMessage.ForeColor = System.Drawing.Color.Red;                        
                    }                    
                }
                lnkDeleteProperty.Visible = chkActive.Checked;
            }
            else
            {
                //Display warning
                lblMessage.Text = Localize(InvalidPromoMethod_Key);
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        #endregion

        #region Protected Methods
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
                {
                    objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                else
                {
                    objGroupPermission = new GroupPermissionInfo();
                    objSessionInfo = new SessionInfo();
                    objSessionInfo.LoginName = "TEST";
                }
                adsgroup = Convert.ToString(Session["ADGroupList"]);
                sb = Convert.ToString(Session["LoginProperties"]);
                UserSessionManager objUserSessionManager = new UserSessionManager();
                _GlobalPrivillage = objUserSessionManager.ADGroupValidateGlobal(adsgroup);

                if (this.ValidatePageOnInitialization("VIEWCCONFIGURATIONPROPERTY", "CCONFIGURATION PROPERTY", ref objSessionInfo, ref objGroupPermission, CommonPopup))
                {
                    SetPermissions();
                    InitializePromoMethodDropDown();
                    if (!IsPostBack)
                    {
                        if (Session["PlayerId"] != null)
                            Session["PlayerId"] = null;

                   
                      
                        BindRegion();
                        BindTimeZone();
                        SearchProperty();
                    }

                    InitializePromoMethodDropDown();
                    this.SetLabels();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            lblMessage.Text = string.Empty;
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (objGroupPermission.EDITPROPCONFIG && ValidProperty())
            {
                if (lstProperty.SelectedIndex == -1)
                {
                    DataSet dsProperty;
                    dsProperty = objConfigurationPropertyManager.getConfigurationPropertyWithCasinoCode(sb, true);
                    if (dsProperty.Tables[0].Select("PropertyID = " + txtID.Text).Count() > 0)
                    {
                        lblMessage.Text = Localize(ID_ALREADY_EXISTS);
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        AddUpdatePropertyConfiguration(Localize(PROPERTY_ADDED));
                    }
                }
                else
                {
                    AddUpdatePropertyConfiguration(Localize(PROPERTY_UPDATED));
                }
            }
			else
			{
                lblMessage.ForeColor = System.Drawing.Color.Red;
			}
        }

        /// <summary>
        /// Handles the Click event of the btnApplyFilter control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            SearchProperty();
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstProperty control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Check if this is a child property

            DisplayProperty(Convert.ToInt64(lstProperty.SelectedValue));
            btnSave.Visible = objGroupPermission.EDITPROPCONFIG;
        }

        /// <summary>
        /// Handles the Click event of the btnAddProperty control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddProperty_Click(object sender, EventArgs e)
        {
            lstProperty.SelectedIndex = -1;
            ResetProperty();
            //txtPBTPromo.Text = LOCAL;
            txtID.Enabled = true;
            btnSave.Visible = objGroupPermission.EDITPROPCONFIG;
            SetParentPropertyDropdownList(-1);
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstProperty.SelectedIndex = -1;
            ResetProperty();
        }

        protected void chkChildProperty_CheckedChanged(object sender, EventArgs e)
        {
            lblParentProperty.Visible = !lblParentProperty.Visible;
            dropDownListParentProperty.Visible = !dropDownListParentProperty.Visible;

            if (dropDownListParentProperty.Visible)
            {
                dropDownListParentProperty.Enabled = true;
            }
        }

        /// <summary>
        /// Handles the Click event of the btnDeleteProperty control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnDeleteProperty_Click(object sender, EventArgs e)
        {
            if (chkActive.Checked)
            {
                lblMessage.Text = Localize(Delete_Alert_Key);
                lblMessage.ForeColor = System.Drawing.Color.Red;
                chkActive.Checked = false;
                lnkDeleteProperty.Visible = chkActive.Checked;
                btnSave.Visible = true;
            }
        }

        private void SetLabels()
        {
            chkCalcComps.Text = string.Format(Localize("Calc"), DisplayName.GetEvalData("[CompName]"));
            chkCalcTierPoints.Text = string.Format(Localize("Calc"), DisplayName.GetEvalData("[TierPointName]"));
            chkCompOnDAP.Text = string.Format(Localize("OnDAP"), DisplayName.GetEvalData("[CompName]"));
            chkCompXchEnabled.Text = string.Format(Localize("CompExchangeLevelPlaceholder"), DisplayName.GetEvalData("[CompName]"));
            chkDiscComp.Text = string.Format(Localize("DiscretionaryComps"), DisplayName.GetEvalData("[CompName]"));
        }

        private void InvalidateCache()
        {
            #region Invalidate cache
            List<string> cacheKeys = new List<string>();
            cacheKeys.Add(PROPERTIESINFO);
            try
            {
                ApiHelper.RestApiAccess.InvalidateCache(cacheKeys, PropertyInfo);
            }
           catch(Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
            #endregion
        }
        #endregion

    }
}
