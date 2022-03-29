namespace OfferUploadUtility.Common
{
    public static class Constants
    {
        #region Database String
        public const string HaLoCoreDb = "HALoCoreDB";
        #endregion

        #region User Control
        public const string UcUpdateType = "Controls/uctlUpdateType.xaml";
        public const string UcFileUpload = "Controls/uctlFileUpload.xaml";
        public const string UclVerify = "Controls/uctlVerify.xaml";
        public const string UcRecordUpload = "Controls/uctlRecordUpload.xaml";
        public const string UcUpdatePlayerData = "Controls/uctlUpdatePlayerData.xaml";
        public const string UcBulkUploadFinished = "Controls/uctlBulkUploadFinished.xaml";

        public const string UcHome = "Controls/uctlHome.xaml";
        public const string UcLogin = "Controls/uctlLoginPanel.xaml";
        public const string UcViewError = "Controls/uctlViewError.xaml";
        public const string UcViewUploadError = "Controls/uctlViewUploadError.xaml";
        public const string UcContactAdmin = "Controls/uctlContactAdmin.xaml";
        #endregion

        #region Text Strings
        public const string InvalidLogin = "Invalid Username or Password";
        public const string InvalidPassword = "Invalid Password";
        public const string UserNameMissing = "Please enter Username";
        public const string PasswordMissing = "Please enter Password";
        public const string DomainMissing = "Please select Domain";
        public const string SelectUpdateType = "Please select any Update Type to continue";
        public const string SelectBatchId = "Please select any batch id to continue";
        public const string SelectFile = "Please select File to upload";
        public const string AccessDenied = "The process cannot access the file because it is being used by another process.";
        public const string SelectAnotherFile = "Please select another file, {0} has been used previously";
        public const string PasswordRequired = "Please enter passowrd to begin upload process";
        public const string RunIdGenerationFailure = "Error while creating Batch Id, try again later.";

        public const string CampaignUploadErrorGeneric = "Error occured at line {0} - Unknown reason";
        public const string CampaignUploadError = "Error occured at line {0} - {1}";

        public const string SegmentUploadErrorGeneric = "Error occured at line {0} - Unknown reason";
        public const string SegmentUploadError = "Error occured at line {0} - {1}";

        public const string OfferUploadErrorGeneric = "Error occured at line {0} - Unknown reason";
        public const string OfferUploadError = "Error occured at line {0} - {1}";

        public const string OfferBlackOutUploadErrorGeneric = "Error occured at line {0} - Unknown reason";
        public const string OfferBlackOutUploadError = "Error occured at line {0} - {1}";

        public const string BcoPackageUploadErrorGeneric = "Error occured at line {0} - Unknown reason";
        public const string BcoPackageUploadError = "Error occured at line {0} - {1}";

        public const string PlayerUploadErrorGeneric = "Error occured at line {0} - Unknown reason";
        public const string PlayerUploadError = "Error occured at line {0} - {1}";

        public const string SegmentToOfferUploadErrorGeneric = "Error occured at line {0} - Unknown reason";
        public const string SegmentToOfferUploadError = "Error occured at line {0} - {1}";

        public const string PlayerBarcodeUploadErrorGeneric = "Error occured at line {0} - Unknown reason";
        public const string PlayerBarcodeUploadError = "Error occured at line {0} - {1}";
        public const string PermissionError = "User does not have permissions to use this function";
        public const string PlayerUploadFile = "PlayerUpload";
        public const string OfferUploadFile = "OfferUpload";
        public const string XLSXEXTENSION = ".xlsx";
        public const string SampleFileName = "SampleFiles";
        #endregion

        #region SheetNames
        public const string UpdateTypesCampaigns = "Campaigns";
        public const string UpdateTypesSegments = "Segments";
        public const string UpdateTypesOffers = "Offers";
        public const string UpdateTypesOfferBlackOut = "Offer Excluded Time Period";
        public const string UpdateTypesBcoPackage = "BCO Package";
        public const string UpdateTypesPlayers = "Players";
        public const string UpdateTypesSegmentToOffer = "Segment to Offer";
        public const string UpdateTypesPlayerBarcode = "Player Barcode";
        public const string UpdateTypesPlayerUpload = "Player Upload";
        #endregion
    }

    public static class SheetName
    {
        public const string Campaign = "Campaign";
        public const string Segment = "Segment";
        public const string Offer = "Offer";
        public const string OfferBlackOut = "Offer Excluded Time Period";
        public const string BcoPackage = "BCO Package";
        public const string Player = "Player";
        public const string SegmentToOffer = "Segment to Offer";
        public const string PlayerBarcode = "Player Barcode";
        public const string PlayerUpload = "Player Upload";        
    }

    public enum UpdateTypes
    {
        None=0,
        OfferUpload=1,
        PlayerUpload=2
    }
}
