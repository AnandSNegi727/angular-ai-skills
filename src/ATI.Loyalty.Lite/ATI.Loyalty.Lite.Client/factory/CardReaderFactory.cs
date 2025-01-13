using ATI.Loyalty.Lite.Client.Interfaces;
using ATI.Loyalty.Lite.Client.Serial;
using ATI.Loyalty.Lite.Client.Wedge;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;


namespace ATI.Loyalty.Lite.Client.Factory
{
    public class CardReaderFactory : ICardReaderFactory
    {
        public ICardReader Create(TextBox box)
        {
            return new KeyboardWedgeCardReader(box);
        }

        public ICardReader Create(SerialConnectionProperties prop)
        {
            return new SerialCardReader(prop);
        }
       
    }
}
