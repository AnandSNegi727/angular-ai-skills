using System;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using ATI.Loyalty.Common.CardReader;
using ATI.Loyalty.Doorman.Client.CardReaderService.Interface;

namespace ATI.Loyalty.Doorman.Client.CardReaderService.Serial
{
    /// <summary>
    /// This class implements the TokenWorks CardReader and overrides Dispose for cleanup of unmanaged resources
    /// </summary>
    public class SerialCardReader : IDisposable, ICardReader
    {
        private SerialPort _comPort = null;
        private String _cardReadData = String.Empty;
        private static char track1Start = '%';
        private static char track2Start = ';';
        private static char trackEnd = '?';
        private SerialConnectionProperties Properties { get; set; }
        private Timer _trackResetTimer;
        private bool _track1received = false;
        private bool _track2received = false;
        private int _pollRate = 2000;
        // Track whether Dispose has been called.
        private bool disposed = false;

        private bool disconnected = false;

        public event CardSwipedHandler CardSwiped;

        public bool Enabled { get; set; }

        /// <summary>
        /// constructor with configuration data
        /// </summary>
        /// <param name="properties"></param>
        public SerialCardReader(SerialConnectionProperties properties, int pollRate = 2000)
            : this(pollRate)
        {
            Properties = properties;
        }

        /// <summary>
        /// base constructor
        /// </summary>
        public SerialCardReader(int pollRate = 2000)
        {
            _comPort = new SerialPort();

            _pollRate = pollRate;

            _comPort.ErrorReceived += new SerialErrorReceivedEventHandler(ErrorReceived);
            _comPort.PinChanged += new SerialPinChangedEventHandler(PinChanged);
            _comPort.DataReceived += new SerialDataReceivedEventHandler(DataReceived);

            _trackResetTimer = new Timer(new TimerCallback(ResetTrackFlags));
            _trackResetTimer.Change(_pollRate, _pollRate);

            Enabled = false;
        }

        // provide destructor to cleanup unmanaged code
        ~SerialCardReader()
        {
            // cleanup unmanaged objects
            DisConnect();
        }

        /// <summary>
        /// connect to serial card reader
        /// </summary>
        /// <returns></returns>
        public bool Connect()
        {
            if (Properties == null)
                throw new NotConfiguredException();

            if (_comPort.IsOpen == true)
            {
                _comPort.Close();
                Thread.Sleep(500);  // wait for port to close
            }

            _comPort.BaudRate = Properties.BaudRate;
            _comPort.DataBits = Properties.DataBits;
            _comPort.StopBits = Properties.StopBits;
            _comPort.Parity = Properties.Parity;
            _comPort.PortName = Properties.ComPort;

            // exceptions thrown here will be caught by calling app
            _comPort.Open();

            Enabled = true;

            return true;
        }

        public void DisConnect()
        {
            if (!this.disconnected)
            {
                Dispose();

                disconnected = true;
            }
        }

        private void ResetTrackFlags(object sender)
        {
            _track1received = false;
            _track2received = false;
        }

        private void DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            var bytesToRead = _comPort.BytesToRead;
            if (bytesToRead > 0)
            {
                try
                {
                    byte[] buffer = new byte[bytesToRead];
                    _comPort.Read(buffer, 0, bytesToRead);
                    var bufferStr = Encoding.UTF8.GetString(buffer);

                    // do not process incoming characters if disabled
                    if (!Enabled)
                        return;

                    _cardReadData += bufferStr;
                    //Debug.WriteLine("bufferStr = [" + bufferStr + "]");

                    // have we processed all tracks currently captured?
                    while (_cardReadData.Contains(trackEnd))
                    {
                        // get first track end in string
                        var endIdx = _cardReadData.IndexOf(trackEnd);
                        var trimData = _cardReadData.Substring(0, endIdx + 1);
                        // is this track 1?
                        int startIdx = trimData.IndexOf(track1Start);
                        if (startIdx == -1)
                            startIdx = trimData.IndexOf(track2Start);

                        if (startIdx != -1)
                        {
                            var trackData = trimData.Substring(startIdx, trimData.Length - startIdx);
                            Debug.WriteLine("Found track info [" + trackData + "]");
                            Notify(trackData);
                        }

                        // remove the processed track data from the buffer
                        _cardReadData = _cardReadData.Substring(endIdx + 1, _cardReadData.Length - endIdx - 1);

                        Debug.WriteLine("Remaining buffer: [" + _cardReadData + "]");
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("EXCEPTION:  " + ex.Message);
                }
            }
            else
                Debug.WriteLine("no data read");
        }

        /// <summary>
        /// send notification to connected services, if any
        /// </summary>
        /// <param name="trackData"></param>
        private void Notify(string trackData)
        {
            if (CardSwiped != null)
            {
                // restart the timer
                _trackResetTimer.Change(_pollRate, _pollRate);

                CardTrackParsedEventArgs args = new CardTrackParsedEventArgs();
                args.CardSwipeTime = DateTime.Now;

                if (trackData[0] == track1Start && !_track1received)
                {
                    args.CardTrack = CardTrack.TrackOne;
                    _track1received = true;
                }
                else if (trackData[0] == track2Start && !_track2received)
                {
                    args.CardTrack = CardTrack.TrackTwo;
                    _track2received = true;
                }
                else
                {
                    Debug.WriteLine(String.Format("Ignoring track data of {0} as its track has already been sent", trackData));
                    return; // ignore any duplicate track sends or other undecipherable string data
                }

                args.TrackData = trackData.Substring(1, trackData.Length - 2); // trim starting and ending sentinels            

                try
                {
                    IAsyncResult AsyncCardSwipedResult = CardSwiped.BeginInvoke(this, args, null, null);
                    CardSwiped.EndInvoke(AsyncCardSwipedResult);
                }
                catch (Exception)
                {
                }
            }
        }

        private void PinChanged(object sender, SerialPinChangedEventArgs e)
        {
            Debug.WriteLine("PinChanged - " + e.EventType.ToString());
        }

        private void ErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            Debug.WriteLine("ErrorReceived - " + e.EventType.ToString());
        }

        // Implement IDisposable.
        // Do not make this method virtual.
        // A derived class should not be able to override this method.
        public void Dispose()
        {
            // Check to see if Dispose has already been called.
            if (!this.disposed)
            {
                if (_comPort != null)
                {
                    if (_comPort.IsOpen)
                    {
                        _comPort.Close();
                    }

                    _comPort.ErrorReceived -= new SerialErrorReceivedEventHandler(ErrorReceived);
                    _comPort.PinChanged -= new SerialPinChangedEventHandler(PinChanged);
                    _comPort.DataReceived -= new SerialDataReceivedEventHandler(DataReceived);

                    _comPort.Dispose();
                    _comPort = null;
                }

                if (_trackResetTimer != null)
                {
                    _trackResetTimer.Dispose();
                    _trackResetTimer = null;
                }

                // Note disposing has been done.
                disposed = true;
            }
        }
    }
}
