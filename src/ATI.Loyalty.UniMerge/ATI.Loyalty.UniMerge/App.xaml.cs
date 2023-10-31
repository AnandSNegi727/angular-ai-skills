using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Windows;
using UniMerge.Entities;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using System.ServiceModel;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using ATI.Loyalty.Common.Shared;

namespace UniMerge
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    /// <seealso cref="System.Windows.Application" />
    public partial class App : Application
    {
        /// <summary>
        /// The unimerge
        /// </summary>
        private const string UNIMERGE = "UniMerge";
        /// <summary>
        /// The successfull
        /// </summary>
        private const string SUCCESSFUL = "Successful";
        /// <summary>
        /// Gets or sets the current user identifier.
        /// </summary>
        /// <value>
        /// The current user identifier.
        /// </value>
        public static string CurrentUserId { get; set; }
        /// <summary>
        /// Gets or sets the current domain.
        /// </summary>
        /// <value>
        /// The current domain.
        /// </value>
        public static string CurrentDomain { get; set; }
        /// <summary>
        /// Gets or sets the ad group list.
        /// </summary>
        /// <value>
        /// The ad group list.
        /// </value>
        public static string AdGroupList { get; set; }
        /// <summary>
        /// Gets or sets the user default property identifier.
        /// </summary>
        /// <value>
        /// The user default property identifier.
        /// </value>
        public static long UserDefaultPropId { get; set; }
        /// <summary>
        /// Gets or sets the victim player identifier.
        /// </summary>
        /// <value>
        /// The victim player identifier.
        /// </value>
        public static long victimPlayerId { get; set; }
        /// <summary>
        /// Gets or sets the survivor player identifier.
        /// </summary>
        /// <value>
        /// The survivor player identifier.
        /// </value>
        public static long survivorPlayerId { get; set; }
        /// <summary>
        /// Gets or sets the universal property identifier.
        /// </summary>
        /// <value>
        /// The universal property identifier.
        /// </value>
        public static long universalPropertyId { get; set; }
        /// <summary>
        /// Gets or sets the configuration values.
        /// </summary>
        /// <value>
        /// The configuration values.
        /// </value>
        public static ConfigInfo ConfigValues { get; set; }
        /// <summary>
        /// Gets or sets the single merge.
        /// </summary>
        /// <value>
        /// The single merge.
        /// </value>
        public static UniMerge.Entities.SingleMergeDetail SingleMerge { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is back.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is back; otherwise, <c>false</c>.
        /// </value>
        public static bool IsBack { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance can merge dap player.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance can merge dap player; otherwise, <c>false</c>.
        /// </value>
        public static bool CanMergeDAPPlayer { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance can merge credit limited player.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance can merge credit limited player; otherwise, <c>false</c>.
        /// </value>
        public static bool CanMergeCreditLimitedPlayer { get; set; }
        /// <summary>
        /// Gets or sets the maximum manual retry count.
        /// </summary>
        /// <value>
        /// The maximum manual retry count.
        /// </value>
        public static long MaximumManualRetryCount { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance can merge mass operation.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance can merge mass operation; otherwise, <c>false</c>.
        /// </value>
        public static bool CanMergeMassOperation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance can merge view all operations.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance can merge view all operations; otherwise, <c>false</c>.
        /// </value>
        public static bool CanMergeViewAllOperations { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance can merge inquiry.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance can merge inquiry; otherwise, <c>false</c>.
        /// </value>
        public static bool CanMergeInquiry { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is failed merge.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is failed merge; otherwise, <c>false</c>.
        /// </value>
        public static bool IsFailedMerge{ get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is mass merge.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is mass merge; otherwise, <c>false</c>.
        /// </value>
        public static bool IsMassMerge { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance can unmerge.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance can unmerge; otherwise, <c>false</c>.
        /// </value>
        public static bool CanUnmerge { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is restrict transaction.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is restrict transaction; otherwise, <c>false</c>.
        /// </value>
        public static bool IsRestrictTransaction { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is unmerge transaction.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is unmerge transaction; otherwise, <c>false</c>.
        /// </value>
        public static bool IsUnmergeTransaction { get; set; }

        public static bool IsWalletMergeAllowed { get; set; }

        public static string IpAddress { get; set; }
        private void Application_Exit(object sender, ExitEventArgs e)
        {
            try
            {
                ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>("IUniMergeService");
                IUniMergeWebService _serviceClient = factory.CreateChannel();
                if (!string.IsNullOrEmpty(App.CurrentUserId))
                    _serviceClient.OverrideLogLoginResult(App.CurrentUserId, UNIMERGE, SUCCESSFUL, App.UserDefaultPropId, App.IpAddress, true);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error occured during Application Exit. Erro --> {ex.ToString()}");
            }
        }
    }
}
