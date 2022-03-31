using System;
using System.IO;
using System.Windows.Media.Imaging;
using QuickMerge.DAL;
using OasisLoyalty.UniMergeService.Shared.Interfaces;
using System.ServiceModel;

namespace QuickMerge.Common
{
    public static class ImageUtility
    {
        #region Public Methods
        /// <summary>
        /// Gets the bitmap image.
        /// </summary>
        /// <param name="byteVal">The byte value.</param>
        /// <returns></returns>
        public static BitmapImage GetBitmapImage(byte[] byteVal)
        {
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Common.Constants.IUniMergeService);
            IUniMergeWebService _serviceClient = factory.CreateChannel();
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
                _serviceClient.ErrorLog("GetBitmapImage", "QuickMerge.ImageUtility", ex.ToString());
            }

            return myBitmapImage;
        } 
        #endregion
    }
}
