using ATI.Loyalty.Common.Business.Utilities;

namespace QuickMerge.Wrappers
{
    public class PropertyUtilsWrapper : IPropertyUtilsWrapper
    {
        /// <summary>
        /// Determines whether [is ati property] [the specified propery identifier].
        /// </summary>
        /// <param name="properyId">The propery identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is ati property] [the specified propery identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsATIProperty(long properyId)
        {
           return PropertyUtils.IsATIProperty(properyId);
        }
    }
}
