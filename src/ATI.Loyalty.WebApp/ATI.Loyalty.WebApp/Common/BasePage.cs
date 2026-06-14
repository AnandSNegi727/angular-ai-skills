using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web.UI;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.MessageControls;
using ATI.Loyalty.WebApp.Utils;

namespace ATI.Loyalty.WebApp.CommonBase
{
	public class BasePage : Page
	{
		#region Page Validation

		protected override void InitializeCulture()
		{
			if (Request.UserLanguages != null)
			{
				Thread.CurrentThread.CurrentCulture = new CultureInfo(Request.UserLanguages[0]);
				Thread.CurrentThread.CurrentUICulture = new CultureInfo(Request.UserLanguages[0]);
			}
		}

		/// <summary>
		/// Validates the page on initialization.
		/// </summary>
		/// <param name="pagePermissionName">Name of the page permission.</param>
		/// <param name="messageHeader">The message header.</param>
		/// <param name="userSessionData">The user session data.</param>
		/// <param name="groupPermission">The group permission.</param>
		/// <param name="ucMessage">The uc message.</param>
		/// <returns></returns>
		protected bool ValidatePageOnInitialization(string pagePermissionName, string messageHeader, ref SessionInfo userSessionData, ref GroupPermissionInfo groupPermission, ucMessage ucMessage)
		{
			bool isValid = false;
			if (Session[GlobalConstants.USER_SESSION_DATA] == null)
			{
				if (WebAppPageHelper.IsIDSLoginEnabled())
				{
					WebAppPageHelper.RedirectToUnifiedLogout(Context, "BasePage.ValidatePageOnInitialization.UserSessionMissing");
					return isValid;
				}

				Response.Redirect(GlobalConstants.LOGIN_PAGE_NAME, false);
			}
			else
			{
				userSessionData = (SessionInfo)Session[GlobalConstants.USER_SESSION_DATA];
			}

			if (Session[GlobalConstants.GROUP_PERMISSION] != null)
			{
				groupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
			}
			string[] permissions = pagePermissionName.Split(',');

			foreach(var permisson in permissions)
			{
                if (groupPermission != null && (bool)(groupPermission.GetType().GetProperty(permisson).GetValue(groupPermission)))
                {
                    isValid = true;
					break;
                }
            }
            if (!isValid)
			{
				ViewState[GlobalConstants.POPUP_CANCEL_KEY] = GlobalConstants.UNAUTHORZIED_CANCEL;
				this.InvokeMessagePopup(ucMessage, true, false, Globalize(GlobalResourceKeys.CLOSE_KEY), string.Empty, Globalize(GlobalResourceKeys.UNAUTHORIZED_ACCESS_MESSAGE_KEY), messageHeader, Enums.ModalType.Error);
			}

			return isValid;
		}

		/// <summary>
		/// Invokes the message popup.
		/// </summary>
		/// <param name="popupToBePrepared">The popup to be prepared.</param>
		/// <param name="showCloseButton">if set to <c>true</c> [show close button].</param>
		/// <param name="showProceedButton">if set to <c>true</c> [show proceed button].</param>
		/// <param name="closeButtonText">The close button text.</param>
		/// <param name="proceedButtonText">The proceed button text.</param>
		/// <param name="bodyText">The body text.</param>
		/// <param name="headerText">The header text.</param>
		/// <param name="modelType">Type of the model.</param>
		protected void InvokeMessagePopup(ucMessage popupToBePrepared, bool showCloseButton, bool showProceedButton, string closeButtonText, string proceedButtonText, string bodyText, string headerText, Enums.ModalType modelType, bool isOnMasterPage = true)
		{
			popupToBePrepared.ShowCloseButton = showCloseButton;
			popupToBePrepared.ShowProceedButton = showProceedButton;
			popupToBePrepared.CloseButtonText = closeButtonText;
			popupToBePrepared.ProceedButtonText = proceedButtonText;
			popupToBePrepared.BodyText = bodyText;
			popupToBePrepared.HeaderText = headerText;
			popupToBePrepared.ModalType = modelType;
			popupToBePrepared.ShowMessageBox(isOnMasterPage);
		}

		#endregion Page Validation

		#region Globalization and Localization Implementation

		/// <summary>
		/// Localizes the specified key.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <returns></returns>
		public string Localize(string key)
		{
			return (string)GetLocalResourceObject(key);
		}

		/// <summary>
		/// Globalizes the specified key.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <returns></returns>
		public string Globalize(string key)
		{
			return (string)GetGlobalResourceObject("Global", key);
		}

		/// <summary>
		/// Globalizes the specified key.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <param name="fileName">Name of the file.</param>
		/// <returns></returns>
		public string Globalize(string key, string fileName)
		{
			return GetGlobalResourceObject(fileName, key).ToString();
		}

		public DataTable LocalizeDatatable(DataTable dt, string columnName)
		{
			DataTable localizedDataTable = dt.Copy();

			localizedDataTable.Columns.Remove(columnName);
			localizedDataTable.Columns.Add(columnName);
			//Get data for specific column
			var data = dt.AsEnumerable().Select(r => r.Field<string>(columnName)).ToList();
			if (data != null && data.Any())
			{
				for (int i = 0; i < data.Count(); i++)
				{
					localizedDataTable.Rows[i][columnName] = Localize(data[i].Trim().Replace(" ", string.Empty));
				}
			}
			return localizedDataTable;
		}

		#endregion Globalization and Localization Implementation
	}
}
