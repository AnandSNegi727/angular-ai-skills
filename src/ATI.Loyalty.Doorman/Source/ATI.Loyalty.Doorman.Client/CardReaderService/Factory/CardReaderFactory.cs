using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using ATI.Loyalty.Doorman.Client.CardReaderService.Interface;
using ATI.Loyalty.Doorman.Client.CardReaderService.Serial;
using ATI.Loyalty.Doorman.Client.CardReaderService.Wedge;

namespace ATI.Loyalty.Doorman.Client.CardReaderService.Factory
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
