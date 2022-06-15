using System;

namespace ATI.Loyalty.Lite.Client.MessageHelper
{
    /// <summary>
    /// Helper class to send message between different forms. 
    /// Can be extended as per the Programmers Use case.
    /// </summary>
    public static class Messenger
    {
        /// <summary>
        /// Occurs when [card swiped].
        /// </summary>
        public static event Action<string> OnCardSwiped;

        /// <summary>
        /// Called when [card swiped].
        /// </summary>
        /// <param name="msg">The MSG.</param>
        public static void CardSwiped(string msg) => OnCardSwiped?.Invoke(msg);
    }
}
