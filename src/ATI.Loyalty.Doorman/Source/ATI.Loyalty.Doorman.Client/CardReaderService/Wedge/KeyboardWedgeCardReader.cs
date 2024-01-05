using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ATI.Loyalty.Common.CardReader.Parser;
using ATI.Loyalty.Common.CardReader;
using ATI.Loyalty.Doorman.Client.CardReaderService.Interface;
using System.Windows.Controls;

namespace ATI.Loyalty.Doorman.Client.CardReaderService.Wedge
{
    public class KeyboardWedgeCardReader : ICardReader,IDisposable
    {
        public event CardSwipedHandler CardSwiped;
        private delegate void SetFocusDelegate();

        private TextBox _capture;
        private Timer _trackResetTimer;
        private bool _track1received = false;
        private bool _track2received = false;
        private bool _enabled = false;
        private SetFocusDelegate _setFocus = null;
        private int _pollRate = 2000;
        private bool disconnected = false;
        private bool disposed = false;

        public bool Enabled
        {
            get { return _enabled; }

            set
            {
                if (value && _capture != null)
                    SetFocus();

                _enabled = value;
            }
        }

        public KeyboardWedgeCardReader(TextBox capture, int pollRate = 2000)
        {
            if (capture != null)
            {
                _capture = capture;

                _capture.TextChanged += new TextChangedEventHandler(CaptureTextChanged);

                _pollRate = pollRate;

                _trackResetTimer = new Timer(new TimerCallback(ResetTrackFlags));
                _trackResetTimer.Change(_pollRate, _pollRate);

                _setFocus = new SetFocusDelegate(SetFocus);
                Enabled = false;
            }
        }

        ~KeyboardWedgeCardReader()
        {
            DisConnect();
        }

        public bool Connect()
        {
            Enabled = true;

            if (_capture != null)
            {
                _capture.Dispatcher.Invoke(_setFocus);
                return true;
            }
            return false;
        }

        public void DisConnect()
        {
            if (!this.disconnected)
            {
                Dispose();

                disconnected = true;
            }
        }

        public void Dispose()
        {
            if (!this.disposed)
            {
                //nothing to cleanup
                if (_capture != null)
                {
                    _capture.TextChanged -= CaptureTextChanged;
                }

                if (_trackResetTimer != null)
                {
                    _trackResetTimer.Dispose();
                    _trackResetTimer = null;
                }

                disposed = true;
            }
        }

        private void ResetTrackFlags(object sender)
        {
            _track1received = false;
            _track2received = false;

            // ensure the focus remains on the control
            if (Enabled)
            {
                if (_capture != null)
                    _capture.Dispatcher.Invoke(_setFocus);
            }
        }

        private void SetFocus()
        {
            _capture.Clear();
            _capture.Focus();
        }

        private void CaptureTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_capture.Text.Length > 1 && Enabled)
            {
                _trackResetTimer.Change(_pollRate, _pollRate);

                var parser = new CardDataParser();
                var data = parser.Parse(_capture.Text);

                if (CardSwiped != null)
                {
                    if (data.Track1Set && !_track1received)
                    {
                        var args = new CardTrackParsedEventArgs();
                        args.CardSwipeTime = DateTime.Now;
                        args.CardTrack = CardTrack.TrackOne;
                        args.TrackData = data.Track1;

                        CardSwiped(this, args);

                        _track1received = true;
                    }

                    if (data.Track2Set && !_track2received)
                    {
                        var args = new CardTrackParsedEventArgs();
                        args.CardSwipeTime = DateTime.Now;
                        args.CardTrack = CardTrack.TrackTwo;
                        args.TrackData = data.Track2;

                        CardSwiped(this, args);

                        _track2received = true;
                    }
                }
            }
        }
    }
}
