using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickMerge.Common
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="QuickMerge.Common.IMergeUtlityWrapper" />
    public class MergeUtlityWrapper : IMergeUtlityWrapper
    {
        /// <summary>
        /// Shows the message.
        /// </summary>
        /// <param name="Message">The message.</param>
        public void ShowMessage(string Message)
        {
            MergeUtlity.ShowMessage(Message);
        }
        /// <summary>
        /// Redirects the specified xaml element.
        /// </summary>
        /// <param name="xamlElement">The xaml element.</param>
        public void Redirect(string xamlElement)
        {
            MergeUtlity.Redirect(xamlElement);
        }
        /// <summary>
        /// Shows the pop up control.
        /// </summary>
        /// <param name="xamlElement">The xaml element.</param>
        public void ShowPopUpControl(string xamlElement)
        {
            MergeUtlity.ShowPopUpControl(xamlElement);
        }
        /// <summary>
        /// Hides the pop up control.
        /// </summary>
        public void HidePopUpControl()
        {
            MergeUtlity.HidePopUpControl();
        }
    }
}
