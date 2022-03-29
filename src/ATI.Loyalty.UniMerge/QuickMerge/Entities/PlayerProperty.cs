using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace QuickMerge.Entities
{
    public class PlayerProperty
    {
        public long PropertyId { get; set; }
        public string PropertyName { get; set; }
        public long PlayerId { get; set; }
        public DateTime LastPlayedDate { get; set; }

        public byte[] PropImage { get; set; }

        private string _lastPlayed;

        public string LastPlayed
        {
            get
            {
                _lastPlayed = string.Empty;
                if (LastPlayedDate != DateTime.MinValue)
                {
                    _lastPlayed = "last played " + LastPlayedDate.ToShortDateString();
                }
                return _lastPlayed;
            }
        } 
    }
}
