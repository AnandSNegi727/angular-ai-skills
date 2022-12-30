using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BulkCardPrintCardPrint.Enum;

namespace BulkCardPrintCardPrint.Entities
{
    public class EncoderItem
    {
        private EncoderType _encoder = EncoderType.DataCard;

        public EncoderItem(EncoderType encoder)
        {
            _encoder = encoder;
        }

        public string Name 
        {
            get
            {
                return System.Enum.GetName(typeof(EncoderType), _encoder);
            }
        }

        public int EncoderTypeID
        {
            get
            {
                return (int)_encoder;
            }

            set
            {
                _encoder = (EncoderType)value;
            }
        }
    }
}
