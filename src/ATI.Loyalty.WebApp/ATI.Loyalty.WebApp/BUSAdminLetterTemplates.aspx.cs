using System;
using System.Linq;
using System.Web.UI;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using Entity;
using Infragistics.Web.UI.GridControls;
using BUSINESS;
using System.Collections.Generic;
using System.Text;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.BUSINESS;
using System.Data;
using ATI.Loyalty.WebApp.Business;

namespace ATI.Loyalty.WebApp
{
	public partial class BUSAdminLetterTemplates : System.Web.UI.Page
	{
		#region Variables, Properties & Objects

		private GroupPermissionInfo _objGroupPermission;
		private SessionInfo _objSessionInfo;

		private readonly LetterTemplateDAL _objLetterTemplateDAL = new LetterTemplateDAL();
		private readonly LogoDAL _objLogoDAL = new LogoDAL();
		private List<LetterTemplateToken> _objTokens;
		private List<Logo> _objLogos;

		private enum ActiveFilter
		{
			Active,
			Inactive,
			All
		}

		#endregion Variables, Properties & Objects

		#region Page Load

		protected void Page_Load(object sender, EventArgs e)
		{
			#region Permissions

			if (Session["GROUPPERMISSIONS"] != null)
				_objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

			if (Session["UserSessionData"] != null)
				_objSessionInfo = (SessionInfo)Session["UserSessionData"];

			if (_objTokens == null) _objTokens = _objLetterTemplateDAL.GetLetterTemplateToken();
			if (_objLogos == null) _objLogos = _objLogoDAL.GetLogo(new Logo() { Active = true });

			btnAddType.Enabled = _objGroupPermission.TM_TRANMGMTADMINISTRATION;
			btnSave.Enabled = _objGroupPermission.TM_TRANMGMTADMINISTRATION;

			if (_objGroupPermission.TM_TRANMGMTADMINISTRATION == false)
			{
				const string msg = "User does not have permissions to use this function";
				ScriptManager.RegisterStartupScript(Page, GetType(), "Tier Commissions",
					"PumaMessage('" + msg + "', 'Tier Commissions');", true);
				return;
			}

			#endregion

			if (!IsPostBack)
			{
				BindAllPropertiesList();
				BindToken();
				BindLogo();
				ClearControls();
				EnableDisableControls(false);
				hidActiveFilter.Value = ActiveFilter.Active.ToString();
				ApplyListBoxFilter();
			}
		}

		#endregion

		#region Custom Methods
		private void BindAllPropertiesList()
		{
			ConfigADGroupManager adGroupManager = new ConfigADGroupManager();
			DataSet dsPropertyList = new DataSet();

			try
			{
				dsPropertyList = adGroupManager.GetPropertyListByADGroups("", _objSessionInfo.ADGroups);
				ddlProperty.Items.Clear();

				ddlProperty.DataSource = dsPropertyList;
				ddlProperty.DataTextField = "PropertyName";
				ddlProperty.DataValueField = "PropertyID";
				ddlProperty.DataBind();

				ddlProperty.Items.Insert(0, "");
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("DataBindAllPropertiesList", "BUSAdminTieredCommsission", ex.Message);

			}
			finally
			{
				dsPropertyList = null;
			}

		}
		private void BindToken()
		{
			StringBuilder sbHTML = new StringBuilder();
			foreach (LetterTemplateToken one in _objTokens)
			{
				if (!one.Token.Contains("\""))
				{
					sbHTML.AppendFormat("<tr><td></td><td>{0}</td><td><input type=\"button\" class=\"btn btn-sm btn-success\" onclick=\"insertObject('{1}');\" value=\"Insert\" /></td></tr>", HTMLToken(one.Token), one.Token);
				}
			}
			litTokensHTML.Text = sbHTML.ToString();
		}
		private void BindLogo()
		{
			StringBuilder sbHTML = new StringBuilder();
			foreach (Logo one in _objLogos)
			{
				sbHTML.AppendFormat("<option value=\"{0}\">{0}</option>", one.Name);
			}
			litLogoHTML.Text = sbHTML.ToString();
		}
		private void ClearControls()
		{
			hdnLetterTemplateId.Value = "0";
			txtName.Text = string.Empty;
			txtTemplateHtml.Text = string.Empty;
			ddlProperty.SelectedValue = "";
			chkActive.Checked = false;
			txtFilter.Text = string.Empty;
			lblErrorMsg.Text = string.Empty;
		}

		private void EnableDisableControls(bool isControlEnabled)
		{
			txtName.Enabled = isControlEnabled;
			txtTemplateHtml.Enabled = isControlEnabled;
			chkActive.Enabled = isControlEnabled;
			btnSave.Enabled = isControlEnabled;
			btnPreview.Enabled = isControlEnabled;
			btnPrint.Enabled = isControlEnabled;
		}

		#endregion

		#region Filter Criteria

		private void ApplyListBoxFilter()
		{
			lblErrorMsg.Text = string.Empty;
			var objEntity = new LetterTemplate
			{
				Name = !string.IsNullOrEmpty(txtFilter.Text) ? txtFilter.Text : null
			};

			if (ddlStatus.SelectedItem.Text.Equals(ActiveFilter.Active.ToString(), StringComparison.InvariantCultureIgnoreCase))
			{
				objEntity.Active = true;
			}
			else if (ddlStatus.SelectedItem.Text.Equals(ActiveFilter.Inactive.ToString(), StringComparison.InvariantCultureIgnoreCase))
			{
				objEntity.Active = false;
			}
			else if (ddlStatus.SelectedItem.Text.Equals(ActiveFilter.All.ToString(), StringComparison.InvariantCultureIgnoreCase))
			{
				objEntity.Active = null;
			}
			BindSideList(objEntity);
			ClearControls();
			EnableDisableControls(false);
		}

		#endregion

		#region Get / Display

		private void BindSideList(LetterTemplate objEntity)
		{
			lstType.DataSource = _objLetterTemplateDAL.GetLetterTemplate(objEntity);
			lstType.DataTextField = "Name";
			lstType.DataValueField = "ID";
			lstType.DataBind();
		}

		private void BindData(long id)
		{

			hdnLetterTemplateId.Value = Convert.ToString(id);
			var result = _objLetterTemplateDAL.GetLetterTemplate(new LetterTemplate { ID = id }).SingleOrDefault();
			if (result != null)
			{
				if (_objGroupPermission.TM_TRANMGMTADMINISTRATION)
				{
					EnableDisableControls(true);
				}
				txtName.Text = result.Name;
				txtTemplateHtml.Text = DB2Html(result.Letter);
				chkActive.Checked = (result.Active ?? false);

				LetterTemplateProperty _obj1 = _objLetterTemplateDAL.GetLetterTemplateProperty(result.ID, null);

				if (_obj1 != null && ddlProperty.Items.FindByValue(_obj1.PropertyID.ToString()) != null)
				{
					ddlProperty.SelectedValue = _obj1.PropertyID.ToString();
				}
			}
		}

		#endregion

		#region Button Events

		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (ValidateLetterTemplate())
			{
				lblErrorMsg.Text = string.Empty;
				var objEntity = new LetterTemplate
				{
					ID = Convert.ToInt64(hdnLetterTemplateId.Value),
					Name = txtName.Text,
					Letter = Html2DB(txtTemplateHtml.Text),
					Active = chkActive.Checked,
					UpdatedBy = _objSessionInfo.LoginName,
					UpdatedDate = DateTime.Now,
					CreatedBy = _objSessionInfo.LoginName,
					CreatedDate = DateTime.Now,
				};

				var _out = hdnLetterTemplateId.Value == "0"
					? _objLetterTemplateDAL.InsertLetterTemplate(objEntity)
					: _objLetterTemplateDAL.UpdateLetterTemplate(objEntity);

				if (_out > 0)
				{
					var objEntity1 = new LetterTemplateProperty
					{
						LetterTemplateID = _out,
						PropertyID = Convert.ToInt64(ddlProperty.SelectedValue)
					};
					_objLetterTemplateDAL.UpdateLetterTemplateProperty(objEntity1);

					string message = string.Format("Record {0} successfully",
						(hdnLetterTemplateId.Value == "0" ? "inserted" : "updated"));
					ClearControls();
					EnableDisableControls(false);
					ApplyListBoxFilter();
					ShowMessage(message, false);
				}
				else
					ShowMessage("Database failed. Please check the error log.", true);
			}
		}

		protected void btnAddType_Click(object sender, EventArgs e)
		{
			ClearControls();
			EnableDisableControls(true);
			chkActive.Checked = true;
		}

		protected void btnCancel_Click(object sender, EventArgs e)
		{
			lstType.SelectedIndex = -1;
			ClearControls();
			EnableDisableControls(false);
		}

		#endregion

		protected void lstType_SelectedIndexChanged(object sender, EventArgs e)
		{
			lblErrorMsg.Text = string.Empty;
			ClearControls();
			BindData(Convert.ToInt64(lstType.SelectedValue));
			btnSave.Enabled = _objGroupPermission.TM_TRANMGMTADMINISTRATION;
			EnableDisableControls(_objGroupPermission.TM_TRANMGMTADMINISTRATION);
		}

		#region Validate Data

		private bool ValidateLetterTemplate()
		{
			if (string.IsNullOrEmpty(txtName.Text))
			{
				ShowMessage("Name is required", true);
				return false;
			}
			if (ddlProperty.SelectedValue == "")
			{
				ShowMessage("Property is required", true);
				return false;
			}
			return true;
		}

		private void ShowMessage(string msg, bool isError)
		{
			lblErrorMsg.Text = msg;
			lblErrorMsg.ForeColor = isError ? System.Drawing.Color.Red : System.Drawing.Color.Green;
		}

		#endregion

		#region Token
		private string Html2DB(string input, bool useToken = true, bool useSample = false, bool userLogo = false)
		{
			string output = input;
			foreach (LetterTemplateToken token in _objTokens)
			{
				if (token.Token.Contains("\""))
				{
					foreach (Logo logo in _objLogos)
					{
						string findstring = HTMLToken(token.Token.Replace("Name", logo.Name));
						if (userLogo && output.Contains(findstring))
						{
							string base64String = string.Format("data:image/jpeg;base64,{0}", Convert.ToBase64String(logo.LogoImg));
							string imgHtml = string.Format("<img src=\"{0}\">", base64String);
							output = output.Replace(findstring, imgHtml);
						}
						else if (useToken)
						{
							output = output.Replace(findstring, token.Token.Replace("Name", logo.Name));
						}
					}
				}
				else
				{
					if (useSample)
						output = output.Replace(HTMLToken(token.Token), token.Sample);
					else if (useToken)
						output = output.Replace(HTMLToken(token.Token), token.Token);
				}
			}
			return output.Replace("'", "&apos;").Replace("\r", "\\r").Replace("\n", "\\n"); ;
		}
		private string DB2Html(string input)
		{
			string output = input;
			foreach (LetterTemplateToken token in _objTokens)
			{
				if (token.Token.Contains("\""))
				{
					foreach (Logo logo in _objLogos)
					{
						output=output.Replace("&apos;", "'");
						output = output.Replace(token.Token.Replace("Name", logo.Name), HTMLToken(token.Token.Replace("Name", logo.Name)));
					}
				}
				else
				{
					output = output.Replace(token.Token, HTMLToken(token.Token));
				}
			}
			return output;
		}
		private string HTMLToken(string input)
		{
			string output;
			output = input.Replace("<", "&lt;").Replace(">", "&gt;");
			return output;
		}
		#endregion

		#region Preview & Print
		protected void btnPreview_Click(object sender, EventArgs e)
		{
			string formatedScript = Html2DB(txtTemplateHtml.Text, false, true, true);
			if (SafeJS(formatedScript))
			{
				string scriptShow = string.Format("Popup('{0}')", "<html><head><title>Preview</title></head><body>" + formatedScript + "</body></html>");
				Page.ClientScript.RegisterStartupScript(this.GetType(), "scriptShow", scriptShow, true);
			}
			else
				ShowMessage("Invalid characters in the template", true);
		}

		protected void btnPrint_Click(object sender, EventArgs e)
		{
			string formatedScript = Html2DB(txtTemplateHtml.Text, false, true, true);
			if (SafeJS(formatedScript))
			{
				string scriptShow = string.Format("PopupPrint('{0}')", "<html><head><title>Print</title></head><body>" + formatedScript + "</body></html>");
				Page.ClientScript.RegisterStartupScript(this.GetType(), "scriptShow", scriptShow, true);
			}
			else
				ShowMessage("Invalid characters in the template", true);
		}

		private bool SafeJS(string one)
		{
			if (one.Contains("\r")) return false;
			if (one.Contains("\n")) return false;
			if (one.Contains("'")) return false;
			return true;
		}
		#endregion

		protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			ApplyListBoxFilter();
		}
	}
}