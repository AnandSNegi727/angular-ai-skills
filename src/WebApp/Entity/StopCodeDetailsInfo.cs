using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class StopCodeDetailsInfo
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the MenuId
        /// </summary>

        public long MenuId
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the StopCodeID
        /// </summary>


        public long StopCodeID
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the StopCode
        /// </summary>

        public int StopCode
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the FunctionId
        /// </summary>


        public long FunctionId
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the FunctionName
        /// </summary>

        public string FunctionName
        {
            get;
            set;
        }



        #endregion
    }
}
