using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System.ComponentModel;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerComment.xaml
    /// </summary>
    public partial class uctlPlayerComment : UserControl
    {
        ClientManager clientManager = new ClientManager();
        delegate void LoadDataDel();
        List<Comment> comments = new List<Comment>();


        public uctlPlayerComment()
        {
            InitializeComponent();
            ConnectionViewModel vm = new ConnectionViewModel();
            DataContext = vm;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LogUnReadMessage();
                UIHelper.RemoveCommentComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerComment CloseButton_Click -->" + ex.Message);
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlPlayerComment.xaml Unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerComment UserControl_Unloaded -->" + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
                LoadDataDel objLoadDataDel = new LoadDataDel(LoadData);
                objLoadDataDel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                ClientManager.logEvent(LogLevel.INFO, "UctlPlayerInformationSync.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerComment UserControl_Loaded -->" + ex.Message);
            }
        }


        /// <summary>
        /// Loads the data.
        /// </summary>
        public void LoadData()
        {
            try
            {
                Dispatcher.Invoke(new Action(() =>
                {
                    try
                    {
                        DialogTitleLabel.Text = string.Format("Comment for {0} {1}-{2}", ClientManager.objPlayerSearch.FirstName, ClientManager.objPlayerSearch.LastName, ClientManager.objPlayerSearch.UniversalPlayerId);
                        var Priorities = clientManager.GetCommentPriority();
                        comboPriority.DisplayMemberPath = "Name";
                        comboPriority.ItemsSource = Priorities;

                        var departments = clientManager.GetADGroupDepartmentXref();
                        departments.Insert(0, new ADGroupDepartmentXref { Name = "All" });
                        comboDepartment.ItemsSource = departments;

                        List<propertyIdDet> properties = ClientManager.allowedProperties.Where(x => true).ToList();
                        properties.Insert(0, new propertyIdDet { PropertyName = "All" });
                        comboLocation.ItemsSource = properties;
                        comboCommentType.SelectedIndex = 0;
                        LoadComment(ClientManager.IsTopPriority);
                    }
                    catch (Exception ex)
                    {
                        ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPlayerInformationSync LoadData :: " + ex.Message);
                    }

                }), null);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerComment LoadData :: " + ex.Message);
            }
        }

        void LoadComment(bool showPriorityComments = false)
        {
            ChangeMode(Mode.View);
            int selectedIndex = lstPreview.SelectedIndex;
            comments = clientManager.GetComment(ClientManager.objPlayerSearch.PlayerId);
            if (showPriorityComments)
            {
                lstPreview.ItemsSource = comments.Where(x => x.TopPriority > 0);
                ClientManager.IsTopPriority = false;
            }
            else
            {
                lstPreview.ItemsSource = comments;
            }

            lstComments.ItemsSource = null;
            lstPreview.SelectedIndex = selectedIndex;

        }

        /// <summary>
        /// Loads the complete.
        /// </summary>
        /// <param name="result">The result.</param>
        void LoadComplete(IAsyncResult result)
        {
            try
            {
                App.PageLoading = false;
                this.Dispatcher.Invoke(new System.Windows.Forms.MethodInvoker(delegate ()
                {
                    this.Visibility = Visibility.Visible;
                    ClientManager.IsTopPriority = false;
                }));
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerComment LoadData :: " + ex.Message);
            }
        }

        private void ConfirmBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                //if (WarningBox.Visibility == Visibility.Visible)
                //{
                //    DialogPanel.IsEnabled = false;
                //}
                //else
                //{
                //    DialogPanel.IsEnabled = true;
                //}
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPlayerInformationSync ConfirmBox_IsVisibleChanged");
            }
        }

        private void ConfirmBox_UserConfirmed()
        {
            try
            {
                ChangeMode(Mode.View);
            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBox_UserConfirmed function UctlPlayerInformationSync.xaml");
            }
        }
        private void ConfirmBoxSaveNew_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
        }

        private void ConfirmBoxSaveNew_UserConfirmed()
        {
            try
            {
                Comment comment = new Comment();
                comment.PriorityID = Convert.ToInt32(comboPriority.SelectedValue);
                comment.DepartmentID = Convert.ToInt32(comboDepartment.SelectedValue);
                comment.PropertyID = Convert.ToInt32(comboLocation.SelectedValue);
                comment.PlayerID = Convert.ToInt32(ClientManager.objPlayerSearch.PlayerId);
                comment.ExpireDate = Convert.ToDateTime(ExpirationDateEditor.Text);
                comment.CreatedBy = ClientManager.LogedInUser;
                comment.User = ClientManager.LogedInUser;
                comment.Comments = txtReply.Text;
                CommentType commentType = comboCommentType.SelectedValue as CommentType;
                comment.CommentType = commentType.ID == 0 ? (long?)null : commentType.ID;
                comment.TypeDueDate = DueDateEditor.IsVisible ? Convert.ToDateTime(DueDateEditor.Text) : (DateTime?)null;
                comment.TypeOwner = ResponsibleParty.IsVisible ? ResponsibleParty.Text : null;
                clientManager.InsertComment(comment);
                LoadComment();
                ChangeMode(Mode.View);
                ClientManager.Insertcompleted();
            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBoxSaveNew_UserConfirmed function UctlPlayerInformationSync.xaml");
            }
        }

        private void ConfirmBoxSaveReply_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
        }

        private void ConfirmBoxSaveReply_UserConfirmed()
        {
            try
            {
                CommentEntry commentEntry = new CommentEntry();
                Comment comment = lstPreview.SelectedItem as Comment;

                if (comment != null)
                {
                    commentEntry.CommentID = comment.ID;
                    commentEntry.CreatedBy = ClientManager.LogedInUser;
                    commentEntry.Comment = txtReply.Text;
                    clientManager.InsertCommentEntry(commentEntry);
                }
                LoadComment();
                ChangeMode(Mode.View);
            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBoxSaveReply_UserConfirmed function UctlPlayerInformationSync.xaml");
            }
        }

        private void ConfirmBoxDelete_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
        }

        private void ConfirmBoxDelete_UserConfirmed()
        {
            try
            {
                Comment comment = lstPreview.SelectedItem as Comment;
                CommentEntry commentEntry = lstComments.SelectedItem as CommentEntry;

                if (comment != null && commentEntry != null)
                {
                    if (commentEntry.IsOriginalComment)
                    {
                        comment.PriorityID = Convert.ToInt32(comboPriority.SelectedValue);
                        comment.DepartmentID = Convert.ToInt32(comboDepartment.SelectedValue);
                        comment.PropertyID = Convert.ToInt32(comboLocation.SelectedValue);
                        comment.PlayerID = Convert.ToInt32(ClientManager.objPlayerSearch.PlayerId);
                        comment.ExpireDate = Convert.ToDateTime(ExpirationDateEditor.Text);
                        comment.Active = false;
                        comment.UpdatedBy = ClientManager.LogedInUser;
                        comment.UpdatedDate = DateTime.Now;
                        comment.User = ClientManager.LogedInUser;
                        commentEntry.Comment = string.Empty;
                        comment.CommentType = commentEntry.CommentType;
                        comment.TypeDueDate = commentEntry.TypeDueDate;
                        comment.TypeOwner = commentEntry.TypeOwner;
                        clientManager.UpdateComment(comment, commentEntry);
                        LoadComment();
                        ClientManager.Insertcompleted();
                    }
                    else
                    {
                        commentEntry.Active = false;
                        commentEntry.Comment = string.Empty;
                        clientManager.UpdateCommentEntry(commentEntry);
                        LoadComment();
                    }

                }
                ChangeMode(Mode.View);
            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBoxDelete_UserConfirmed function UctlPlayerInformationSync.xaml");
            }
        }

        private void lstPreview_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems != null && e.AddedItems.Count > 0)
            {
                ChangeMode(Mode.View);
                ATI.Loyalty.Lite.Entity.Comment comment = (ATI.Loyalty.Lite.Entity.Comment)e.AddedItems[0];
                lstComments.ItemsSource = comment.CommentEntry;
                comboPriority.SelectedValue = comment.PriorityID;
                ExpirationDateEditor.Text = comment.ExpireDate.ToShortDateString();
                comboDepartment.SelectedValue = comment.DepartmentID;
                comboLocation.SelectedValue = comment.PropertyID;

                if (((List<CommentType>)comboCommentType.ItemsSource).Exists(x => x.ID == comment.CommentType))
                {
                    comboCommentType.SelectedValue = ((List<CommentType>)comboCommentType.ItemsSource).FirstOrDefault(x => x.ID == comment.CommentType);
                    ToggleCommentTypeAttributeVisibility(((List<CommentType>)comboCommentType.ItemsSource).FirstOrDefault(x => x.ID == comment.CommentType));
                }
                else
                    comboCommentType.SelectedIndex = 0;
                DueDateEditor.Value = comment.TypeDueDate;
                ResponsibleParty.Text = comment.TypeOwner;

                BtnEdit.IsEnabled = false;
                BtnDelete.IsEnabled = false;

                if (comment.TopPriority > 0)
                {
                    CommentAuditLog log = new CommentAuditLog
                    {
                        AuditDate = DateTime.Now,
                        CommentID = comment.ID,
                        User = ClientManager.LogedInUser,
                        ViewActionID = 1
                    };
                    clientManager.InsertCommentAuditLog(log);
                    comment.IsViewed = true;
                }

                e.Handled = true;
            }
            else
            {
                lstComments.ItemsSource = null;
                ChangeMode(Mode.View);
            }
        }

        private void lstComments_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems != null && e.AddedItems.Count > 0)
            {
                CommentEntry commentEntry = lstComments.SelectedItem as CommentEntry;
                if (commentEntry != null)
                {
                    var deleteOriginalCommentPermission = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_DELETECOMMENT");
                    if (commentEntry.IsOriginalComment && deleteOriginalCommentPermission != null)
                    {
                        BtnDelete.IsEnabled = true;
                    }

                    var deleteReplyPermission = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_DELETECOMMENTENTRY");

                    if (!commentEntry.IsOriginalComment && deleteReplyPermission != null)
                    {
                        BtnDelete.IsEnabled = true;
                    }
                }

                var editCommentPermission = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCOMMENTTEXT");
                BtnEdit.IsEnabled = editCommentPermission != null;
                e.Handled = true;
            }
            else
            {
                BtnDelete.IsEnabled = false;
                BtnEdit.IsEnabled = false;
            }
        }

        private enum Mode
        {
            View,
            Edit,
            Reply,
            Add
        }

        private void ChangeMode(Mode mode)
        {
            ResetControl();
            switch (mode)
            {
                case Mode.Edit:
                    lstPreview.IsEnabled = false;
                    stkViewButtons.IsEnabled = false;

                    lstComments.Visibility = System.Windows.Visibility.Collapsed;
                    grdReply.Visibility = System.Windows.Visibility.Visible;
                    grdCommentDetails.IsEnabled = false;

                    grdButtonMain.Visibility = System.Windows.Visibility.Collapsed;

                    grdSave.Visibility = System.Windows.Visibility.Visible;
                    BtnSaveEdit.Visibility = System.Windows.Visibility.Visible;
                    txtReply.Focus();
                    comboCommentType.IsEnabled = true;
                    DueDateEditor.IsEnabled = true;
                    ResponsibleParty.IsEnabled = true;

                    break;
                case Mode.Reply:
                    lstPreview.IsEnabled = false;
                    stkViewButtons.IsEnabled = false;

                    lstComments.Visibility = System.Windows.Visibility.Collapsed;
                    grdReply.Visibility = System.Windows.Visibility.Visible;
                    grdCommentDetails.IsEnabled = false;

                    grdButtonMain.Visibility = System.Windows.Visibility.Collapsed;

                    grdSave.Visibility = System.Windows.Visibility.Visible;
                    BtnSaveReply.Visibility = System.Windows.Visibility.Visible;
                    txtReply.Focus();
                    comboCommentType.IsEnabled = true;
                    DueDateEditor.IsEnabled = true;
                    ResponsibleParty.IsEnabled = true;
                    comboCommentType.SelectedIndex = 0;
                    DueDateEditor.Text = string.Empty;
                    ResponsibleParty.Text = string.Empty;
                    break;
                case Mode.Add:
                    lstPreview.IsEnabled = false;
                    stkViewButtons.IsEnabled = false;

                    lstComments.Visibility = System.Windows.Visibility.Collapsed;
                    grdReply.Visibility = System.Windows.Visibility.Visible;
                    grdCommentDetails.IsEnabled = true;

                    grdButtonMain.Visibility = System.Windows.Visibility.Collapsed;

                    grdSave.Visibility = System.Windows.Visibility.Visible;
                    BtnSaveNew.Visibility = System.Windows.Visibility.Visible;

                    int expirationDays = ClientManager.getDefaultCommentExpiration();
                    DateTime expirationDate = DateTime.Now.AddDays(expirationDays);

                    ExpirationDateEditor.Text = expirationDate.ToShortDateString();

                    txtReply.Focus();
                    comboCommentType.IsEnabled = true;
                    DueDateEditor.IsEnabled = true;
                    ResponsibleParty.IsEnabled = true;
                    comboCommentType.SelectedIndex = 0;
                    DueDateEditor.Text = string.Empty;
                    ResponsibleParty.Text = string.Empty;

                    break;
            }

            SetPermissions();
        }

        private void ResetControl()
        {
            lstPreview.IsEnabled = true;
            stkViewButtons.IsEnabled = true;

            lstComments.IsEnabled = true;
            lstComments.Visibility = System.Windows.Visibility.Visible;
            grdReply.Visibility = System.Windows.Visibility.Collapsed;
            grdReply.DataContext = null;
            grdCommentDetails.IsEnabled = false;
            txtReply.Text = string.Empty;

            grdButtonMain.Visibility = System.Windows.Visibility.Visible;
            BtnReply.IsEnabled = false;
            BtnDelete.IsEnabled = false;
            BtnEdit.IsEnabled = false;

            grdSave.Visibility = System.Windows.Visibility.Collapsed;
            BtnSaveEdit.Visibility = System.Windows.Visibility.Collapsed;
            BtnSaveNew.Visibility = System.Windows.Visibility.Collapsed;
            BtnSaveReply.Visibility = System.Windows.Visibility.Collapsed;

            if (lstPreview.SelectedIndex > -1) { BtnReply.IsEnabled = true; }

            if (lstComments.SelectedIndex > -1)
            {
                BtnDelete.IsEnabled = true;
                BtnEdit.IsEnabled = true;
            }
            comboCommentType.IsEnabled = false;
            DueDateEditor.IsEnabled = false;
            ResponsibleParty.IsEnabled = false;
        }

        private void SetPermissions()
        {

            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ADDCOMMENT");
            BtnAdd.IsEnabled = function != null;
            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ADDDEPARTMENTCOMMENT");
            comboDepartment.IsEnabled = function != null;
            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ADDPROPERTYCOMMENT");
            comboLocation.IsEnabled = function != null;
            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_REPLYTOCOMMENT");
            if (BtnReply.IsEnabled) { BtnReply.IsEnabled = function != null; }
            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCOMMENTFLAGS");
            if (grdCommentDetails.IsEnabled) { grdCommentDetails.IsEnabled = function != null; }
            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCOMMENTTEXT");
            if (BtnEdit.IsEnabled) BtnEdit.IsEnabled = function != null;
            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_DELETECOMMENT");
            if (BtnDelete.IsEnabled) { BtnDelete.IsEnabled = function != null; }
            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_DELETECOMMENTENTRY");
            if (BtnDelete.IsEnabled) { BtnDelete.IsEnabled = function != null; }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            ChangeMode(Mode.Add);
            txtReply.Text = string.Empty;
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            ChangeMode(Mode.Edit);
            CommentEntry commentEntry = lstComments.SelectedItem as CommentEntry;
            grdReply.DataContext = commentEntry;
            txtReply.Text = commentEntry.Comment;
            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCOMMENTFLAGS");
            if (commentEntry != null)
            {
                if (commentEntry.IsOriginalComment && function != null)
                {
                    grdCommentDetails.IsEnabled = true;
                }
            }
            comboCommentType.IsEnabled = function != null;
            DueDateEditor.IsEnabled = function != null;
            ResponsibleParty.IsEnabled = function != null;
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            ClientManager.ConfirmUpdateMessage = "delete this reply?";
            ConfirmBoxDelete.Visibility = Visibility.Visible;
        }

        private void BtnReply_Click(object sender, RoutedEventArgs e)
        {
            ChangeMode(Mode.Reply);
            txtReply.Text = string.Empty;
        }

        private void BtbCloseAll_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LogUnReadMessage();
                UIHelper.RemoveCommentComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerComment CloseButton_Click -->" + ex.Message);
            }
        }

        private void LogUnReadMessage()
        {
            var unreadComments = comments.Where(x => x.TopPriority > 0 && !x.IsViewed).ToList();
            if (unreadComments != null && unreadComments.Count > 0)
            {
                foreach (var item in unreadComments)
                {
                    CommentAuditLog log = new CommentAuditLog
                    {
                        AuditDate = DateTime.Now,
                        CommentID = item.ID,
                        User = ClientManager.LogedInUser,
                        ViewActionID = 2
                    };
                    clientManager.InsertCommentAuditLog(log);
                }
            }
        }

        private void BtnViewPriority_Click(object sender, RoutedEventArgs e)
        {
            ChangeMode(Mode.View);
            lstPreview.ItemsSource = comments.Where(x => x.TopPriority > 0).ToList();
            lstPreview.SelectedIndex = -1;
        }

        private void BtnViewAll_Click(object sender, RoutedEventArgs e)
        {
            ChangeMode(Mode.View);
            lstPreview.ItemsSource = comments;
            lstPreview.SelectedIndex = -1;
        }

        private void BtnSaveNew_Click(object sender, RoutedEventArgs e)
        {
            if (IsValid())
            {
                ClientManager.ConfirmUpdateMessage = "save this comment?";
                ConfirmBoxSaveNew.Visibility = Visibility.Visible;
            }
        }


        private bool IsValid()
        {
            if (ExpirationDateEditor.Text == string.Empty)
            {
                ClientManager.Message = "Please provide Expiration Date";
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return false;
            }

            if (Convert.ToDateTime(ExpirationDateEditor.Text) <= DateTime.Now.AddDays(-1))
            {
                ClientManager.Message = "Please verify expiration Date";
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return false;
            }

            if (txtReply.Text == string.Empty)
            {
                ClientManager.Message = "Please provide your comment.";
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return false;
            }

            if (DueDateEditor.IsVisible && DueDateEditor.Text == string.Empty)
            {
                ClientManager.Message = "Please provide Due Date";
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return false;
            }
            if (DueDateEditor.IsVisible && Convert.ToDateTime(DueDateEditor.Text) < DateTime.Now)
            {
                ClientManager.Message = "Please provide valid Due Date";
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return false;
            }
            if (ResponsibleParty.IsVisible && ResponsibleParty.Text == string.Empty)
            {
                ClientManager.Message = "Please provide Responsible Party";
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return false;
            }
            return true;
        }

        private void BtnSaveEdit_Click(object sender, RoutedEventArgs e)
        {
            if (IsValid())
            {
                Comment comment = lstPreview.SelectedItem as Comment;
                CommentEntry commentEntry = lstComments.SelectedItem as CommentEntry;
                if (comment != null && commentEntry != null)
                {
                    if (commentEntry.IsOriginalComment)
                    {
                        comment.PriorityID = Convert.ToInt32(comboPriority.SelectedValue);
                        comment.DepartmentID = Convert.ToInt32(comboDepartment.SelectedValue);
                        comment.PropertyID = Convert.ToInt32(comboLocation.SelectedValue);
                        comment.PlayerID = Convert.ToInt32(ClientManager.objPlayerSearch.PlayerId);
                        comment.ExpireDate = Convert.ToDateTime(ExpirationDateEditor.Text);
                        comment.UpdatedBy = ClientManager.LogedInUser;
                        comment.UpdatedDate = DateTime.Now;
                        comment.User = ClientManager.LogedInUser;
                        commentEntry.Comment = txtReply.Text;
                        CommentType commentType = comboCommentType.SelectedValue as CommentType;
                        comment.CommentType = commentType.ID == 0 ? (long?)null : commentType.ID;
                        comment.TypeDueDate = DueDateEditor.IsVisible ? Convert.ToDateTime(DueDateEditor.Text) : (DateTime?)null;
                        comment.TypeOwner = ResponsibleParty.IsVisible ? ResponsibleParty.Text : null;
                        clientManager.UpdateComment(comment, commentEntry);
                        LoadComment();
                    }
                    else
                    {
                        commentEntry.Comment = txtReply.Text;
                        commentEntry.UpdatedBy = ClientManager.LogedInUser;
                        clientManager.UpdateCommentEntry(commentEntry);
                        LoadComment();
                    }

                }

                ChangeMode(Mode.View);
            }
        }

        private void BtnSaveReply_Click(object sender, RoutedEventArgs e)
        {
            if (IsValid())
            {
                ClientManager.ConfirmUpdateMessage = "save this reply?";
                ConfirmBoxSaveReply.Visibility = Visibility.Visible;
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            bool isEditMode = false;
            string originalEditComment = string.Empty;
            Comment comment = lstPreview.SelectedItem as Comment;
            CommentEntry commentEntry = lstComments.SelectedItem as CommentEntry;

            if (comment != null && commentEntry != null)
            {
                isEditMode = true;
                originalEditComment = commentEntry.Comment;
            }

            if (grdReply.Visibility == System.Windows.Visibility.Visible && txtReply.Text != string.Empty)
            {
                if (!isEditMode || txtReply.Text != originalEditComment)
                {
                    ClientManager.ConfirmUpdateMessage = "discard your comment?";
                    ConfirmBox.Visibility = Visibility.Visible;
                }
                else
                {
                    ChangeMode(Mode.View);
                }
            }
            else
            {
                ChangeMode(Mode.View);
            }
        }

        private void comboCommentType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var commentType = comboCommentType.SelectedValue as CommentType;
            ToggleCommentTypeAttributeVisibility(commentType);
        }

        private void ToggleCommentTypeAttributeVisibility(CommentType commnetType)
        {
            if (commnetType.HasDueDate)
            {
                DueDateEditor.Visibility = Visibility.Visible;
                DueDateLabel.Visibility = Visibility.Visible;
            }
            else
            {
                DueDateEditor.Visibility = Visibility.Hidden;
                DueDateLabel.Visibility = Visibility.Hidden;
            }
            if (commnetType.HasOwner)
            {
                ResponsibleParty.Visibility = Visibility.Visible;
                ResponsiblePartyLabel.Visibility = Visibility.Visible;
            }
            else
            {
                ResponsibleParty.Visibility = Visibility.Hidden;
                ResponsiblePartyLabel.Visibility = Visibility.Hidden;
            }
        }
    }

    public class ConnectionViewModel : INotifyPropertyChanged
    {
        public ConnectionViewModel()
        {
            ClientManager clientManager = new ClientManager();
            List<CommentType> ctypes = new List<CommentType>();
            ctypes.AddRange(clientManager.GetCommentTypes());
            _commentTypes = new List<CommentType>();
            if (ctypes.Exists(x => x.Name.ToUpper() == "USER COMMENT"))
            {
                var userComment = ctypes.First(x => x.Name.ToUpper() == "USER COMMENT");
                _commentTypes.Add(userComment);
                ctypes.Remove(userComment);
            }
            _commentTypes.AddRange(ctypes);
        }
        private readonly List<CommentType> _commentTypes;
        private CommentType _commentType;

        public List<CommentType> CommentTypes
        {
            get { return _commentTypes; }
        }

        public CommentType CommentType
        {
            get { return _commentType; }
            set
            {
                if (_commentType == value) return;
                _commentType = value;
                OnPropertyChanged("CommentType");
            }
        }
        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        public event PropertyChangedEventHandler PropertyChanged;
    }
}

