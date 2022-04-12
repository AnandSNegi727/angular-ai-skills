using System;
using System.IO;
using System.Windows.Media.Imaging;
using AwardPurchases.DAL;

namespace AwardPurchases.Common
{
    /// <summary>
    /// Image Manipulation Helper
    /// </summary>
    public static class ImageUtility
    {
        /// <summary>
        /// Get Bitmap Image from binary
        /// </summary>
        /// <param name="byteVal"></param>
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
                ErrorLoggerDal.ErrorLog("GetBitmapImage", "AwardPurchases.ImageUtility", ex.Message);
            }
            return myBitmapImage;
        }
    }
}
