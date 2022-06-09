using System.Windows.Controls;
using System.Windows.Media;
using System.Globalization;
using System.Windows;
using System.Windows.Documents;
using System.Xml.Serialization;
using System.ComponentModel;
using System.Xml;
using System.IO;
using System.Data;
using ATI.Loyalty.Lite.Client.Manager;

namespace ATI.Loyalty.Lite.Client.AppCode
{
    class CompPrint : DocumentPaginator
    {
        private Size _PageSize;
        private CompTemplate _template;
        private DataTable _table;
        private string _PlayerName;

        public CompPrint(string compTemplate, DataTable table, string playerName)
        {
            _template = ConvertXML2PrintTemplate(compTemplate);
            _table = table;
            _PlayerName = playerName;
        }

        public static CompTemplate ConvertXML2PrintTemplate(string xml)
        {
           
            //Deserialize the XML into objects for editing
            var emptyNamepsaces = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });
            var serializer = new XmlSerializer(typeof(CompTemplate));

            CompTemplate compTemplate;
            using (var stream = new StringReader(xml))
            {
                compTemplate = (CompTemplate)serializer.Deserialize(stream);
            }

            return compTemplate;
        }

        public override DocumentPage GetPage(int pageNumber)
        {
            var page = new PageElement(_template, _table, _PlayerName);

            page.Measure(PageSize);
            page.Arrange(new Rect(new Point(0, 0), PageSize));

            return new DocumentPage(page);
        }

        public override bool IsPageCountValid
        {
            get { return true; }
        }

        public override int PageCount
        {
            get { return 1; }
        }

        public override Size PageSize
        {
            get { return _PageSize; }
            set
            {
                _PageSize = value;
            }
        }

        public override IDocumentPaginatorSource Source
        { get { return null; } }
    }


    public class PageElement : UserControl
    {
        private CompTemplate _template;
        private DataTable _table;
        private string _PlayerName;

        public PageElement(CompTemplate template, DataTable datatable, string playerName)
        {
            _template = template;
            _table = datatable;
            _PlayerName = playerName;
        }

        private static FormattedText MakeText(string text, string font, int fontSize, string fontColor)
        {
            return new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(font), fontSize, Brushes.Black, ClientManager.PixelsPerDip);
        }

        protected override void OnRender(DrawingContext dc)
        {
            if (_template != null)
            {
                foreach (var item in _template.DataList)
                {
                    Point curPoint = new Point(item.X, item.Y);
                    string printText;
                    if (item.Type.ToUpper() == "DATABASE" && _table != null && _table.Rows.Count > 0)
                    {
                        try
                        {
                            printText = _table.Rows[0][item.DataItem].ToString();
                        }
                        catch
                        {
                            printText = "ERROR#" + item.DataItem;
                        }
                    }
                    else if (item.Type.ToUpper() == "PLAYERNAME")
                    {
                        printText = _PlayerName;
                    }
                    else
                    {
                        printText = item.Text;
                    }

                    dc.DrawText(MakeText(printText, item.Font, item.Size, item.ColorName), curPoint);
                }
            }
        }
    }

    public class CompTemplate
    {
        /// <summary>
        /// Gets or sets the data list.
        /// </summary>
        /// <value>
        /// The data list.
        /// </value>
        public BindingList<Data> DataList { get; set; }
    }


    public class Data
    {
        string _font = null;
        int _size = 0;
        int _bold = 0;
        int _italics = 0;
        string _dataItem = null;
        string _text = " ";

        public Data() { }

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
            HorizontalAlign = copy.HorizontalAlign;

            //ExpectedSize = copy.ExpectedSize;
            ExpectedSizeDirty = copy.ExpectedSizeDirty;
        }

        [XmlAttribute]
        public long X { get; set; }
        [XmlAttribute]
        public long Y { get; set; }

        [XmlAttribute]
        public string Font { get { return _font; } set { _font = value; ExpectedSizeDirty = true; } }
        [XmlAttribute]
        public int Size { get { return _size; } set { _size = value; ExpectedSizeDirty = true; } }
        [XmlAttribute]
        public int Bold { get { return _bold; } set { _bold = value; ExpectedSizeDirty = true; } }
        [XmlAttribute]
        public int Italics { get { return _italics; } set { _italics = value; ExpectedSizeDirty = true; } }
        [XmlAttribute]
        public string ColorName { get; set; }
        [XmlAttribute]
        public string Type { get; set; }
        [XmlAttribute]
        public string HorizontalAlign { get; set; }
        [XmlAttribute]
        public string DataItem { get { return _dataItem; } set { _dataItem = value; ExpectedSizeDirty = true; } }
        [XmlAttribute]
        public string Text { get { return _text; } set { _text = value; ExpectedSizeDirty = true; } }

        [XmlIgnore]
        public bool ExpectedSizeDirty { get; set; }
    }
}
