using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace ATI.Loyalty.Lite.Client.Utilities
{
    public class MaskedTextBox : TextBox
    {
        private bool IsNumericKeyPressed = true; 
        public TextBoxMask Mask { get; set; }

        public MaskedTextBox()
        {
            //this.KeyDown += txtPhoneNumber_KeyDown;
            //this.KeyUp += txtPhoneNumber_KeyDown;
            this.TextChanged += new TextChangedEventHandler(MaskedTextBox_TextChanged);
        }

        private void txtPhoneNumber_KeyDown(object sender, KeyEventArgs e)
        {
           IsNumericKeyPressed = !(e.Key == Key.Delete || e.Key == Key.Back);
        }

        void MaskedTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var temp = this.CaretIndex;
            var tbEntry = sender as MaskedTextBox;

            if (tbEntry != null && tbEntry.Text.Length > 0)
            {
                var a = this.CaretIndex;
                tbEntry.Text = formatNumber(tbEntry.Text, tbEntry.Mask);
                this.CaretIndex = a;
            }
            var len = tbEntry.Text.Length - new String(tbEntry.Text.ToCharArray().Where(char.IsDigit).Take(10).ToArray()).Length;
            //if (IsNumericKeyPressed)
            //{

            //}
            this.CaretIndex++;
        }

        public static StringBuilder FormatFor10DigitPhone(string sb)
        {
            StringBuilder sb2 = new StringBuilder();

            if (sb.Length > 0) sb2.Append("(");

            if (sb.Length > 0) sb2.Append(sb.Substring(0, 1));
            if (sb.Length > 1) sb2.Append(sb.Substring(1, 1));
            if (sb.Length > 2) sb2.Append(sb.Substring(2, 1));

            if (sb.Length > 3) sb2.Append(") ");

            if (sb.Length > 3) sb2.Append(sb.Substring(3, 1));
            if (sb.Length > 4) sb2.Append(sb.Substring(4, 1));
            if (sb.Length > 5) sb2.Append(sb.Substring(5, 1));

            if (sb.Length > 6) sb2.Append("-");

            if (sb.Length > 6) sb2.Append(sb.Substring(6, 1));
            if (sb.Length > 7) sb2.Append(sb.Substring(7, 1));
            if (sb.Length > 8) sb2.Append(sb.Substring(8, 1));
            if (sb.Length > 9) sb2.Append(sb.Substring(9, 1));

            return sb2;
        }

        public static string formatNumber(string MaskedNum, TextBoxMask phoneFormat)
        {
            int x;
            StringBuilder sb = new StringBuilder();
            StringBuilder sb2 = new StringBuilder();

            if (MaskedNum != null)
            {
                for (int i = 0; i < MaskedNum.Length; i++)
                {
                    if (int.TryParse(MaskedNum.Substring(i, 1), out x))
                    {
                        sb.Append(x.ToString());
                    }
                }
                switch (phoneFormat)
                {
                    case TextBoxMask.Phone10Digit:
                        return FormatFor10DigitPhone(sb.ToString()).ToString();

                    default:
                        break;
                }

            }
            return sb.ToString();
        }
    }
}
