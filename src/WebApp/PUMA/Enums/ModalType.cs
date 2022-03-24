using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HA.HALo.WebApp.Enums
{
    public enum ModalType
    {
        Success,
        Error,
        Warning,
        None
    }

    public enum ErrorCodes
    {
        Others = -2,
        Error = -1,
        Warning = 0,
        Success = 1
    }
}