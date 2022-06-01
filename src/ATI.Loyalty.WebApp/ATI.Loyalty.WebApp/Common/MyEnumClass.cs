using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.Common.Shared.Enum
{
    public static class MyEnumClass
    {
        public const string
            Dropdown = "Dropdown",
            Textbox = "TextBox",
            Listbox = "Listbox",
            Calender = "Calender",
            StartDate = "StartDate",
            EndDate = "EndDate",

            uc_Dropdown = "uc_Dropdown.ascx",
            uc_Calender = "uc_Calender.ascx",
            uc_ListBox = "uc_ListBox.ascx",
            uc_TextBox = "uc_TextBox.ascx";

        public enum Controls
        {
            [Description("uc_Dropdown.ascx")]
            Dropdown,

            [Description("uc_Calender.ascx")]
            Calender,

            [Description("uc_ListBox.ascx")]
            Listbox,

            [Description("uc_TextBox.ascx")]
            Textbox,

            [Description("Control")]
            Control,
        };
    }

}
