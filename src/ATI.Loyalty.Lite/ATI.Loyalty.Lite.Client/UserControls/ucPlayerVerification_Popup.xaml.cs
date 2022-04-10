using ATI.Loyalty.Common.Authentication;
using HALo.SideCar.Client.Manager;
using HALo.SideCar.Client.Utilities;
using HALo.SideCar.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace HALo.SideCar.Client.UserControls
{
    /// <summary>
    /// Interaction logic for ucPlayerVerification_Popup.xaml
    /// </summary>
    public partial class ucPlayerVerification_Popup : UserControl
    {
        private readonly ClientManager _clientManager;
        public ucPlayerVerification_Popup()
        {
            InitializeComponent();
            _clientManager = new ClientManager();
        }
        
        private void PlayerVerification_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {                
                var addresses = _clientManager.getPlayerAddress(ClientManager.objPlayerSearch.UniversalPlayerId);
                var address = addresses.FirstOrDefault(x => Convert.ToBoolean(x.Preferred));
                AddressTextBox.Text = address != null ? GetAddress(address) : string.Empty;
                long.TryParse(ClientManager.objPlayerSearch.PlayerId, out long playerId);
                var identifications = _clientManager.GetIdentification(playerId, null);
                if (identifications != null && identifications.Count > 0)
                {
                    var identification = identifications.OrderByDescending(x => x.Primary).FirstOrDefault();
                    var idNumber = EncryptionUtil.Decrypt(identification.IDNumber, ClientManager.EncryptionKey);                    
                    var idTypes = _clientManager.GetIdentificationTypeList(ClientManager.PropertyID);
                    var idType = idTypes.FirstOrDefault(x => x.IdentificationTypeID == identification.IdentificationTypeId)?.IdentificationTypeData;
                    PlayerIdTextBox.Text = $"{idType}:{idNumber}";
                }
            }
            catch(Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
            }
        }

        private void PlayerVerification_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, $"{this.GetType().Name} unloaded.");
            }
            catch(Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.EnrollmentMode = "edit";
                long.TryParse(ClientManager.objPlayerSearch.PlayerId, out long playerId);
                if (!UpdateIdVerificationStatus(playerId, true))
                    ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}: Error while verifying the ID.");
                UIHelper.RemoveComponent(this.Parent);
                UIHelper.LoadComponent(App.InnerGrid, UIHelper.EnrollPlayer);
            }
            catch(Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
            }
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                long.TryParse(ClientManager.objPlayerSearch.PlayerId, out long playerId);
                if (!UpdateIdVerificationStatus(playerId, true))
                    ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}: Error while verifying the ID.");
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
            }
        }

        private void SkipButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                long.TryParse(ClientManager.objPlayerSearch.PlayerId, out long playerId);
                if (!UpdateIdVerificationStatus(playerId, true))
                    ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}: Error while verifying the ID.");
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
            }
        }

        private bool UpdateIdVerificationStatus(long playerId, bool idVerified)
        {
            try
            {
                return _clientManager.UpdateIdVerificationStatus(idVerified, playerId);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
                return false;
            }
        }
        private string GetAddress(PlayerAddress address)
        {
            string completeAddress = string.Empty;
            
            try
            {
                string country = string.Empty;
                string state = string.Empty;
                completeAddress = address.Address1;
                string addressLine2 = string.IsNullOrEmpty(address.Address2) ? string.Empty : address.Address2;
                completeAddress = string.IsNullOrEmpty(completeAddress.Trim()) ? addressLine2 : $"{completeAddress} {address.Address2}";
                string addressLine3 = string.IsNullOrEmpty(address.Address3) ? string.Empty : address.Address3;
                completeAddress = string.IsNullOrEmpty(completeAddress.Trim()) ? addressLine3 : $"{completeAddress} {address.Address3}";
                string city = string.IsNullOrEmpty(address.City) ? string.Empty : address.City;
                completeAddress = string.IsNullOrEmpty(completeAddress.Trim()) ? city : $"{completeAddress} {city}";
                
                List<StateCodeList> states = string.IsNullOrEmpty(address.StateCode) ? new List<StateCodeList>() :_clientManager.GetStateCodeList(null, address.StateCode);
                state = states?.Count > 0 ? states[0].StateCodeDesc : string.Empty;
                completeAddress = string.IsNullOrEmpty(completeAddress.Trim()) ? state : $"{completeAddress} {state}";

                string zip = string.IsNullOrEmpty(address.ZipCode) ? string.Empty : address.ZipCode;
                completeAddress = string.IsNullOrEmpty(completeAddress.Trim()) ? zip : $"{completeAddress} {zip}";

                List<CountryCode> countries = string.IsNullOrEmpty(address.CountryCode) ? new List<CountryCode>() : _clientManager.GetCountryCodeList(null, null, address.CountryCode);
                country = countries?.Count > 0 ? countries[0].CountryName : string.Empty;
                
                completeAddress = string.IsNullOrEmpty(completeAddress.Trim()) ? country : $"{completeAddress}, {country}";
            }
            catch(Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
            }

            return completeAddress;            
        }
    }
}
