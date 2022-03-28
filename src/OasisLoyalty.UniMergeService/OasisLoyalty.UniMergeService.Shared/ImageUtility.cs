using HA.Common.Container;
using HA.Common.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace OasisLoyalty.UniMergeService.Shared
{
    /// <summary>
    /// 
    /// </summary>
    public static class ImageUtility
    {

        /// <summary>
        /// Gets the bitmap image.
        /// </summary>
        /// <param name="byteVal">The byte value.</param>
        /// <returns></returns>
        public static BitmapImage GetBitmapImage(byte[] byteVal)
        {
            var myBitmapImage = new BitmapImage();
            try
            {
                var strmImg = new MemoryStream(byteVal);
                myBitmapImage.BeginInit();
                myBitmapImage.StreamSource = strmImg;
                myBitmapImage.DecodePixelWidth = 200;
                myBitmapImage.EndInit();
            }
            catch (Exception ex)
            {
                ILogger _logger = Unity.Resolve<ILogger>();
                _logger.Log(ex.ToString());
            }
            return myBitmapImage;
        }
    }
}
