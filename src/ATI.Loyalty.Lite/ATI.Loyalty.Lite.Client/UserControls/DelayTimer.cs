using System;
using System.Timers;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    public class DelayTimer
    {
        public delegate void timerDelegate(object data);

        private Timer _timer = null;
        private object _data = null;
        private timerDelegate _method = null;

        public DelayTimer()
        {
        }

        ~DelayTimer()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Elapsed -= new ElapsedEventHandler(TimerElapsed);
                _timer = null;
            }
        }

        public bool Start(double interval, object data, timerDelegate method)
        {
            try
            {
                if (_timer == null)
                {
                    _timer = new Timer();
                    _timer.Elapsed += new ElapsedEventHandler(TimerElapsed);
                }

                _timer.Interval = interval;
                _method = method;
                _data = data;

                _timer.Stop();
                _timer.Start();
            }
            catch (Exception)
            {
                
            }

            return true;
        }

        public bool Stop()
        {
            try
            {
                if (_timer != null)
                {
                    _timer.Stop();
                }
            }
            catch (Exception)
            {
                
            }

            return true;
        }

        private void TimerElapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                _timer.Stop();

                if (_method != null)
                {
                    _method(_data);
                }
            }
            catch (Exception ex)
            {
                String str = ex.Message;
                Console.WriteLine(str);

            }
        }
    }
}
