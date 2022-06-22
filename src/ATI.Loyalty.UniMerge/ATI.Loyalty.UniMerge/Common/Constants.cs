namespace QuickMerge.Common
{
    public static class Constants
    {
        #region Database String
        public const string HaLoCoreDb = "HALoCoreDB";
        #endregion

        #region Button Text
        public const string BtnTextVerifyId = "Verify ID's";
        public const string BtnTextRunInquiry = "Run Inquiry";
        public const string BtnTextRetry = "Retry";
        public const string BtnTextMerge = "Merge";
        public const string BtnTextRetryPropertyMerge = "Retry Property Merge";
        public const string BtnTextUniverseMerge = "Universe Merge";
        public const string BtnTextRetryUniverseMerge = "Retry Universe Merge";
        public const string BtnTextDone = "Done";
        public const string BtnTextSendReport = "Send Report";
        public const string BtnTextOk = "OK";
        #endregion

        #region User Control
        public const string UcSingleMergeStep1 = "Controls/SingleMerge/uctlSingleMerge_Step1.xaml";
        public const string UcSingleMergeStep2 = "Controls/SingleMerge/uctlSingleMerge_Step2.xaml";
        public const string UcSingleMergeStep3 = "Controls/SingleMerge/uctlSingleMerge_Step3.xaml";
        public const string UcSingleMergeStep4 = "Controls/SingleMerge/uctlSingleMerge_Step4.xaml";
        public const string UcHome = "Controls/uctlHome.xaml";
        public const string UC_BULK_MERGE = "Controls/uctlBulkMerge.xaml";
        public const string UcLogin = "Controls/uctlLoginPanel.xaml";
        public const string UcContactAdmin = "Controls/uctlContactAdmin.xaml";
        public const string UcConfirmationBox = "Controls/uctlConfirmationBox.xaml";
        public const string UcPushingPlayerAccounts = "Controls/uctlPushingPlayerAccounts.xaml";
        public const string MergeHistorySession = "Controls/uctlMergeHistorySession.xaml";
        public const string MergeActionDetail = "Controls/uctlMergeActionDetail.xaml";
        public const string UC_UNMERGE = "Controls/UnMerge/uctlUnmerge.xaml";
        public const string UC_PASTUNMERGEDETAILS = "Controls/UnMerge/uctlUmergeDetails.xaml";
        public const string UcUnmergeProperty = "Controls/UnMerge/uctlUnmergeProperty.xaml";
        public const string UcUnmergeStatus = "Controls/UnMerge/uctlUnmergeProgress.xaml";

        #endregion

        #region Messages
        public const string MsgUniversalMergeOnly = "Universal Merge Completed.";
        public const string MsgUniversalUnMergeOnly = "Universal UnMerge Completed.";
        public const string InvalidLogin = "Invalid login. Please try again.";
        public const string VictimSurvivorIdentical = "Victim account and Survivor account are identical.\nPlease choose two different accounts.";
        public const string UniversalMergeRunning = "Universal Merge Running.";
        public const string UniversalUnMergeRunning = "Universal UnMerge Running.";
        #endregion

        #region Binding Name
        public const string IUniMergeService = "IUniMergeService"; 
        #endregion

        #region These constants can be safely removed, once we discontinue the uctlSingleMergeSteps.xaml from application
        public const string ButtonCancelText = "Cancel";
        public const string Step0Message = "Specify Player Records";
        public const string Step1Message = "Player Records Selected";
        public const string Step2Message = "Player ID's Verified in Oasis Loyalty";
        public const string Step3Message = "Merge Inquiry";
        public const string Step4Message = "Merge Successful";
        public const string MergeInquiryErrorText = "Merge Inquiry: Failed";
        public const string MergeInquirySuccessText = "Merge Inquiry: Success";
        public const string MergeSuccessText = "Success";
        public const string MergeErrorText = "Failed";
        public const string DownloadBulkMergeSampleFile = "Unimerge";
        public const string SampleFileName = "SampleFiles";
        #endregion
    }
}
