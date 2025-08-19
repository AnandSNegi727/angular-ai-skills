using System.ComponentModel.Design.Serialization;

namespace GiftPointsRedemptionClient.Common
{
    /// <summary>
    /// Application Setting Constants
    /// </summary>
    public static class Constants
    {
        #region Database String
        #region Seeded Bucket

        public const string SeededBucket_TierPoints = "Tier Points";
        public const string SeededBucket_UniversalPoints = "Universal Promo";

        #endregion
        #endregion
    }

    /// <summary>
    /// Application Messages Constants
    /// </summary>
    public static class MessageConstants
    {
        #region System Messages
        public const string MsgSwipeCard = "PLEASE SWIPE YOUR PLAYER CARD.";
        public const string MsgInputPin = "PLEASE INPUT YOUR 4 DIGIT PIN.";
        public const string MsgReEnterPlayerId = "PLEASE RE-ENTER YOUR PLAYER ID.";
        public const string MsgEnterPlayerId = "PLEASE ENTER YOUR PLAYER ID.";
        public const string MsgPinNotVerified = "PLAYER ID AND PIN COULD NOT BE VALIDATED. PLEASE TRY AGAIN";
        public const string MsgPlayerNotQualified = "THIS PLAYER ID IS NOT ASSOCIATED WITH AN ACTIVE EVENT";
        public const string MsgPlayerLogOn = "PLEASE SWIPE PLAYER CARD AND ENTER PIN TO BEGIN";       
        public const string PrizeNotFound = "PRIZE NOT FOUND.";
        public const string MsgPrizeNotAssociatedWithEvent = "This prize is not associated with an Award event for the player.";
        public const string MsgDiscardScannedItem = "Are you sure you want to discard your currently scanned item?\r\r";
        public const string MsgDiscardCurrentManualItem = "Are you sure you want to discard your currently selected item?\r\r";
        public const string MsgItemInShoppingCart =
            "You have items in the shopping cart.\r\rClick LOG OUT to discard your items and log out,\r\rclick “Clear Shopping Cart” to discard your shopping cart items,\r\rClick Check Out to purchase your items now.\r\r\r";
        public const string MsgPleaseSelectaDropshipAddress = "Please select a drop ship address for the items with active, “Ship?” button, before checking out.\r\r";
        public const string MsgRemoveItemFromCart = "Are you sure you want to remove this item from the shopping cart? \r\r";
        public const string MsgDiscardChanges = "Are you sure you want to abandon your changes? \r\r";
        public const string MsgDropShipThisItem = "Are you sure you want to drop ship this item to this address? \r\r";
        public const string MsgRemoveTheDropShipAddress = "Are you sure you want to remove the drop ship address and remove the request to drop ship this item?\r\r";
        public const string MsgReadyToCheckOut = "Are you sure you want to purchase these {0} items totaling {1}?";
        public const string MsgYouAreExcluded = "YOU ARE NOT RECOGNIZED, PLEASE CONTACT SERVICE DESK.\r\r";
        public const string MsgMaxAdjustment = "{0}, You need {1} more {2} to redeem.";
        public const string MsgForInactivePlayer = "Function not allowed due to account status.";
        public const string MsgPlayerNotFound = "Player not found.";

        public const string MsgRunOutOfItems = "SORRY, BUT WE HAVE RUN OUT OF ONE OR MORE OF YOUR ITEMS.\r\rPLEASE CLICK RETURN TO SHOPPING CART TO VIEW THE QUANTITIES WHICH HAVE BEEN REDUCED.\r\r";
        public const string MsgInsufficientBalance = "SORRY, BUT YOUR INVENTORY CASH BALANCE HAS CHANGED AND IS NO LONGER SUFFICIENT TO COMPLETE YOUR PURCHASE.\r\rPLEASE CLICK BELOW TO RETURN TO THE SHOPPING CART.\r\r";
        public const string MsgSuccessFullPurchase = "Your purchase has been completed!\r\r";
        public const string MsgUnSuccessFullPurchase = "Your purchase has not been completed!\r\rPlease try again.\r\r";
        public const string MsgInValidCheckInQty = "Quantity has reduced to zero for some of items. Please review your shopping cart.\r\r";
        public const string MsGInputQuantity = "PLEASE INPUT QUANTITY.";
        public const string MsgInputItemNumber = "PLEASE INPUT ITEM NUMBER.";
        public const string MsgScanItem = "PLEASE SCAN ITEM NUMBER.";
        public const string MsgException = "THERE IS SOME PROBLEM IN APPLICATION. PLEASE CONTACT SYSTEM ADMINISTRATOR.\r\r";

        public const string MsgDropShipAddress= "DROP SHIP ADDRESS: Click 'SAVE' to use the address, or update the address and click 'SAVE' to update it.";
        public const string MsgEnterAddress = "ENTER DROP SHIP ADDRESS";
        public const string MsgUseKeyBoard = "PRESS F12 TO USE KEYBOARD";
        public const string MsgMaximumLimtExceed =
            "YOU HAD ALREADY USED THE MAXIMUM REDEMPTION LIMIT.";

        public const string MsgDontHaveEnoughBalance =
            "YOU DON'T HAVE ENOUGH BALANCE TO PURCHASE THIS ITEM.";

        public const string MsgErrPlayerNotFound = "PLAYER ID \"{0}\" NOT FOUND.";
        public const string MsgErrPinNotMatch = "PIN NOT MATCHED OF PLAYER ID \"{0}\".";
        public const string MsgErrPlayerPinLocked = "PIN IS LOCKED FOR PLAYER.";
        public const string MsgErrPlayerExcluded = "PLAYER ID \"{0}\" IS EXCLUDED.";
        public const string MsgErrPlayerLogin = "PLAYER ID \"{0}\" LOGIN SUCCESSFULLY.";
        public const string MsgErrPlayerLogout = "PLAYER ID \"{0}\" LOGOUT SUCCESSFULLY.";
        public const string MsgErrPlayerWithInActiveItem = "PLAYER ID \"{0}\" DON'T HAVE ANY ACTIVE ITEM.";
        public const string MsgErrPlayerInsufficientBalance = "PLAYER ID \"{0}\" HAS INSUFFICIENT BALANCE.";
        public const string MsgErrItemCheckOut = "PLAYER ID \"{0}\" HAS SUCCESSFULLY REDEEMED \"{1}\" PRIZE(S).";
        public const string MsgErrItemCheckOutFailed = "PLAYER ID \"{0}\" PURCHASED UNSUCCESSFULLY \"{1}\" PRIZE(S).";
        public const string MsgErrSearchItem = "PLAYER ID \"{0}\" SEARCHED PRIZE \"{1}\"({2}).";
        public const string MsgErrSearchItemNotFound = "PLAYER ID \"{0}\" SEARCHED PRIZE {1} NOT FOUND.";
        public const string MsgErrItemAdded = "PLAYER ID \"{0}\" ADDED PRIZE \"{1}\"({2}) SUCCESSFULLY.";
        public const string MsgErrSearchItemNotAssociated = "PLAYER ID \"{0}\" SEARCHED PRIZE \"{1}\" NOT ASSOCIATED WITH EVENT.";
        public const string MsgErrSearchItemMaxRedeemed = "PLAYER ID \"{0}\" SEARCHED PRIZE \"{1}\" MAXIMUM LIMT EXCEED.";
        public const string MsgErrDeleteItem = "PLAYER ID \"{0}\" REMOVED PRIZE \"{1}\"({2}).";
        public const string MsgErrDeleteAddress = "PLAYER ID \"{0}\" DELETED ADDRESS \"{1}\"({2}).";
        public const string MsgErrUpdateAddress = "PLAYER ID \"{0}\" UPDATED ADDRESS \"{1}\"({2})  FOR PRIZE \"{3}\"({4}) AND USED.";
        public const string MsgErrAddedAddress = "PLAYER ID \"{0}\" ADDED ADDRESS \"{1}\"({2}) FOR PRIZE \"{3}\"({4}) AND USED.";
        public const string MsgErrPlayerInsufficientInventory = "PLAYER ID \"{0}\" HAS INSUFFICIENT INVENTORY.";
        public const string MsgErrItemPrint = "PLAYER ID \"{0}\" HAS SUCCESSFULLY PRINT \"{1}\" PRIZE(S).";
        public const string MsgItemAdded = "PRIZE ADDED SUCCESSFULLY.";
        #endregion

        #region Header Messages
        public const string HeaderMsgScanBarCode = "PLEASE SCAN BAR CODES";
        public const string HeaderMsgReadyToCheckOut = "READY TO CHECK OUT";
        public const string HeaderMsgConfirmDelete = "CONFIRM DELETE";
        public const string HeaderMsgEnterDropShipAddress = "ENTER DROP SHIP ADDRESS";
        public const string HeaderMsgVerifyDropShipAddress = "VERIFY OR UPDATE DROP SHIP ADDRESS";
        public const string HeaderMsgBalanceHasChanged = "BALANCE HAS CHANGED";
        public const string HeaderMsgInventoryProblem = "PROBLEM WITH INVENTORY";
        public const string HeaderMsgSuccess = "SUCCESS";
        public const string HeaderMsgFailed = "FAILED";
        public const string HeaderMsgShopingCart = "CLICK ITEM TO EDIT OR CHECK OUT";
        public const string HeaderMsgException = "ERROR OCCURED";
        public const string HeaderMsgSelectAddresss = "SELECT DROP SHIP ADDRESS";
        public const string HeaderMsgPrint = "PRINT SLIP?";
        #endregion

        #region Button Text
        public const string BtnYes = "Yes";
        public const string BtnNo = "No";
        public const string BtnScanMoreItem = "SCAN MORE\rITEMS";
        public const string BtnReturntoShoppingCart = "RETURN TO\rSHOPPING CART";
        public const string BtnCheckOut = "CHECK OUT";
        public const string BtnLogOut = "LOG OUT";
        public const string BtnClearCart = "CLEAR \rSHOPPING CART";
        public const string BtnOk = "OK";
        public const string BtnPrintReceipt = "PRINT RECEIPT";

        #endregion

        #region Daily Redemption Limit Messages
        public const string MAX_TRANS_REDEMPTION_LIMIT_REACHED = "Max Single Transaction Redemption Limit reached";
        public const string MIN_TRANS_REDEMPTION_LIMIT_NOT_MET = "Min Single Transaction Redemption Limit Not Met";
        public const string MAX_DAILY_REDEMPTION_LIMIT_REACHED = "Max Daily Redemption Limit reached";
        #endregion

    }

    /// <summary>
    /// Usercontrol Redirect String Constants
    /// </summary>
    public static class ControlConstants
    {
        #region User Control
        public const string UcScanItem = "Controls/uctlScanItem.xaml";
        public const string UcSelectItemManually = "Controls/uctlSelectItemManually.xaml";
        public const string UcShoppingCart = "Controls/uctlShoppingCart.xaml";
        public const string UcCartMessage = "Controls/uctlCartMessage.xaml";
        public const string UcHome = "Controls/uctlHome.xaml";
        public const string UcDeleteAddress = "Controls/uctlDeleteAddress.xaml";
        public const string UcShippingAddress = "Controls/uctlShippingAddress.xaml";
        public const string UcDropShipAddress = "Controls/uctlSelectDropAddress.xaml";
        public const string UcPrint = "Controls/uctlPrintPreview.xaml";
        #endregion
    }
}
