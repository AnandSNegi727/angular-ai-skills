
/*
 * Created By                         : Lakshmy
 * Created On                         : 03/12/2012
 * Last updated On                    : 
 * ModifiedBy                         : 
 * Purpose                            : Card Printing
 * Remark                             : 
 * Copyright                          : Copyright © House Advantage 2012
             
 */

namespace ATI.Loyalty.Lite.Printing
{
    public class PrintData
    {
        private int _X;
        private int _Y;
        private string _Font;
        private int _Size;
        private bool _Bold = false;
        private bool _Italics = false;
        private string _Text;
        private string _ColorName;
        private ContentType _Type = ContentType.UnKnown;
        private string _DataItem = string.Empty;
        private bool _Underline = false;

        public ContentType ContentType
        {
            get { return _Type; }
            set { _Type = value; }
        }

        public string DataItem
        {
            get { return _DataItem; }
            set { _DataItem = value; }
        }

        public int X
        {
            get { return _X; }
            set { _X = value; }
        }

        public int Y
        {
            get { return _Y; }
            set { _Y = value; }
        }

        public int Size
        {
            get { return _Size; }
            set { _Size = value; }
        }

        public string Font
        {
            get { return _Font; }
            set { _Font = value; }
        }

        public bool Bold
        {
            get { return _Bold; }
            set { _Bold = value; }
        }

        public bool Italics
        {
            get { return _Italics; }
            set { _Italics = value; }
        }

        public string Text
        {
            get { return _Text; }
            set { _Text = value; }
        }

        public string ColorName
        {
            get { return _ColorName; }
            set { _ColorName = value; }
        }

        public PrintData()
        {

        }

        public PrintData(string text, int x, int y, int size,
                                string font, bool bold, bool italics, string colorName)
        {
            this.Text = text;
            this.X = x;
            this.Y = y;
            this.Size = size;
            this.Font = font;
            this.Bold = bold;
            this.Italics = italics;
            this.ColorName = colorName;
        }

        //Code modified on Mar 28 2012- Code base MGM Kiosk 3.0
        public bool Underline
        {
            get { return _Underline; }
            set { _Underline = value; }
        }
    }
}
