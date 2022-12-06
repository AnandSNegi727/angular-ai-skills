using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Lite.Client.BusinessLogics;
using ATI.Loyalty.Lite.Client.Interfaces;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.MessageHelper;
using ATI.Loyalty.Lite.Client.ViewModel;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using static System.Windows.Visibility;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerSearchShortcut.xaml
    /// </summary>
    public partial class uctlPlayerSearchShortcut : UserControl
    {
        #region Private Variables
        private bool _readComplete = false;
        private bool _track2ReadStarted = false;
        private PlayerSearchShortcutVM _viewModel = null;
        private string _universalPlayerId = string.Empty;
        private ClientManager _clientManager = null;

        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="uctlPlayerSearchShortcut"/> class.
        /// </summary>
        public uctlPlayerSearchShortcut()
        {
            InitializeComponent();

            _viewModel = new PlayerSearchShortcutVM();
            this.DataContext = _viewModel;
            _clientManager = new ClientManager();

        }
        #endregion

        #region Events
        /// <summary>
        /// Handles the OnClick event of the CloseButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void CloseButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in uctlPlayerSearchShortcut CloseButton_OnClick -->" + ex.ToString());
            }
        }

        /// <summary>
        /// Handles the Loaded event of the uctlPlayerSearchShortcut control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void uctlPlayerSearchShortcut_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                this.txtCardId.Focus();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in uctlPlayerSearchShortcut uctlPlayerSearchShortcut_Loaded -->" + ex.ToString());
            }
        }

        /// <summary>
        /// Handles the Unloaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _viewModel.PlayerFound = true;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in uctlPlayerSearchShortcut UserControl_Unloaded -->" + ex.ToString());
            }
        }

        /// <summary>
        /// Handles the TextChanged event of the txtPlayerId control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="TextChangedEventArgs"/> instance containing the event data.</param>
        private void txtPlayerId_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtPlayerId.Text))
            {
                ResetReadStatus();
                return;
            }

            lblSwipeAgain.Visibility = Collapsed;

            if ((txtPlayerId.Text.Length > 0 && txtPlayerId.Text[txtPlayerId.Text.Length - 1] == ';') || _track2ReadStarted)
            {
                _track2ReadStarted = true;
                if (txtPlayerId.Text.Length > 0 && txtPlayerId.Text[txtPlayerId.Text.Length - 1] == '?')
                {
                    _readComplete = true;
                }
            }

            try
            {
                if (_readComplete || _viewModel.ReadComplete)
                {
                    UC_PL_Player player = _clientManager.GetUniversalIdFromMagneticCardSwipeNumber(Convert.ToString(txtPlayerId.Text));
                    if (!string.IsNullOrEmpty(player.UniversalPlayerID) && ValidatePlayerId(player.UniversalPlayerID))
                    {
                        _viewModel.PlayerFound = true;
                        Messenger.CardSwiped(player.UniversalPlayerID);
                        this.Visibility = Visibility.Collapsed;
                        ResetReadStatus();
                    }
                    else if (string.IsNullOrEmpty(player.UniversalPlayerID) && player.IsCardSwipe)
                    {
                        txtPlayerId.Text = txtCardId.Password = string.Empty;
                        lblSwipeAgain.Text = GlobalConstants.Invalid_CardSwipe_Error_Msg;
                        lblSwipeAgain.Visibility = Visible;
                    }
                    else if (string.IsNullOrEmpty(player.UniversalPlayerID) && !player.IsCardSwipe)
                    {
                        txtPlayerId.Text = txtCardId.Password = string.Empty;
                        lblSwipeAgain.Text = GlobalConstants.PlayerNotFound + '.';

                    }
                    else
                    {
                        txtPlayerId.Text = txtCardId.Password = string.Empty;
                        lblSwipeAgain.Visibility = Visible;
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in uctlPlayerSearchShortcut txtPlayerId_TextChanged -->" + ex.ToString());
                ResetReadStatus();
            }
        }

        /// <summary>
        /// Handles the PasswordChanged event of the txtCardId control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void txtCardId_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtCardId.Password))
            {
                ResetReadStatus();
                return;
            }

            lblSwipeAgain.Visibility = Collapsed;

            if ((txtCardId.Password.Length > 0 && txtCardId.Password[txtCardId.Password.Length - 1] == ';') || _track2ReadStarted)
            {
                _track2ReadStarted = true;
                if (txtCardId.Password.Length > 0 && txtCardId.Password[txtCardId.Password.Length - 1] == '?')
                {
                    _readComplete = true;
                }
            }

            try
            {
                if (_readComplete || _viewModel.ReadComplete)
                {
                    UC_PL_Player player = _clientManager.GetUniversalIdFromMagneticCardSwipeNumber(Convert.ToString(txtCardId.Password));
                    _universalPlayerId = player.UniversalPlayerID;

                    if (string.IsNullOrEmpty(player.UniversalPlayerID) && player.IsCardSwipe)
                    {
                        txtPlayerId.Text = txtCardId.Password = string.Empty;
                        lblSwipeAgain.Text = GlobalConstants.Invalid_CardSwipe_Error_Msg;
                        lblSwipeAgain.Visibility = Visible;
                    }
                    else if (string.IsNullOrEmpty(player.UniversalPlayerID) && !player.IsCardSwipe)
                    {
                        txtPlayerId.Text = txtCardId.Password = string.Empty;
                        lblSwipeAgain.Text = GlobalConstants.PlayerNotFound + '.';
                        lblSwipeAgain.Visibility = Visible;


                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in uctlPlayerSearchShortcut txtPlayerId_TextChanged -->" + ex.ToString());
                ResetReadStatus();
            }
        }

        /// <summary>
        /// Validates the player identifier.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        private bool ValidatePlayerId(string universalPlayerId)
        {
            bool playerFound = false;
            IPlayerBusiness business = new PlayerBusiness(new ClientManagerWrapper());
            List<PlayerSearch> players = business.SearchPlayer(new PlayerInfo() { UniversalPlayerId = universalPlayerId });

            playerFound = players != null && players.Count > 0;

            return playerFound;
        }

        /// <summary>
        /// Resets the read status.
        /// </summary>
        private void ResetReadStatus()
        {
            _readComplete = false;
            _track2ReadStarted = false;
            _viewModel.ReadComplete = false;
        }

        /// <summary>
        /// Handles the KeyDown event of the PlayerSearch control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="KeyEventArgs"/> instance containing the event data.</param>
        private void PlayerSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !string.IsNullOrEmpty(_universalPlayerId))
            {
                e.Handled = true;

                if (!string.IsNullOrEmpty(_universalPlayerId) && ValidatePlayerId(_universalPlayerId))
                {
                    _viewModel.PlayerFound = true;
                    this.Visibility = Visibility.Collapsed;
                    Messenger.CardSwiped(_universalPlayerId);
                    ResetReadStatus();
                }
                else
                {
                    txtPlayerId.Text = txtCardId.Password = string.Empty;
                    lblSwipeAgain.Visibility = Visible;
                }
                _universalPlayerId = string.Empty;
            }
        }
        #endregion
    }
}
