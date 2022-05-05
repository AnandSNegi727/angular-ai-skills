using GiftPointsRedemptionClient.Logging;
using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Xml.Serialization;

namespace GiftPointsRedemptionClient.PrintSlip
{
    /// <summary>
    /// Logic to print final slip
    /// </summary>
    public static class PrintFinalSlip
    {
        /// <summary>
        /// Logic to print the slip
        /// </summary>
        /// <param name="template"></param>
        public static void PrintSlip(string template)
        {
            DrawingVisual dv = new DrawingVisual();
            var dc = dv.RenderOpen();

            DataSet dsInputXml = new DataSet();
            dsInputXml.ReadXml(new StringReader(template));
            int x = 15, y = 30;

            #region
            foreach (DataTable table in dsInputXml.Tables)
            {
                var curPoint = new Point(x, y);
                #region Header
                if (dsInputXml.Tables["Header"] != null && table.TableName == "Header")
                {
                    string strPrint = Convert.ToString(dsInputXml.Tables["Header"].Rows[0]["Line"]);
                    string lpad = "30";
                    dc.DrawText(MakeText(String.Format(string.Format("{0}", "{0," + lpad + "}"), strPrint),
                        Convert.ToString(dsInputXml.Tables["Header"].Rows[0]["Font"]),
                         Convert.ToInt16(dsInputXml.Tables["Header"].Rows[0]["Size"]), "Black"), curPoint);
                    y = y + Convert.ToInt16(dsInputXml.Tables["Header"].Rows[0]["Size"]) + 15;
                }
                #endregion

                #region Body Section
                #region PlayerUniversalID
                if (dsInputXml.Tables["Body"] != null && dsInputXml.Tables["PlayerUniversalID"] != null &&
                    table.TableName == "Body")
                {
                    curPoint = new Point(x, y);
                    dc.DrawText(MakeText(Convert.ToString(dsInputXml.Tables["PlayerUniversalID"].Rows[0]["Label"]),
                       Convert.ToString(dsInputXml.Tables["Body"].Rows[0]["Font"]),
                        Convert.ToInt16(dsInputXml.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                    curPoint = new Point(x + 150, y);
                    dc.DrawText(MakeText(Convert.ToString(App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId),
                       Convert.ToString(dsInputXml.Tables["Body"].Rows[0]["Font"]),
                        Convert.ToInt16(dsInputXml.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                    y = y + Convert.ToInt16(dsInputXml.Tables["Body"].Rows[0]["Size"]) + 10;
                    x = 15;
                }
                #endregion

                #region PlayerFirstName
                if (dsInputXml.Tables["Body"] != null && dsInputXml.Tables["PlayerFirstName"] != null &&
                    table.TableName == "Body")
                {
                    curPoint = new Point(x, y);
                    dc.DrawText(MakeText(Convert.ToString(dsInputXml.Tables["PlayerFirstName"].Rows[0]["Label"]),
                       Convert.ToString(dsInputXml.Tables["Body"].Rows[0]["Font"]),
                        Convert.ToInt16(dsInputXml.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                    curPoint = new Point(x + 150, y);
                    dc.DrawText(MakeText(Convert.ToString(App.ObjAwardPurchasesDetail.PlayerInformation.PlayerName),
                       Convert.ToString(dsInputXml.Tables["Body"].Rows[0]["Font"]),
                        Convert.ToInt16(dsInputXml.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                    y = y + Convert.ToInt16(dsInputXml.Tables["Body"].Rows[0]["Size"]) + 10;
                    x = 15;
                }
                #endregion

                #region Items
                if (dsInputXml.Tables["Body"] != null && dsInputXml.Tables["Item"] != null &&
                   table.TableName == "ItemLoop")
                {

                    curPoint = new Point(x, y);
                    dc.DrawText(MakeText(Convert.ToString(dsInputXml.Tables["ItemName"].Rows[0]["Label"]),
                       Convert.ToString(dsInputXml.Tables["ItemName"].Rows[0]["Font"]),
                        Convert.ToInt16(dsInputXml.Tables["ItemName"].Rows[0]["Size"]), "Black"), curPoint);
                    curPoint = new Point(x + 150, y);
                    dc.DrawText(MakeText(Convert.ToString(dsInputXml.Tables["ItemPrice"].Rows[0]["Label"]),
                       Convert.ToString(dsInputXml.Tables["ItemName"].Rows[0]["Font"]),
                        Convert.ToInt16(dsInputXml.Tables["ItemName"].Rows[0]["Size"]), "Black"), curPoint);
                    curPoint = new Point(x + 190, y);
                    dc.DrawText(MakeText(Convert.ToString(dsInputXml.Tables["ItemQty"].Rows[0]["Label"]),
                       Convert.ToString(dsInputXml.Tables["ItemName"].Rows[0]["Font"]),
                        Convert.ToInt16(dsInputXml.Tables["ItemName"].Rows[0]["Size"]), "Black"), curPoint);
                    curPoint = new Point(x + 220, y);
                    dc.DrawText(MakeText(Convert.ToString(dsInputXml.Tables["ItemCostOfPurchase"].Rows[0]["Label"]),
                       Convert.ToString(dsInputXml.Tables["ItemName"].Rows[0]["Font"]),
                        Convert.ToInt16(dsInputXml.Tables["ItemName"].Rows[0]["Size"]), "Black"), curPoint);                    
                    curPoint = new Point(x + 260, y);
                    dc.DrawText(MakeText(Convert.ToString(dsInputXml.Tables["ItemBucketViewName"].Rows[0]["Label"]),
                       Convert.ToString(dsInputXml.Tables["ItemName"].Rows[0]["Font"]),
                        Convert.ToInt16(dsInputXml.Tables["ItemName"].Rows[0]["Size"]), "Black"), curPoint);
                    y = y + Convert.ToInt16(dsInputXml.Tables["Body"].Rows[0]["Size"]) + 10;                    
                    x = 15;
                    foreach (var item in App.ObjAwardPurchasesDetail.ShoppingCart)
                    {
                        x = 15;
                        curPoint = new Point(x, y);
                        if (Convert.ToString(item.PrizeName).Length > 20)
                        {
                            item.PrizeName = item.PrizeName.Substring(0, 19) + "..";
                        }
                        dc.DrawText(MakeText(Convert.ToString(item.PrizeName),
                           Convert.ToString(dsInputXml.Tables["ItemName"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXml.Tables["ItemName"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 150, y);
                         dc.DrawText(MakeText(Convert.ToString(Convert.ToInt32(item.PrizeCost)),
                      
                           Convert.ToString(dsInputXml.Tables["ItemName"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXml.Tables["ItemName"].Rows[0]["Size"]), "Black"), curPoint);

                        curPoint = new Point(x + 190, y);
                        dc.DrawText(MakeText(Convert.ToString(item.Quantity),
                           Convert.ToString(dsInputXml.Tables["ItemName"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXml.Tables["ItemName"].Rows[0]["Size"]), "Black"), curPoint);
                        curPoint = new Point(x + 220, y);
                        dc.DrawText(MakeText(Convert.ToString(item.CostOfPurchase),
                           Convert.ToString(dsInputXml.Tables["ItemName"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXml.Tables["ItemName"].Rows[0]["Size"]), "Black"), curPoint);
                        curPoint = new Point(x + 250, y);
                        dc.DrawText(MakeText(Convert.ToString(item.BucketViewName),
                           Convert.ToString(dsInputXml.Tables["ItemName"].Rows[0]["Font"]),
                            Convert.ToInt16(dsInputXml.Tables["ItemName"].Rows[0]["Size"]), "Black"), curPoint);
                        y = y + 20;
                        if (!string.IsNullOrEmpty(item.PrizeShippingAddress.Address1))
                        {
                            curPoint = new Point(x, y);
                            dc.DrawText(MakeText("(" + Convert.ToString(item.PrizeShippingAddress.CompleteAddress) + ")",
                               Convert.ToString(dsInputXml.Tables["ItemName"].Rows[0]["Font"]),
                                Convert.ToInt16(dsInputXml.Tables["ItemName"].Rows[0]["Size"]), "Black"), curPoint);
                        }
                        y = y + 20;
                        x = 15;
                    }
                }
                if (dsInputXml.Tables["Body"] != null && dsInputXml.Tables["PlayerRedeemedPoints"] != null &&
                   table.TableName == "Prize")
                {
                    curPoint = new Point(x, y);
                    dc.DrawText(MakeText(Convert.ToString(dsInputXml.Tables["PlayerRedeemedPoints"].Rows[0]["Label"]),
                       Convert.ToString(dsInputXml.Tables["Body"].Rows[0]["Font"]),
                        Convert.ToInt16(dsInputXml.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);

                    curPoint = new Point(x + 150, y);
                    dc.DrawText(MakeText(Convert.ToString(App.ObjAwardPurchasesDetail.ShoppingCart.Sum(a => a.CostOfPurchase)),
                       Convert.ToString(dsInputXml.Tables["Body"].Rows[0]["Font"]),
                        Convert.ToInt16(dsInputXml.Tables["Body"].Rows[0]["Size"]), "Black"), curPoint);
                    y = y + Convert.ToInt16(dsInputXml.Tables["Body"].Rows[0]["Size"]) + 10;
                    x = 15;
                }



                #endregion


                #endregion

                #region Footer
                if (dsInputXml.Tables["Footer"] != null && dsInputXml.Tables["Line"] != null &&
                    table.TableName == "Line")
                {
                    string strFooter = "";
                    for (int i = 0; i <= dsInputXml.Tables["Line"].Rows.Count - 1; i++)
                    {
                        string strPrint = Convert.ToString(dsInputXml.Tables["Line"].Rows[i][0]);
                        strFooter += strPrint + "\n";
                    }
                    curPoint = new Point(x, y);
                    FormattedText formattedText = new FormattedText(
                        strFooter,
                        CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight,
                        new Typeface(Convert.ToString(dsInputXml.Tables["Footer"].Rows[0]["Font"])),
                        Convert.ToInt16(dsInputXml.Tables["Footer"].Rows[0]["Size"]),
                        Brushes.Black);

                    // Set a maximum width and height. If the text overflows these values, an ellipsis "..." appears.
                    formattedText.MaxTextWidth = 260;
                    formattedText.MaxTextHeight = 1500;
                    formattedText.LineHeight = Convert.ToInt16(dsInputXml.Tables["Footer"].Rows[0]["Size"]) + 10;
                    formattedText.TextAlignment = TextAlignment.Center;

                    dc.DrawText(formattedText, curPoint);
                }

                #endregion
            }
            dc.Close();
            #endregion

            try
            {
                var printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    printDialog.PrintVisual(dv, "Print");
                }
            }
            catch (Exception ex)
            {
                LoggingManager.LogEvent(LogLevel.Error, ex);
            }
        }

        /// <summary>
        /// Make the text as per font, fontSize and fontColor
        /// </summary>
        /// <param name="text"></param>
        /// <param name="font"></param>
        /// <param name="fontSize"></param>
        /// <param name="fontColor"></param>
        /// <returns></returns>
        private static FormattedText MakeText(string text, string font, int fontSize, string fontColor)
        {
            return new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(font), fontSize, Brushes.Black);
        }
    }

    /// <summary>
    /// Entity use for print the slip
    /// </summary>
    public class CompTemplate
    {
        /// <summary>
        /// Data List Property
        /// </summary>
        public BindingList<Data> DataList { get; set; }
    }

    /// <summary>
    /// Class used for data holding in print slip
    /// </summary>
    public class Data
    {
        string _font;
        int _size;
        int _bold;
        int _italics;
        string _dataItem;
        string _text = " ";

        /// <summary>
        /// Make clone of data
        /// </summary>
        /// <param name="copy"></param>
        public Data(Data copy)
        {
            X = copy.X;
            Y = copy.Y;

            Font = copy.Font;
            Size = copy.Size;
            Bold = copy.Bold;
            Italics = copy.Italics;
            ColorName = copy.ColorName;
            Type = copy.Type;
            DataItem = copy.DataItem;
            Text = copy.Text;
            ExpectedSizeDirty = copy.ExpectedSizeDirty;
        }

        /// <summary>
        /// X axis
        /// </summary>
        [XmlAttribute]
        public long X { get; set; }
        /// <summary>
        /// Y axis
        /// </summary>
        [XmlAttribute]
        public long Y { get; set; }

        /// <summary>
        /// Font 
        /// </summary>
        [XmlAttribute]
        public string Font { get { return _font; } set { _font = value; ExpectedSizeDirty = true; } }
        /// <summary>
        /// Font size
        /// </summary>
        [XmlAttribute]
        public int Size { get { return _size; } set { _size = value; ExpectedSizeDirty = true; } }
        /// <summary>
        /// font Bold
        /// </summary>
        [XmlAttribute]
        public int Bold { get { return _bold; } set { _bold = value; ExpectedSizeDirty = true; } }
        /// <summary>
        /// Font Italic
        /// </summary>
        [XmlAttribute]
        public int Italics { get { return _italics; } set { _italics = value; ExpectedSizeDirty = true; } }
        /// <summary>
        /// Font color
        /// </summary>
        [XmlAttribute]
        public string ColorName { get; set; }
        /// <summary>
        /// Font Type
        /// </summary>
        [XmlAttribute]
        public string Type { get; set; }
        /// <summary>
        /// Hosizontal Alignment
        /// </summary>
        [XmlAttribute]
        public string HorizontalAlign { get; set; }
        /// <summary>
        /// Data Items
        /// </summary>
        [XmlAttribute]
        public string DataItem { get { return _dataItem; } set { _dataItem = value; ExpectedSizeDirty = true; } }
        /// <summary>
        /// Data Text
        /// </summary>
        [XmlAttribute]
        public string Text { get { return _text; } set { _text = value; ExpectedSizeDirty = true; } }
        /// <summary>
        /// Expected size
        /// </summary>
        [XmlIgnore]
        public bool ExpectedSizeDirty { get; set; }
    }
}

