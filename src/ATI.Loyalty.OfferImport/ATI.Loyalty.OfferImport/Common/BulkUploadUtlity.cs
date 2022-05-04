using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.OfferImport.DAL;
using System.Windows.Input;
using ATI.Loyalty.OfferImport.Controls;
using System.Windows.Media;
using System.IO;
using ATI.Loyalty.OfferImport.Entities;

namespace ATI.Loyalty.OfferImport.Common
{
    public class BulkUploadUtlity
    {
        const string SegmentName="Segment Name";
        private const string IsPrivate = "Is Private";
        private const string Y = "Y";

        public static void Redirect(DependencyObject dependencyObject, string xamlElement)
        {
            try
            {
                var parentGrid = LogicalTreeHelper.GetParent(dependencyObject);
                var grid = parentGrid as Grid;
                if (grid != null)
                {
                    var grdParent = grid;

                    Debug.WriteLine("Grid : " + grdParent.Name);

                    if (grdParent.Children != null)
                    {
                        for (var i = (grdParent.Children.Count - 1); i >= 0; i--)
                        {
                            grdParent.Children.RemoveAt(i);
                        }
                    }
                    if (grdParent.Children != null)
                    {
                        grdParent.Children.Clear();
                        var usrCntrl = (UserControl)Application.LoadComponent(new Uri(xamlElement, UriKind.RelativeOrAbsolute));
                        grdParent.Children.Add(usrCntrl);
                    }
                }

                var window = Application.Current.Windows.OfType<Window>().FirstOrDefault(x => x.Name == "HistorySidebarWindow");
                if (window != null) window.Height = (Constants.UcHome == xamlElement ? 397 : 632);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("Redirect(DependencyObject,String)", "ATI.Loyalty.OfferImport.BulkUploadUtlity", ex.Message);
            }
        }

        public static void Redirect(string xamlElement)
        {
            try
            {
                var parentWindow = Application.Current.MainWindow;
                var contentGrid = parentWindow.FindName("GrdContentPanel") as Grid;
                if (contentGrid != null)
                {
                    if (contentGrid.Children != null)
                    {
                        for (var i = (contentGrid.Children.Count - 1); i >= 0; i--)
                        {
                            contentGrid.Children.RemoveAt(i);
                        }
                    }
                    if (contentGrid.Children != null)
                    {
                        contentGrid.Children.Clear();
                        var usrCntrl = (UserControl)Application.LoadComponent(new Uri(xamlElement, UriKind.RelativeOrAbsolute));
                        contentGrid.Children.Add(usrCntrl);
                    }
                }
                var window = Application.Current.Windows.OfType<Window>().FirstOrDefault(x => x.Name == "HistorySidebarWindow");
                if (window != null) window.Height = (Constants.UcHome == xamlElement ? 397 : 632);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("Redirect(String)", "ATI.Loyalty.OfferImport.BulkUploadUtlity", ex.Message);
            }
        }

        public static void ShowMessage(string message)
        {
            try
            {
                var parentWindow = Application.Current.MainWindow;
                var contentGrid = parentWindow.FindName("GrdContentPanel") as Grid;
                if (contentGrid != null)
                {
                    var usrCntrl = (uctlMessageBox)Application.LoadComponent(new Uri("Controls/uctlMessageBox.xaml", UriKind.RelativeOrAbsolute));
                    usrCntrl.Name = "MsgBoxCtrl";
                    usrCntrl.txtMessage.Text = message;
                    contentGrid.Children.Add(usrCntrl);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("Redirect(String)", "ATI.Loyalty.OfferImport.BulkUploadUtlity", ex.Message);
            }
        }

        public static void HideMessageBox()
        {
            try
            {
                var parentWindow = Application.Current.MainWindow;
                var contentGrid = parentWindow.FindName("GrdContentPanel") as Grid;
                if (contentGrid != null)
                {
                    for (var i = 0; i < contentGrid.Children.Count; i++)
                    {
                        var item = contentGrid.Children[i] as FrameworkElement;
                        if (item != null && item.Name == "MsgBoxCtrl")
                        {
                            contentGrid.Children.Remove(item);
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("Redirect(String)", "ATI.Loyalty.OfferImport.BulkUploadUtlity", ex.Message);
            }
        }

        public static bool AreAllColumnsEmpty(DataRow dr)
        {
            return dr == null || dr.ItemArray.All(value => value == null) || dr.ItemArray.All(value => string.IsNullOrEmpty(Convert.ToString(value)));
        }

        public class OverrideMergeCursor : IDisposable
        {

            public OverrideMergeCursor(Cursor changeToCursor)
            {
                Mouse.OverrideCursor = changeToCursor;
            }

            #region IDisposable Members
            public void Dispose()
            {
                Mouse.OverrideCursor = null;
            }
            #endregion
        }

        public static FrameworkElement GetDescendantFromName(DependencyObject parent, string name)
        {
            var count = VisualTreeHelper.GetChildrenCount(parent);

            if (count < 1)
                return null;

            for (var i = 0; i < count; i++)
            {
                var fe = VisualTreeHelper.GetChild(parent, i) as FrameworkElement;
                if (fe != null)
                {
                    if (fe.Name == name)
                        return fe;

                    fe = GetDescendantFromName(fe, name);
                    if (fe != null)
                        return fe;
                }
            }
            return null;
        }


        public static DataSet ExcelAsDataSet(string _fileName)
        {
            Excel.IExcelDataReader excelReader = null;

            if (_fileName.ToLower().EndsWith(".xls"))
            {
                FileStream stream = File.Open(_fileName, FileMode.Open, FileAccess.Read);
                //1. Reading from a binary Excel file ('97-2003 format; *.xls)
                excelReader = Excel.ExcelReaderFactory.CreateBinaryReader(stream);
            }
            else if (_fileName.ToLower().EndsWith(".xlsx"))
            {
                FileStream stream = File.Open(_fileName, FileMode.Open, FileAccess.Read);
                //2. Reading from a OpenXml Excel file (2007 format; *.xlsx)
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
                
                ErrorLoggerDal.ErrorLog("ExcelAsDataSet", "ATI.Loyalty.OfferImport.BulkUploadUtlity", "Number of Table in Excel" + result.Tables.Count);
                
                if (App.UpdateType == "Offer Upload")
                {
                    if (result.Tables.Count > 0 && result.Tables["Offer Excluded Time Period"] == null)
                    {
                        DataTable OfferBlackout = new DataTable("Offer Excluded Time Period");
                        OfferBlackout.Columns.Add("Excluded Time Period Type", typeof(string));
                        OfferBlackout.Columns.Add("Excluded Time Period Name", typeof(string));
                        OfferBlackout.Columns.Add("Start Date", typeof(DateTime));
                        OfferBlackout.Columns.Add("Start Time", typeof(DateTime));
                        OfferBlackout.Columns.Add("End Date", typeof(DateTime));
                        OfferBlackout.Columns.Add("End Time", typeof(DateTime));
                        OfferBlackout.Columns.Add("Status", typeof(string));
                        OfferBlackout.Columns.Add("Associated Offers", typeof(string));
                        result.Tables.Add(OfferBlackout);
                    }

                    if (result.Tables.Count > 0 && result.Tables["Players"] == null)
                    {
                        bool oldExcelFormat;
                        DataTable OfferBlackout = new DataTable("Players");
                        OfferBlackout.Columns.Add("Segment", typeof(string));
                        OfferBlackout.Columns.Add("Player ID", typeof(string));
                        if(bool.TryParse(ConfigurationManager.AppSettings["OldExcelFormat"], out oldExcelFormat) && !oldExcelFormat)
                            OfferBlackout.Columns.Add(SegmentName, typeof(string));
                        result.Tables.Add(OfferBlackout);
                    }

                    if (result.Tables.Count > 0 && result.Tables["Player Barcode"] == null)
                    {
                        DataTable OfferBlackout = new DataTable("Player Barcode");
                        OfferBlackout.Columns.Add("Player ID", typeof(string));
                        OfferBlackout.Columns.Add("Barcode", typeof(string));
                        OfferBlackout.Columns.Add("Associated Offers", typeof(string));
                        result.Tables.Add(OfferBlackout);
                    }
                }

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
            else
            {
                ErrorLoggerDal.ErrorLog("ExcelAsDataSet", "ATI.Loyalty.OfferImport.BulkUploadUtlity", "Number of Table in Excel: NULL");
            }
            return result;
        }

        public static void UploadValidationLog(string sheetName, string line, string errormeesgae)
        {
            string errorMessageWithDetail = String.Format("Error in {0}, at Line {1} | {2}", sheetName, line, errormeesgae);
            App.UploadErrorList.Add(new UploadError { Sheet = sheetName, Line = line, ErrorMessage = errorMessageWithDetail });
        }

        public static void UploadValidationLog(string sheetName, string errormeesgae)
        {
            string errorMessageWithDetail = $"Error in {sheetName} | {errormeesgae}";
            App.UploadErrorList.Add(new UploadError { Sheet = sheetName, ErrorMessage = errorMessageWithDetail });
        }

        public static bool IsNumeric(object Expression)
        {
            double retNum;

            bool isNum = Double.TryParse(Convert.ToString(Expression), System.Globalization.NumberStyles.Any, System.Globalization.NumberFormatInfo.InvariantInfo, out retNum);
            return isNum;
        }

        public static bool IsByte(object Expression)
        {
            byte retNum;
            bool isByte = Byte.TryParse(Convert.ToString(Expression), out retNum);
            return isByte;
        }

        public static bool IsAlphaNumeric(string str)
        {
            bool result = false;
            result = System.Text.RegularExpressions.Regex.IsMatch(str, "^[a-zA-Z0-9]+$"); 
            return result;
        }

        public static bool IsValidDateTime(string ValueToValidate)
        {
            DateTime value;
            if (!DateTime.TryParse(ValueToValidate, out value))
            {
                return false;
            }
            return true;
        }

        public static bool IsValidDecimal(string ValueToValidate)
        {
            decimal value;
            if (!Decimal.TryParse(ValueToValidate, out value))
            {
                return false;
            }
            return true;
        }

        public static bool ValidateAssociatedIDs(string associatedIds, string sheetToCheck)
        {
            string[] Ids = associatedIds.Split(';');
            DataTable dt = null;
            switch (sheetToCheck)
            {
                case SheetName.Campaign:
                    dt = App.SheetDataSet.Tables["Campaigns"];
                    break;
                case SheetName.Offer:
                    dt = App.SheetDataSet.Tables["Offers"];
                    break;
            }

            foreach (var id in Ids)
            {
                if (!IsNumeric(id))
                    return false;

                if (dt != null && !dt.Select().ToList().Exists(row => Convert.ToInt64(row[0]) == Convert.ToInt64(id)))
                    return false;

            }
            return true;
        }

        public static List<string> FindDuplicateRows(string sheetToCheck, bool IsId = false)
        {
            List<string> duplicate = new List<string>();
            DataTable dt = null;
            switch (sheetToCheck)
            {
                case SheetName.Campaign:
                    dt = App.SheetDataSet.Tables["Campaigns"];
                    break;
                case SheetName.Offer:
                    dt = App.SheetDataSet.Tables["Offers"];
                    break;
            }
            var duplicates = dt.AsEnumerable()
                             .GroupBy(r => new { name = r[IsId?0:1].ToString().Trim() })
                             .Where(gr => gr.Count() > 1)
                             .Select(g => g.Key);
            foreach (var d in duplicates)
            {
                if (!string.IsNullOrEmpty(d.name.Trim()))
                    duplicate.Add(d.name);
            }

            return duplicate;
        }
        /// <summary>
        /// Check offer type weather it is private or normal 
        /// Each segment contains same time of offers
        /// </summary>
        /// <param name="associatedIds"></param>
        /// <returns></returns>

        public static bool ChkPrivateNonPrivateOffer(string associatedIds)
        {
            // If private offer exists
            // So Segment to offer excel should have either normal and private offers Other wise it will raise error.

            int normalCount = 0;
            int privateCount = 0;
            string[] Ids = associatedIds.Split(';');
            DataTable dtSegmentOffer = App.SheetDataSet.Tables["Offers"];
            DataTable dt = null;
            dt = App.SheetDataSet.Tables["Offers"];

            foreach (var id in Ids)
            {                
                if (!IsNumeric(id))
                    return false;

                if (dt.Select().ToList().Exists(row => row.Field<string>(IsPrivate)!= null && row.Field<string>(IsPrivate).Equals(Y,StringComparison.InvariantCultureIgnoreCase)
                && Convert.ToInt64(row[0]) == Convert.ToInt64(id)))
                    privateCount++;
                else
                    normalCount++;
            }

            if (normalCount > 0 && privateCount > 0)
                return false;
            else
                return true;

        }

    }


}
