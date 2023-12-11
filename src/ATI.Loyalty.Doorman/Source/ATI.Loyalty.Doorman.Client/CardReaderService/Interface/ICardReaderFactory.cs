using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using ATI.Loyalty.Doorman.Client.CardReaderService.Serial;

namespace ATI.Loyalty.Doorman.Client.CardReaderService.Interface
{
    public interface ICardReaderFactory
    {
        ICardReader Create(SerialConnectionProperties prop);
        ICardReader Create(TextBox box);
    }
}
