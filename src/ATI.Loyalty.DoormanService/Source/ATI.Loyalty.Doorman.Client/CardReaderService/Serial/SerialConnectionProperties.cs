using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.Doorman.Client.CardReaderService.Serial
{
    public class SerialConnectionProperties
    {
        public SerialConnectionProperties()
        {
            // default to most common values
            BaudRate = 9600;
            DataBits = 8;
            StopBits = StopBits.One;
            Parity = Parity.None;
        }

        public int BaudRate { get; set; }
        public int DataBits { get; set; }
        public StopBits StopBits { get; set; }
        public Parity Parity { get; set; }
        public String ComPort { get; set; }
    }
}
