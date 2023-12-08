using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using ATI.Loyalty.Doorman.Common.Entity;

namespace ATI.Loyalty.Doorman.Client.ViewModel
{
    public class OverrideVM : INotifyPropertyChanged
    {
        public OverrideVM()
        {
            PasswordValue = string.Empty;
            SelectedReasonCode = null;
            Comment = string.Empty;
        }

        bool showPassword;
        public bool ShowPassword
        {
            get { return showPassword; }
            set
            {
                showPassword = value;
                RaisePropertyChanged("ShowPasswordVisiblity");
            }
        }

        bool requirePassword;
        public bool RequirePassword
        {
            get { return requirePassword; }
            set
            {
                requirePassword = value;
                RaisePropertyChanged("RequirePasswordVisiblity");
            }
        }

        string passwordValue;
        public string PasswordValue
        {
            get
            {
                return passwordValue;
            }
            set
            {
                passwordValue = value;
                RaisePropertyChanged("PasswordValue");
                RaisePropertyChanged("ErrorMessage");
            }
        }

        public System.Windows.Visibility ShowPasswordVisiblity
        {
            get
            {
                return showPassword ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
            }
        }

        public System.Windows.Visibility RequirePasswordVisiblity
        {
            get
            {
                return showPassword && requirePassword ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
            }
        }

        bool showReasonCode;
        public bool ShowReasonCode
        {
            get { return showReasonCode; }
            set
            {
                showReasonCode = value;
                RaisePropertyChanged("ShowReasonCodeVisiblity");
                RaisePropertyChanged("ErrorMessage");
            }
        }

        bool requireReasonCode;
        public bool RequireReasonCode
        {
            get { return requireReasonCode; }
            set
            {
                requireReasonCode = value;
                RaisePropertyChanged("RequireReasonCodeVisiblity");
                RaisePropertyChanged("ErrorMessage");
            }
        }

        DoormanReasonCode selectedReasonCode;
        public DoormanReasonCode SelectedReasonCode
        {
            get
            {
                return selectedReasonCode;
            }
            set
            {
                selectedReasonCode = value;
                RaisePropertyChanged("SelectedReasonCode");
            }
        }

        public System.Windows.Visibility ShowReasonCodeVisiblity
        {
            get
            {
                return showReasonCode ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
            }
        }

        public System.Windows.Visibility RequireReasonCodeVisiblity
        {
            get
            {
                return showReasonCode && requireReasonCode ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
            }
        }

        bool showComment;
        public bool ShowComment
        {
            get { return showComment; }
            set
            {
                showComment = value;
                RaisePropertyChanged("ShowCommentVisiblity");
            }
        }

        bool requireComment;
        public bool RequireComment
        {
            get { return requireComment; }
            set
            {
                requireComment = value;
                RaisePropertyChanged("RequireCommentVisiblity");
            }
        }


        string comment;
        public string Comment
        {
            get
            {
                return comment;
            }
            set
            {
                comment = value;
                RaisePropertyChanged("Comment");
                RaisePropertyChanged("ErrorMessage");
            }
        }

        public System.Windows.Visibility ShowCommentVisiblity
        {
            get
            {
                return showComment ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
            }
        }

        public System.Windows.Visibility RequireCommentVisiblity
        {
            get
            {
                return showComment && requireComment ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
            }
        }

        public string ErrorMessage
        {
            get
            {
                if (requirePassword && string.IsNullOrEmpty(PasswordValue))
                {
                    return "Enter Password";
                }

                if (requireReasonCode && selectedReasonCode == null)
                {
                    return "Select Reason Code";
                }

                if (requireComment && string.IsNullOrEmpty(comment))
                {
                    return "Provide Comment";
                }

                return string.Empty;
            }
        }


        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;

        private void RaisePropertyChanged(string prop)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
            }
        }
        #endregion
    }
}
