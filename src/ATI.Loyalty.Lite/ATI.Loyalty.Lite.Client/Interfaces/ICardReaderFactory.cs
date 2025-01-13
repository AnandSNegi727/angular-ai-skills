using ATI.Loyalty.Lite.Client.Serial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace ATI.Loyalty.Lite.Client.Interfaces
{
    public interface ICardReaderFactory
    {
        ICardReader Create(SerialConnectionProperties prop);
        ICardReader Create(TextBox box);
    }
}
