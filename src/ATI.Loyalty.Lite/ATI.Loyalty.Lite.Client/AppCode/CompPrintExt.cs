using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ATI.Loyalty.Lite.Client;
using ATI.Loyalty.Lite.Client.Manager;

namespace ATI.Loyalty.Lite.Client.AppCode
{
    public class CompPrintExt
    {

        private DataTable _table;
        private string _playerName;

        public void PrintSlip(string template, DataTable datatable, string playerName)
        {

            _table = datatable;
            _playerName = playerName;
            DrawingVisual dv = new DrawingVisual();
            var dc = dv.RenderOpen();

            DataSet dsInputXML = new DataSet();
            try
            {
                dsInputXML.ReadXml(new StringReader(template));
                int drawingWidth = Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["width"]);
                int x = 15, y = 30;
                #region

                foreach (DataTable table in dsInputXML.Tables)
                {
                    var curPoint = new Point(x, y);
                    #region Header
                    if (dsInputXML.Tables["Header"] != null && table.TableName == "Header")
                    {
                        string strPrint = Convert.ToString(dsInputXML.Tables["Header"].Rows[0]["Line"]);
                        //string lpad = Convert.ToString(Math.Floor(Convert.ToDecimal((drawingWidth - strPrint.Length) / 2) /2));  
                        string lpad = "30";
                        dc.DrawText(MakeText(String.Format(string.Format("{0}", "{0," + lpad + "}"), strPrint),
                            Convert.ToString(dsInputXML.Tables["Header"].Rows[0]["Font"]),
                             Convert.ToInt16(dsInputXML.Tables["Header"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Header"].Rows[0]["Size"]) + 15;
                    }
                    #endregion

                    #region Body Section
                    #region PlayerUniversalID
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["PlayerUniversalID"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("PlayerUniversalID"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["PlayerUniversalID"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["PlayerUniversalID"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region PlayerFirstName
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["PlayerFirstName"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("PlayerFirstName"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["PlayerFirstName"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["PlayerFirstName"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region PlayerLastName
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["PlayerLastName"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("PlayerLastName"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["PlayerLastName"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["PlayerLastName"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region IssuerFirstName
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["IssuerFirstName"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("IssuerFirstName"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["IssuerFirstName"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["IssuerFirstName"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region IssuerLastName
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["IssuerLastName"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("IssuerLastName"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["IssuerLastName"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["IssuerLastName"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region IssuerEmployeeID
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["IssuerEmployeeID"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("IssuerEmployeeID"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["IssuerEmployeeID"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["IssuerEmployeeID"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region AuthorizerFirstName
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["AuthorizerFirstName"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("AuthorizerFirstName"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["AuthorizerFirstName"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["AuthorizerFirstName"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region AuthorizerLastName
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["AuthorizerLastName"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("AuthorizerLastName"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["AuthorizerLastName"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["AuthorizerLastName"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region AuthorizerEmployeeID
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["AuthorizerEmployeeID"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("AuthorizerEmployeeID"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["AuthorizerEmployeeID"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["AuthorizerEmployeeID"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region Outlet
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["Outlet"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("Outlet"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["Outlet"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["Outlet"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region CompItem
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["CompItem"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("CompItem"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["CompItem"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["CompItem"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region Covers
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["Covers"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("Covers"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["Covers"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["Covers"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region Quantity
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["Quantity"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("Quantity"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["Quantity"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["Quantity"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region CompAmount
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["CompAmount"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("CompAmount"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["CompAmount"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(App.CurrencySymbol + Decimal.Round(Convert.ToDecimal(datatable.Rows[0]["CompAmount"]), 2).ToString(),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region CompType
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["CompType"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("CompType"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["CompType"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["CompType"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region CompNumber
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["CompNumber"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("CompNumber"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["CompNumber"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["CompNumber"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region AuthorizerCode
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["AuthorizerCode"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("AuthorizerCode"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["AuthorizerCode"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["AuthorizerCode"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region CompIssueDate
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["CompIssueDate"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("CompIssueDate"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["CompIssueDate"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["CompIssueDate"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region CompStartDate
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["CompStartDate"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("CompStartDate"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["CompStartDate"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["CompStartDate"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region CompExpirationDate
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["CompExpirationDate"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("CompExpirationDate"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["CompExpirationDate"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["CompExpirationDate"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region CompLimitAmount
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["CompLimitAmount"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("CompLimitAmount"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["CompLimitAmount"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(App.CurrencySymbol + Decimal.Round(Convert.ToDecimal(datatable.Rows[0]["CompLimitAmount"]), 2).ToString(),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion

                    #region PropertyName
                    if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["PropertyName"] != null &&
                        table.TableName == "Body" && datatable.Columns.Contains("PropertyName"))
                    {
                        curPoint = new Point(x, y);
                        dc.DrawText(MakeText(Convert.ToString(dsInputXML.Tables["PropertyName"].Rows[0]["Label"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                        dc.DrawText(MakeText(Convert.ToString(datatable.Rows[0]["PropertyName"]),
                           Convert.ToString(dsInputXML.Tables["Body"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + Convert.ToInt16(dsInputXML.Tables["Body"].Rows[0]["Size"]) + 10;
                        x = 15;
                    }
                    #endregion
                    #endregion

                    #region Footer
                    if (dsInputXML.Tables["Footer"] != null && dsInputXML.Tables["Line"] != null &&
                        table.TableName == "Line")
                    {
                        string strFooter = "";
                        for (int i = 0; i <= dsInputXML.Tables["Line"].Rows.Count - 1; i++)
                        {
                            string strPrint = Convert.ToString(dsInputXML.Tables["Line"].Rows[i][0]);
                            strFooter += strPrint + "\n";
                        }
                        curPoint = new Point(x, y);
                        FormattedText formattedText = new FormattedText(
                            strFooter,
                            CultureInfo.CurrentCulture,
                            FlowDirection.LeftToRight,
                            new Typeface(Convert.ToString(dsInputXML.Tables["Footer"].Rows[0]["Font"])),
                            Convert.ToInt16(dsInputXML.Tables["Footer"].Rows[0]["Size"]),
                            Brushes.Black, ClientManager.PixelsPerDip);

                        // Set a maximum width and height. If the text overflows these values, an ellipsis "..." appears.
                        formattedText.MaxTextWidth = 260;
                        formattedText.MaxTextHeight = 1500;
                        formattedText.LineHeight = Convert.ToInt16(dsInputXML.Tables["Footer"].Rows[0]["Size"]) + 10;
                        formattedText.TextAlignment = TextAlignment.Center;

                        dc.DrawText(formattedText, curPoint);
                    }

                    #endregion
                }
                dc.Close();

                #endregion

                PrintDialog printDialog = new System.Windows.Controls.PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    printDialog.PrintVisual(dv, "Print");
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  printing" + ex.Message);
            }
        }

        private static FormattedText MakeText(string text, string font, int fontSize, string fontColor)
        {
            return new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(font), fontSize, Brushes.Black, ClientManager.PixelsPerDip);
        }
    }
}
