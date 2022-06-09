using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System.ComponentModel;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerGuestPreferences.xaml
    /// </summary>
    public partial class uctlPlayerGuestPreferences : UserControl
    {
        ClientManager clientManager = new ClientManager();
        delegate void LoadDataDel();
        List<Comment> comments = new List<Comment>();
        private static bool IsAdGroup = false;
        private static List<PreferenceProperty> lstAdGroupProperty = new List<PreferenceProperty>();
        private bool changePropertyByInteraction;
        private bool changeCategoryByInteraction;

        public uctlPlayerGuestPreferences()
        {
            InitializeComponent();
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerGuestPreference UserControl_Loaded -->" + ex.Message);
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlPlayerGuestPreference.xaml Unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerGuestPreference UserControl_Unloaded -->" + ex.Message);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // LogUnReadMessage();
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerGuestPreferences CloseButton_Click -->" + ex.Message);
            }
        }

        #region Preference
        public void LoadData()
        {
            try
            {
                Dispatcher.Invoke(new Action(() =>
                {
                    try
                    {
                        ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEVIEWALL");
                        ADGroupFunctions function1 = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEVIEWDEFAULTPROP");

                        if (function != null || function1 != null)
                        {

                            lstAdGroupProperty = clientManager.ADGroupUserPropertyAccess(ClientManager.adGroups);

                            List<PreferenceProperty> lstProperty = new List<PreferenceProperty>();
                            if (function != null)
                            {
                                lstProperty = clientManager.GetAllActiveProperty();
                                IsAdGroup = false;
                            }
                            else
                            {
                                lstProperty = clientManager.ADGroupUserPropertyAccess(ClientManager.adGroups);
                                IsAdGroup = true;
                            }
                            lstProperty.Insert(0, new PreferenceProperty { PropertyName = "All" });
                            
                            comboPropertyType.DisplayMemberPath = "PropertyName";
                            comboPropertyType.SelectedValuePath = "PropertyID";
                            comboPropertyType.ItemsSource = lstProperty.OrderBy(m => m.PropertyName);
                            comboPropertyType.SelectedIndex = 0;
                        }

                        function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEADDALL");
                        function1 = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEADDDEFAULT");

                        if ((function == null && function1 != null))
                        {
                            long? PropertyId = null;
                            if (Convert.ToInt64(comboPropertyType.SelectedValue) > 0)
                            {
                                PropertyId = Convert.ToInt64(comboPropertyType.SelectedValue);
                                if (lstAdGroupProperty.Where(x => x.PropertyID == Convert.ToInt64(comboPropertyType.SelectedValue)).Count() > 0)
                                    IsAdGroup = true;
                                else
                                    IsAdGroup = false;
                            }
                            else
                                IsAdGroup = false;
                        }

                        if (function != null || function1 != null)
                        {
                            if (function != null)
                                BtnAdd.IsEnabled = true;
                            else if (!IsAdGroup && function1 != null)
                            {
                                BtnAdd.IsEnabled = false;
                            }
                            else if (IsAdGroup && function1 != null)
                            {
                                BtnAdd.IsEnabled = true;
                            }
                        }


                        long? PropertyID = null;
                        if (Convert.ToInt64(comboPropertyType.SelectedValue) > 0)
                            PropertyID = Convert.ToInt64(comboPropertyType.SelectedValue);
                        //Convert.ToInt64(comboPropertyType.SelectedValue); // Condition
                        List<PreferenceCategory> Categories = clientManager.GetCategoryByPropertyID(PropertyID);
                        Categories.Insert(0, new PreferenceCategory { CategoryName = "All" });
                        //var itemCat = new PreferenceCategory { CategoryID =0, CategoryName = "All" };
                        //Categories.Add(itemCat);
                        comboCategoryType.DisplayMemberPath = "CategoryName";
                        comboCategoryType.SelectedValuePath = "CategoryID";
                        comboCategoryType.ItemsSource = Categories.OrderBy(m => m.CategoryName); 
                        comboCategoryType.SelectedIndex = 0;
                        long? CategoryID = null;
                        if (Convert.ToInt64(comboCategoryType.SelectedValue) > 0)
                            CategoryID = Convert.ToInt64(comboCategoryType.SelectedValue);
                        IsValidateAdGroup();
                        BindAllPreferences(Convert.ToInt64(ClientManager.AccountDetails.PlayerId), PropertyID, CategoryID, IsAdGroup);
                        ResetControl();

                    }
                    catch (Exception ex)
                    {
                        ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPlayerInformationSync LoadData :: " + ex.Message);
                    }

                }), null);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerGuestPreference LoadData :: " + ex.Message);
            }
        }
        void LoadComplete(IAsyncResult result)
        {
            try
            {
                App.PageLoading = false;
                this.Dispatcher.Invoke(new System.Windows.Forms.MethodInvoker(delegate()
                {
                    this.Visibility = Visibility.Visible;
                    ClientManager.IsTopPriority = false;
                }));
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerGuestPreference LoadData :: " + ex.Message);
            }
        }

        protected void BindCategory(long? PropertyID)
        {
            try
            {
                List<PreferenceCategory> Categories = clientManager.GetCategoryByPropertyID(PropertyID);
                Categories.Insert(0, new PreferenceCategory { CategoryName = "All" });
                comboCategoryType.DisplayMemberPath = "CategoryName";
                comboCategoryType.SelectedValuePath = "CategoryID";
                comboCategoryType.ItemsSource = Categories.OrderBy(m => m.CategoryName); 
                comboCategoryType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in BindCategory function UctlPlayerInformationSync.xaml -->" + ex.Message);
            }
        }

        protected void BindProperty()
        {
            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEVIEWALL");
            List<PreferenceProperty> lstProperty = new List<PreferenceProperty>();
            if (function != null)
            {
                lstProperty = clientManager.GetAllActiveProperty();
            }
            else
            {
                lstProperty = clientManager.ADGroupUserPropertyAccess(ClientManager.adGroups);
            }

            lstProperty.Insert(0, new PreferenceProperty { PropertyName = "All" });
            comboPropertyType.DisplayMemberPath = "PropertyName";
            comboPropertyType.SelectedValuePath = "PropertyID";
            comboPropertyType.ItemsSource = lstProperty;
            comboPropertyType.SelectedIndex = 0;
        }
        protected void BindAllPreferences(long PlayerID, long? PropertyID, long? CategoryID, bool ADGroups = false)
        {
            try
            {
                
                List<PreferenceEntity> preferenceEntity = new List<PreferenceEntity>();
                preferenceEntity = clientManager.GetActive(Convert.ToInt64(ClientManager.AccountDetails.PlayerId), PropertyID, CategoryID, ClientManager.adGroups, ClientManager.LogedInUser, ADGroups);
                lstPreview.ItemsSource = preferenceEntity;
                if (preferenceEntity.Count == 0)
                {
                    lstPreferences.ItemsSource = null;
                    BtnEdit.IsEnabled = false;
                    BtnReply.IsEnabled = false;
                    BtnDelete.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in BindCategory function UctlPlayerInformationSync.xaml -->" + ex.Message);
            }
        }
        #endregion

        private void comboCategoryType_DropDownClosed(object sender, EventArgs e)
        {

        }
        private void comboPropertyType_DropDownClosed(object sender, EventArgs e)
        {

        }
        private void comboPropertyType_DropDownOpened(object sender, EventArgs e)
        {
            changePropertyByInteraction = true;

        }

        /// <summary>
        /// Handles the SelectionChanged event of the comboPropertyType control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectionChangedEventArgs"/> instance containing the event data.</param>
        private void comboPropertyType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!changePropertyByInteraction)
            {
                return;
            }
            long? PropertyId = null;
            if (Convert.ToInt64(comboPropertyType.SelectedValue) >= 0)
            {
                PropertyId = Convert.ToInt64(comboPropertyType.SelectedValue);
                if (PropertyId == 0)
                    PropertyId = null;
                BindCategory(PropertyId);
                IsValidateAdGroup();
                BindAllPreferences(Convert.ToInt64(ClientManager.AccountDetails.PlayerId), PropertyId, null, IsAdGroup);

                IsValidateAdGroup();
                SetPermissions();
                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEADDALL");
                ADGroupFunctions function1 = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEADDDEFAULT");
                
                if ((function == null && function1 != null))
                {
                    long? PropertyId1 = null;
                    if (Convert.ToInt64(comboPropertyType.SelectedValue) > 0)
                    {
                        PropertyId1 = Convert.ToInt64(comboPropertyType.SelectedValue);
                        if (lstAdGroupProperty.Where(x => x.PropertyID == Convert.ToInt64(comboPropertyType.SelectedValue)).Count() > 0)
                            IsAdGroup = true;
                        else
                            IsAdGroup = false;
                    }
                    else
                        IsAdGroup = false;
                }
                if (function != null || function1 != null)
                {
                    if (function != null)
                        BtnAdd.IsEnabled = true;

                    if(function1 != null)
                    {
                        BtnAdd.IsEnabled = IsAdGroup;
                    }
                }
                lstPreferences.ItemsSource = null;
                BtnEdit.IsEnabled = false;
                BtnReply.IsEnabled = false;
                BtnDelete.IsEnabled = false;
                SaveReset();
            }
            else
            {
                IsValidateAdGroup();
                SetPermissions();
                BindAllPreferences(Convert.ToInt64(ClientManager.AccountDetails.PlayerId), null, null, IsAdGroup);
            }

        }

        private void comboCategoryType_DropDownOpened(object sender, EventArgs e)
        {
            changeCategoryByInteraction = true;
        }

        private void comboCategoryType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (changeCategoryByInteraction)
            {
                long? PropertyId = null;
                long? CategoryId = null;
                if (Convert.ToInt64(comboPropertyType.SelectedValue) > 0)
                    PropertyId = Convert.ToInt64(comboPropertyType.SelectedValue);
                if (Convert.ToInt64(comboCategoryType.SelectedValue) > 0)
                    CategoryId = Convert.ToInt64(comboCategoryType.SelectedValue);
                IsValidateAdGroup();
                BindAllPreferences(Convert.ToInt64(ClientManager.AccountDetails.PlayerId), PropertyId, CategoryId, !IsAdGroup);
                lstPreferences.ItemsSource = null;
                BtnEdit.IsEnabled = false;
                BtnReply.IsEnabled = false;
                BtnDelete.IsEnabled = false;
            }

        }

        private void lstPreview_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems != null && e.AddedItems.Count > 0)
            {
                ChangeMode(Mode.View);
                ATI.Loyalty.Lite.Entity.PreferenceEntity comment = (ATI.Loyalty.Lite.Entity.PreferenceEntity)e.AddedItems[0];
                lstPreferences.ItemsSource = comment.CurrentPreferenceDetails;
                changePropertyByInteraction = false;
                comboPropertyType.SelectedValue = comment.PropertyID;
                if (comboPropertyType.SelectedValue == null)
                    comboPropertyType.SelectedIndex = 0;
                changeCategoryByInteraction = false;
                comboCategoryType.SelectedValue = comment.PreferenceCategoryID;
                BtnEdit.IsEnabled = false;
                BtnDelete.IsEnabled = false;
                BtnReply.IsEnabled = false;
                lstPreferences.SelectedIndex = 0;
            }
            else
            {
                ChangeMode(Mode.View);
            }

        }

        private void IsValidateAdGroup()
        {
            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEVIEWALL");
            ADGroupFunctions function1 = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEVIEWDEFAULTPROP");

            if ((function == null && function1 != null))
            {
                long? PropertyId = null;
                if (Convert.ToInt64(comboPropertyType.SelectedValue) > 0)
                {
                    PropertyId = Convert.ToInt64(comboPropertyType.SelectedValue);
                    if (lstAdGroupProperty.Where(x => x.PropertyID == Convert.ToInt64(comboPropertyType.SelectedValue)).Count() > 0)
                        IsAdGroup = true;
                    else
                        IsAdGroup = false;
                }
                else
                    IsAdGroup = false;
            }
            else
                IsAdGroup = false;
        }

        private void lstPreferences_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems != null && e.AddedItems.Count > 0)
            {
                ClientManager.PrefernceEntryID = ((ATI.Loyalty.Lite.Entity.CurrentPreferenceDetails)(((object[])(e.AddedItems))[0])).PreferenceEntryID;
                ClientManager.PrefernceID = ((ATI.Loyalty.Lite.Entity.CurrentPreferenceDetails)(((object[])(e.AddedItems))[0])).PreferenceID;
                CurrentPreferenceDetails commentEntry = lstPreferences.SelectedItem as CurrentPreferenceDetails;
                IsValidateAdGroup();
                SetPermissions();
                if (commentEntry != null)
                {

                    ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEEDITALL");
                    ADGroupFunctions function1 = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEEDITDEFAULT");

                    if ((function == null && function1 != null))
                    {
                        long? PropertyId = null;
                        if (Convert.ToInt64(comboPropertyType.SelectedValue) > 0)
                        {
                            PropertyId = Convert.ToInt64(comboPropertyType.SelectedValue);
                            if (lstAdGroupProperty.Where(x => x.PropertyID == Convert.ToInt64(comboPropertyType.SelectedValue)).Count() > 0)
                                IsAdGroup = true;
                            else
                                IsAdGroup = false;
                        }
                        else
                            IsAdGroup = false;
                    }

                    if (function != null || function1 != null)
                    {
                        if (function != null)
                            BtnEdit.IsEnabled = true;
                        else if (!IsAdGroup && function1 != null)
                        {
                            BtnEdit.IsEnabled = false;
                        }
                        else if (IsAdGroup && function1 != null)
                        {
                            BtnEdit.IsEnabled = true;
                        }
                    }

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEDELETEOTHERALL");
                    function1 = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEDELETEOTHERDEFAULT");

                    if (function != null || function1 != null)
                    {
                        if (function != null)
                            BtnDelete.IsEnabled = true;
                        else if (!IsAdGroup && function1 != null)
                        {
                            BtnDelete.IsEnabled = false;
                        }
                        else if (IsAdGroup && function1 != null)
                        {
                            BtnDelete.IsEnabled = true;
                        }
                    }

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEREPLYTOALL");
                    function1 = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEREPLYTODEFAULT");

                    if ((function == null && function1 != null))
                    {
                        long? PropertyId = null;
                        if (Convert.ToInt64(comboPropertyType.SelectedValue) > 0)
                        {
                            PropertyId = Convert.ToInt64(comboPropertyType.SelectedValue);
                            if (lstAdGroupProperty.Where(x => x.PropertyID == Convert.ToInt64(comboPropertyType.SelectedValue)).Count() > 0)
                                IsAdGroup = true;
                            else
                                IsAdGroup = false;
                        }
                        else
                            IsAdGroup = false;
                    }

                    if (function != null || function1 != null)
                    {
                        if (function != null)
                            BtnReply.IsEnabled = true;
                        else if (!IsAdGroup && function1 != null)
                        {
                            BtnReply.IsEnabled = false;
                        }
                        else if (IsAdGroup && function1 != null)
                        {
                            BtnReply.IsEnabled = true;
                        }
                    }


                }

                //var editCommentPermission = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEEDITALL");
                //BtnEdit.IsEnabled = editCommentPermission != null;

                //var replyPermission = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEREPLYTOALL");
                //if (replyPermission != null)
                //    BtnReply.IsEnabled = true;
                e.Handled = true;
            }
            else
            {
                BtnDelete.IsEnabled = false;
                BtnEdit.IsEnabled = false;
                BtnReply.IsEnabled = false;
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            comboPropertyType.IsEnabled = false;
            comboCategoryType.IsEnabled = false;
            ChangeMode(Mode.Edit);
            CurrentPreferenceDetails commentEntry = lstPreferences.SelectedItem as CurrentPreferenceDetails;
            grdReply.DataContext = commentEntry;
            txtReply.Text = commentEntry.Preference;
            txtReply.Focus();
            txtReply.SelectionStart = txtReply.Text.Length;
            if (commentEntry != null)
            {
                if (commentEntry.IsOriginalPreference)
                {
                    grdCommentDetails.IsEnabled = true;
                }
            }
            //comboPropertyType.IsEnabled = function != null;
            //comboCategoryType.IsEnabled = function != null;
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            comboPropertyType.IsEnabled = false;
            comboCategoryType.IsEnabled = false;
            ClientManager.ConfirmUpdateMessage = "delete this reply?";
            ConfirmBoxDelete.Visibility = Visibility.Visible;
        }

        private void BtnReply_Click(object sender, RoutedEventArgs e)
        {
            ChangeMode(Mode.Reply);
            txtReply.Text = string.Empty;
            comboPropertyType.IsEnabled = false;
            comboCategoryType.IsEnabled = false;
        }

        private void BtbCloseAll_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerGuestPreference CloseButton_Click -->" + ex.Message);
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

        private void ConfirmBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

        }

        private void ConfirmBoxSaveNew_UserConfirmed()
        {
            try
            {
                PreferenceEntity preference = new PreferenceEntity();
                if (Convert.ToInt64(comboPropertyType.SelectedValue) > 0)
                    preference.PropertyID = Convert.ToInt64(comboPropertyType.SelectedValue);
                if (Convert.ToInt64(comboCategoryType.SelectedValue) > 0)
                    preference.PreferenceCategoryID = Convert.ToInt64(comboCategoryType.SelectedValue);
                preference.CreatedBy = ClientManager.LogedInUser;
                preference.PlayerID = Convert.ToInt64(ClientManager.AccountDetails.PlayerId);
                ChangeMode(Mode.View);
                clientManager.Create_Preference(preference, ClientManager.LogedInUser, txtReply.Text);
                lstPreferences.ItemsSource = null;
                ResetControl();
                IsValidateAdGroup();
                BindAllPreferences(Convert.ToInt64(ClientManager.AccountDetails.PlayerId), null, null, IsAdGroup);
            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBoxSaveNew_UserConfirmed function UctlPlayerInformationSync.xaml");
            }
        }

        private void ConfirmBoxSaveNew_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

        }

        private void ConfirmBoxDelete_UserConfirmed()
        {
            try
            {
                PreferenceEntity comment = lstPreview.SelectedItem as PreferenceEntity;
                CurrentPreferenceDetails PreferenceEntry = lstPreferences.SelectedItem as CurrentPreferenceDetails;
                if (PreferenceEntry != null)
                {
                    long? PropertyID = null;
                    long? CategoryID = null;
                    if (Convert.ToInt32(comboPropertyType.SelectedValue) > 0)
                        PropertyID = Convert.ToInt32(comboPropertyType.SelectedValue);
                    if (Convert.ToInt32(comboCategoryType.SelectedValue) > 0)
                        CategoryID = Convert.ToInt32(comboCategoryType.SelectedValue);

                    PreferenceEntry.PropertyID = PropertyID;
                    PreferenceEntry.Preference = txtReply.Text;
                    PreferenceEntry.PreferenceEntryID = ClientManager.PrefernceEntryID;
                    PreferenceEntry.PreferenceID = ClientManager.PrefernceID;
                    PreferenceEntry.UpdatedBy = ClientManager.LogedInUser;
                    PreferenceEntry.UpdatedDate = DateTime.Now;
                    PreferenceEntry.Edited = true;
                    PreferenceEntry.Active = false;
                    if (PreferenceEntry.IsOriginalPreference)
                    {
                        clientManager.Update_Preference(PreferenceEntry, CategoryID, true);

                    }
                    else
                    {
                        clientManager.UpdatePreferenceEntry(PreferenceEntry);
                    }
                }
                lstPreferences.ItemsSource = null;
                ResetControl();
                IsValidateAdGroup();
                BindAllPreferences(Convert.ToInt64(ClientManager.AccountDetails.PlayerId), null, null, IsAdGroup);

            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBoxDelete_UserConfirmed function UctlPlayerInformationSync.xaml");
            }
        }

        private void ConfirmBoxDelete_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

        }

        private void ConfirmBoxSaveReply_UserConfirmed()
        {
            try
            {
                CurrentPreferenceDetails preferenceEntry = lstPreferences.SelectedItem as CurrentPreferenceDetails;
                if (preferenceEntry != null)
                {
                    preferenceEntry.CreatedBy = ClientManager.LogedInUser;
                    preferenceEntry.Preference = txtReply.Text;
                    preferenceEntry.CreatedBy = ClientManager.LogedInUser;
                    preferenceEntry.User = ClientManager.LogedInUser;
                    clientManager.InsertPreferenceEntry(preferenceEntry);
                }
                lstPreferences.ItemsSource = null;
                ResetControl();
                IsValidateAdGroup();
                BindAllPreferences(Convert.ToInt64(ClientManager.AccountDetails.PlayerId), null, null, IsAdGroup);
            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBoxSaveReply_UserConfirmed function UctlPlayerInformationSync.xaml");
            }
        }

        private void ConfirmBoxSaveReply_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            ChangeMode(Mode.Add);
            txtReply.Text = string.Empty;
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
            //ResetControl();
            switch (mode)
            {
                case Mode.Edit:
                    lstPreview.IsEnabled = false;
                    stkViewButtons.IsEnabled = false;

                    lstPreferences.Visibility = System.Windows.Visibility.Collapsed;
                    grdReply.Visibility = System.Windows.Visibility.Visible;
                    grdCommentDetails.IsEnabled = false;

                    grdButtonMain.Visibility = System.Windows.Visibility.Collapsed;

                    grdSave.Visibility = System.Windows.Visibility.Visible;
                    BtnSaveEdit.Visibility = System.Windows.Visibility.Visible;
                    txtReply.Focus();
                    txtReply.SelectionStart = txtReply.Text.Length;
                    comboCategoryType.IsEnabled = false;
                    comboPropertyType.IsEnabled = false;
                    break;
                case Mode.Reply:
                    lstPreview.IsEnabled = false;
                    stkViewButtons.IsEnabled = false;

                    lstPreferences.Visibility = System.Windows.Visibility.Collapsed;
                    grdReply.Visibility = System.Windows.Visibility.Visible;
                    grdCommentDetails.IsEnabled = false;

                    grdButtonMain.Visibility = System.Windows.Visibility.Collapsed;

                    grdSave.Visibility = System.Windows.Visibility.Visible;
                    BtnSaveReply.Visibility = System.Windows.Visibility.Visible;
                    txtReply.Focus();
                    comboCategoryType.IsEnabled = false;
                    comboPropertyType.IsEnabled = false;
                    break;
                case Mode.Add:
                    lstPreview.IsEnabled = false;
                    stkViewButtons.IsEnabled = false;

                    lstPreferences.Visibility = System.Windows.Visibility.Collapsed;
                    grdReply.Visibility = System.Windows.Visibility.Visible;
                    grdCommentDetails.IsEnabled = true;

                    grdButtonMain.Visibility = System.Windows.Visibility.Collapsed;

                    grdSave.Visibility = System.Windows.Visibility.Visible;
                    BtnSaveNew.Visibility = System.Windows.Visibility.Visible;

                    txtReply.Focus();
                    comboCategoryType.IsEnabled = true;
                    comboPropertyType.IsEnabled = true;

                    break;
            }

            // SetPermissions();
        }

        private void SaveReset()
        {
            lstPreview.IsEnabled = true;
            stkViewButtons.IsEnabled = true;

            lstPreferences.IsEnabled = true;
            lstPreferences.Visibility = System.Windows.Visibility.Visible;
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

            if (lstPreferences.SelectedIndex > -1)
            {
                BtnDelete.IsEnabled = true;
                BtnEdit.IsEnabled = true;
            }
            comboCategoryType.IsEnabled = true;
            comboPropertyType.IsEnabled = true;
        }


        private void ResetControl()
        {
            comboPropertyType.SelectedIndex = 0;
            comboCategoryType.SelectedIndex = 0;
            lstPreview.IsEnabled = true;
            stkViewButtons.IsEnabled = true;

            lstPreferences.IsEnabled = true;
            lstPreferences.Visibility = System.Windows.Visibility.Visible;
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

            if (lstPreferences.SelectedIndex > -1)
            {
                BtnDelete.IsEnabled = true;
                BtnEdit.IsEnabled = true;
            }
            comboCategoryType.IsEnabled = true;
            comboPropertyType.IsEnabled = true;
        }

        private void SetPermissions()
        {
            IsValidateAdGroup();
            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEVIEWALL");
            ADGroupFunctions function1 = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEVIEWDEFAULTPROP");


            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEADDALL");
            function1 = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEADDDEFAULT");
            
            if ((function == null && function1 != null))
            {
                long? PropertyId = null;
                if (Convert.ToInt64(comboPropertyType.SelectedValue) > 0)
                {
                    PropertyId = Convert.ToInt64(comboPropertyType.SelectedValue);
                    if (lstAdGroupProperty.Where(x => x.PropertyID == Convert.ToInt64(comboPropertyType.SelectedValue)).Count() > 0)
                        IsAdGroup = true;
                    else
                        IsAdGroup = false;
                }
                else
                    IsAdGroup = false;
            }

            if (function != null || function1 != null)
            {
                if (function != null)
                    BtnAdd.IsEnabled = true;
                else if (!IsAdGroup && function1 != null)
                {
                    BtnAdd.IsEnabled = false;
                }
                else if (IsAdGroup && function1 != null)
                {
                    BtnAdd.IsEnabled = true;
                }
            }
            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEEDITALL");
            function1 = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEEDITDEFAULT");

            if ((function == null && function1 != null))
            {
                long? PropertyId = null;
                if (Convert.ToInt64(comboPropertyType.SelectedValue) > 0)
                {
                    PropertyId = Convert.ToInt64(comboPropertyType.SelectedValue);
                    if (lstAdGroupProperty.Where(x => x.PropertyID == Convert.ToInt64(comboPropertyType.SelectedValue)).Count() > 0)
                        IsAdGroup = true;
                    else
                        IsAdGroup = false;
                }
                else
                    IsAdGroup = false;
            }

            if (function != null || function1 != null)
            {
                if (function != null)
                    BtnEdit.IsEnabled = true;
                else if (!IsAdGroup && function1 != null)
                {
                    BtnEdit.IsEnabled = false;
                }
                else if (IsAdGroup && function1 != null)
                {
                    BtnEdit.IsEnabled = true;
                }
            }

            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEDELETEOTHERALL");
            function1 = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEDELETEOTHERDEFAULT");

            if ((function == null && function1 != null))
            {
                long? PropertyId = null;
                if (Convert.ToInt64(comboPropertyType.SelectedValue) > 0)
                {
                    PropertyId = Convert.ToInt64(comboPropertyType.SelectedValue);
                    if (lstAdGroupProperty.Where(x => x.PropertyID == Convert.ToInt64(comboPropertyType.SelectedValue)).Count() > 0)
                        IsAdGroup = true;
                    else
                        IsAdGroup = false;
                }
                else
                    IsAdGroup = false;
            }

            if (function != null || function1 != null)
            {
                if (function != null)
                    BtnDelete.IsEnabled = true;
                else if (!IsAdGroup && function1 != null)
                {
                    BtnDelete.IsEnabled = false;
                }
                else if (IsAdGroup && function1 != null)
                {
                    BtnDelete.IsEnabled = true;
                }
            }

            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEREPLYTOALL");
            function1 = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PREFERENCEREPLYTODEFAULT");

            if ((function == null && function1 != null))
            {
                long? PropertyId = null;
                if (Convert.ToInt64(comboPropertyType.SelectedValue) > 0)
                {
                    PropertyId = Convert.ToInt64(comboPropertyType.SelectedValue);
                    if (lstAdGroupProperty.Where(x => x.PropertyID == Convert.ToInt64(comboPropertyType.SelectedValue)).Count() > 0)
                        IsAdGroup = true;
                    else
                        IsAdGroup = false;
                }
                else
                    IsAdGroup = false;
            }

            if (function != null || function1 != null)
            {
                if (function != null)
                    BtnReply.IsEnabled = true;
                else if (!IsAdGroup && function1 != null)
                {
                    BtnReply.IsEnabled = false;
                }
                else if (IsAdGroup && function1 != null)
                {
                    BtnReply.IsEnabled = true;
                }
            }

        }

        private void BtnSaveNew_Click(object sender, RoutedEventArgs e)
        {
            if (IsValid())
            {
                ClientManager.ConfirmUpdateMessage = "save this preference?";
                ConfirmBoxSaveNew.Visibility = Visibility.Visible;
            }
        }

        private bool IsValid()
        {
            if (txtReply.Text == string.Empty)
            {
                ClientManager.Message = "Please provide your preference.";
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return false;
            }

            return true;
        }

        private void BtnSaveEdit_Click(object sender, RoutedEventArgs e)
        {
            if (IsValid())
            {
                CurrentPreferenceDetails PreferenceEntry = lstPreferences.SelectedItem as CurrentPreferenceDetails;
                if (PreferenceEntry != null)
                {
                    long? PropertyID = null;
                    long? CategoryID = null;
                    if (Convert.ToInt32(comboPropertyType.SelectedValue) > 0)
                        PropertyID = Convert.ToInt32(comboPropertyType.SelectedValue);
                    if (Convert.ToInt32(comboCategoryType.SelectedValue) > 0)
                        CategoryID = Convert.ToInt32(comboCategoryType.SelectedValue);

                    PreferenceEntry.PropertyID = PropertyID;
                    PreferenceEntry.Preference = txtReply.Text;
                    PreferenceEntry.PreferenceEntryID = ClientManager.PrefernceEntryID;
                    PreferenceEntry.PreferenceID = ClientManager.PrefernceID;
                    PreferenceEntry.UpdatedBy = ClientManager.LogedInUser;
                    PreferenceEntry.UpdatedDate = DateTime.Now;
                    PreferenceEntry.Edited = true;
                    PreferenceEntry.Active = true;
                    if (PreferenceEntry.IsOriginalPreference)
                    {
                        clientManager.Update_Preference(PreferenceEntry, CategoryID, true);

                    }
                    else
                    {
                        clientManager.UpdatePreferenceEntry(PreferenceEntry);
                    }
                }

                lstPreferences.ItemsSource = null;
                ResetControl();
                IsValidateAdGroup();
                BindAllPreferences(Convert.ToInt64(ClientManager.AccountDetails.PlayerId), null, null, IsAdGroup);
                BtnReply.IsEnabled = false;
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
            lstPreferences.ItemsSource = null;
            ResetControl();
            IsValidateAdGroup();
            BindAllPreferences(Convert.ToInt64(ClientManager.AccountDetails.PlayerId), null, null, IsAdGroup);

        }

        private void ConfirmBoxCancel_UserConfirmed()
        {
            ResetControl();
            IsValidateAdGroup();
            BindAllPreferences(Convert.ToInt64(ClientManager.AccountDetails.PlayerId), null, null, IsAdGroup);

        }





    }
}
