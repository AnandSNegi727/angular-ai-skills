using ATI.Loyalty.WebApp.MessageControls;
using System.Data;
using System.Linq;
using System.Web.UI;

namespace ATI.Loyalty.WebApp.UserControls
{
    public class BaseUserControl : UserControl
    {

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

        #region Popup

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

        #endregion

        #region Pagination Methods

        protected int GetTopRecordCount(int pageSize, int gridPageIndex, int pageCount)
        {
            int topRecords = (pageSize * pageCount) + 1;
            int pageIndex = gridPageIndex + 1;
            if (pageIndex % pageCount == 0)
            {
                topRecords = pageIndex * pageSize + 1;
            }
            else if (pageIndex % pageCount > 0)
            {
                topRecords = (pageIndex + pageCount - (pageIndex % pageCount)) * pageSize + 1;
            }

            return topRecords;
        }

        #endregion

    }
}