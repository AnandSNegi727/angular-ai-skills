using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ATI.Loyalty.Common.CardReader;

namespace ATI.Loyalty.Doorman.Client.CardReaderService.Interface
{
    public interface ICardReader
    {
        event CardSwipedHandler CardSwiped;
        bool Connect();
        void DisConnect();
        bool Enabled { get; set; }
    }
}
