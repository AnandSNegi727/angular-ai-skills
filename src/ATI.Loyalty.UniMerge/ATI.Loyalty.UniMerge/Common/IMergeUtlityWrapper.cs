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
    public interface IMergeUtlityWrapper
    {
        /// <summary>
        /// Shows the message.
        /// </summary>
        /// <param name="Message">The message.</param>
        void ShowMessage(string Message);
        /// <summary>
        /// Redirects the specified xaml element.
        /// </summary>
        /// <param name="xamlElement">The xaml element.</param>
        void Redirect(string xamlElement);
        /// <summary>
        /// Shows the pop up control.
        /// </summary>
        /// <param name="xamlElement">The xaml element.</param>
        void ShowPopUpControl(string xamlElement);
        /// <summary>
        /// Hides the pop up control.
        /// </summary>
        void HidePopUpControl();
    }
}
