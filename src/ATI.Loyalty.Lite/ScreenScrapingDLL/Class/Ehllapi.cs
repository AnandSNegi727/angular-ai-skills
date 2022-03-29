using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Diagnostics;

namespace HALo.PersonalCommunications
{
    public class Ehllapi
    {
        //Ehllapi function number:
        private const UInt32 HA_CONNECT_PS = 1;         // Connect Presentation Space
        private const UInt32 HA_DISCONNECT_PS = 2;      // Disconnect Presentation Space 
        private const UInt32 HA_SENDKEY = 3;            // Sendkey 
        private const UInt32 HA_WAIT = 4;               // Wait 
        private const UInt32 HA_COPY_PS = 5;            // Copy Presentation Space  
        private const UInt32 HA_SEARCH_PS = 6;          // Search Presentation Space  
        private const UInt32 HA_QUERY_CURSOR_LOC = 7;   // Query Cursor Location 
        private const UInt32 HA_COPY_PS_TO_STR = 8;     // Copy Presentation Space to String 
        private const UInt32 HA_SET_SESSION_PARMS = 9;  // Set Session Parameters 
        private const UInt32 HA_QUERY_SESSIONS = 10;    // Query Sessions 
        private const UInt32 HA_RESERVE = 11;           // Reserve 
        private const UInt32 HA_RELEASE = 12;           // Release 
        private const UInt32 HA_COPY_OIA = 13;          // Copy OIA 
        private const UInt32 HA_QUERY_FIELD_ATTR = 14;  // Query Field Attribute 
        private const UInt32 HA_COPY_STR_TO_PS = 15;    // Copy String to Presentation Space 
        private const UInt32 HA_STORAGE_MGR = 17;       // Storage Manager
        private const UInt32 HA_PAUSE = 18;             // Pause 
        private const UInt32 HA_QUERY_SYSTEM = 20;      // Query System
        private const UInt32 HA_RESET_SYSTEM = 21;      // Reset System
        private const UInt32 HA_QUERY_SESSION_STATUS = 22; // Query Session Status 
        private const UInt32 HA_START_HOST_NOTIFY = 23; // Start Host Notification 
        private const UInt32 HA_QUERY_HOST_UPDATE = 24; // Query Host Update
        private const UInt32 HA_STOP_HOST_NOTIFY = 25;  // Stop Host
        private const UInt32 HA_SEARCH_FIELD = 30;      // Search Field
        private const UInt32 HA_FIND_FIELD_POS = 31;    // Find Field Position 
        private const UInt32 HA_FIND_FIELD_LEN = 32;    // Find Field Length
        private const UInt32 HA_COPY_STR_TO_FIELD = 33; // Copy String to Field
        private const UInt32 HA_COPY_FIELD_TO_STR = 34; // Copy Field to String
        private const UInt32 HA_SET_CURSOR = 40;        // Set Cursor
        private const UInt32 HA_START_CLOSE_INTERCEPT = 41; // Start Close Intercept
        private const UInt32 HA_QUERY_CLOSE_INTERCEPT = 42; // Query Close Intercept
        private const UInt32 HA_STOP_CLOSE_INTERCEPT = 43;  // Stop Close Intercept
        private const UInt32 HA_START_KEY_INTERCEPT = 50;   // Start Keystroke Intercept 
        private const UInt32 HA_GET_KEY = 51;           // Get Key 
        private const UInt32 HA_POST_INTERCEPT_STATUS = 52; // Post Intercept Status 
        private const UInt32 HA_STOP_KEY_INTERCEPT = 53; // Stop Keystroke Intercept 
        private const UInt32 HA_LOCK_PS = 60;           // Lock Presentation Space API 
        private const UInt32 HA_LOCK_PMSVC = 61;        // Lock Window Services API 
        private const UInt32 HA_SEND_FILE = 90;         // Send File 
        private const UInt32 HA_RECEIVE_FILE = 91;          // Receive file
        private const UInt32 HA_CONVERT_POS_ROW_COL = 99;   // Convert Position or Convert RowCol 
        private const UInt32 HA_CONNECT_PM_SRVCS = 101;     // Connect Window Services 
        private const UInt32 HA_DISCONNECT_PM_SRVCS = 102;  // Disconnect Window Service 
        private const UInt32 HA_QUERY_WINDOW_COORDS = 103;  // Query Window Coordinates 
        private const UInt32 HA_PM_WINDOW_STATUS = 104;     // PM Window Status
        private const UInt32 HA_CHANGE_SWITCH_NAME = 105;   // Change Switch List LT Name 
        private const UInt32 HA_CHANGE_WINDOW_NAME = 106;   // Change PS Window Name 
        private const UInt32 HA_START_PLAYING_MACRO = 110;  // Start playing macro
        private const UInt32 HA_START_STRUCTURED_FLD = 120; // Connect for Structured Fields 
        private const UInt32 HA_STOP_STRUCTURED_FLD = 121;  // Disconnect from Structured Fields 
        private const UInt32 HA_QUERY_BUFFER_SIZE = 122;    // Query Communications Buffer Size 
        private const UInt32 HA_ALLOCATE_COMMO_BUFF = 123;  // Allocate Communications Buffer 
        private const UInt32 HA_FREE_COMMO_BUFF = 124;      // Free Communications Buffer 
        private const UInt32 HA_GET_ASYNC_COMPLETION = 125; // Get Request Completion 
        private const UInt32 HA_READ_STRUCTURED_FLD = 126;  // Read Structured Fields 
        private const UInt32 HA_WRITE_STRUCTURED_FLD = 127; // Write Structured Fields 

        //Ehllapi return value:
        private const UInt32 HARC_SUCCESS = 0;              // Good return code
        private const UInt32 HARC99_INVALID_INP = 0;        // Incorrect input
        private const UInt32 HARC_INVALID_PS = 1;           // Invalid PSID
        private const UInt32 HARC_BAD_PARM = 2;             // Bad parameter
        private const UInt32 HARC_BUSY = 4;                 // PS is busy return
        private const UInt32 HARC_LOCKED = 5;               // PS is LocKed
        private const UInt32 HARC_TRUNCATION = 6;           // Truncation
        private const UInt32 HARC_INVALID_PS_POS = 7;       // Invalid PS
        private const UInt32 HARC_NO_PRIOR_START = 8;       // No prior start
        private const UInt32 HARC_SYSTEM_ERROR = 9;         // A system error
        private const UInt32 HARC_UNSUPPORTED = 10;         // The function is not supported 
        private const UInt32 HARC_UNAVAILABLE = 11;         // Resource unavailable 
        private const UInt32 HARC_SESSION_STOPPED = 12;     // Session is stopped 
        private const UInt32 HARC_BAD_MNEMONIC = 20;        // Illegal mnemonic
        private const UInt32 HARC_OIA_UPDATE = 21;          // A OIA update
        private const UInt32 HARC_PS_UPDATE = 22;           // A PS update
        private const UInt32 HARC_PS_AND_OIA_UPDATE = 23;   // A PS and OIA update
        private const UInt32 HARC_STR_NOT_FOUND_UNFM_PS = 24; // String not found
        private const UInt32 HARC_NO_KEYS_AVAIL = 25;       // No keys available
        private const UInt32 HARC_HOST_UPDATE = 26;         // A HOST update
        private const UInt32 HARC_FIELD_LEN_ZERO = 28;      // Field length = 0
        private const UInt32 HARC_QUEUE_OVERFLOW = 31;      // Keystroke queue
        private const UInt32 HARC_ANOTHER_CONNECTION = 32;  // Successful
        private const UInt32 HARC_INBOUND_CANCELLED = 34;   // Inbound structured
        private const UInt32 HARC_OUTBOUND_CANCELLED = 35;  // Outbound structured
        private const UInt32 HARC_CONTACT_LOST = 36;        // Contact with the
        private const UInt32 HARC_INBOUND_DISABLED = 37;    // Host structured field
        private const UInt32 HARC_FUNCTION_INCOMPLETE = 38; // Requested Asynchronous
        private const UInt32 HARC_DDM_ALREADY_EXISTS = 39;  // Request for DDM
        private const UInt32 HARC_ASYNC_REQUESTS_OUT = 40;  // Disconnect successful
        private const UInt32 HARC_MEMORY_IN_USE = 41;       // Memory cannot be freed
        private const UInt32 HARC_NO_MATCH = 42;            // No pending
        private const UInt32 HARC_OPTION_INVALID = 43;      // Option requested is
        private const UInt32 HARC99_INVALID_PS = 9998;      // An invalid PSID
        private const UInt32 HARC99_INVALID_CONV_OPT = 9999; // Invalid convert

        [DllImport("PCSHLL32.dll")]
        public static extern UInt32 hllapi(out UInt32 Func, StringBuilder Data, out UInt32 Length, out UInt32 RetC);

        private const uint SCREEN_WIDTH = 80;
        private const uint SCREEN_HEIGHT = 24;
        private const string ERR_NO_WS_PROFILE = "The .INI file is not found or the .WS file is not specified.";
        private const string ERR_HOST_NOT_CONNECTED = "No connection to the host.";
        private string sessionId = "";
        private bool connected = false;
        private Process proc;

        public uint HostRow
        {
            get
            {
                uint i = this.GetCursorPosition();

                return (i / SCREEN_WIDTH) + 1;
            }
        }

        public uint HostCol
        {
            get
            {
                uint i = this.GetCursorPosition();

                return i % SCREEN_WIDTH;
            }
        }

        public bool Connected
        {
            get
            {
                return connected;
            }
        }

        public uint ConnectHost(string exePath, string strSessionId)
        {
            /*####################################################
             * Purpose: to connect to the host presentation space.
             * 
             * Parameters:
             * (1) exePath (string) = the path to the APPL.INI file. Typically exePath = Application.StartupPath
             * The INI file must contain a section 5250_EMULATOR and a key WS_PROFILE.
             * Example:
             * [5250_EMULATOR]
             * WS_PROFILE=C:\\APPL\\LU255A.WS
             * 
             * Return: uint
             * - 0 if success
             * - other integer number if error encountered
             *####################################################*/
            //

            uint attempt = 0;
            uint ret = 1;
            bool hideWindow = false; //set to true if you want to hide the emulator window

            if (this.connected)
                return 0; //if already connected, then return

            ProfileString ps = new ProfileString(exePath + "\\APPL.INI");
            string wsFileName = ps.IniReadValue("5250_EMULATOR", "WS_PROFILE");

            if (wsFileName == "")
            {
                throw new Exception(ERR_NO_WS_PROFILE);
            }
            else
            {
                do
                {
                    if (!string.IsNullOrEmpty(strSessionId))
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            StringBuilder Data = new StringBuilder(4);
                            Data.Append(strSessionId);
                            UInt32 rc = 0;
                            UInt32 f = HA_CONNECT_PS;
                            UInt32 l = 4;
                            ret = hllapi(out f, Data, out l, out rc);

                            //if connection is success, the exit the loop
                            if (ret == HARC_SUCCESS)
                            {
                                this.sessionId = strSessionId;
                                this.connected = true;
                                break;
                            }
                            else
                                System.Threading.Thread.Sleep(100); //give 0.1 second wait time to wait the respomse from the emulator
                        }
                    }

                    //try to connect to the iSeries session
                    //using a session ID A..K (trying until Z may be too long)
                    if (ret != HARC_SUCCESS)
                    {
                        for (char a = 'A'; a <= 'K'; a++)
                        {
                            //try 3 times for each letter  
                            try
                            {
                                for (int i = 0; i < 3; i++)
                                {
                                    StringBuilder Data = new StringBuilder(4);
                                    Data.Append(a.ToString());
                                    UInt32 rc = 0;
                                    UInt32 f = HA_CONNECT_PS;
                                    UInt32 l = 4;
                                    ret = hllapi(out f, Data, out l, out rc);

                                    //if connection is success, the exit the loop
                                    if (ret == HARC_SUCCESS)
                                    {
                                        this.sessionId = a.ToString();
                                        this.connected = true;
                                        break;
                                    }
                                    else
                                        System.Threading.Thread.Sleep(100); //give 0.1 second wait time to wait the respomse from the emulator
                                }
                                if (ret == HARC_SUCCESS)
                                    break;
                            }
                            catch (Exception ex)
                            {
                                throw ex; //pass the error to the caller
                            }
                        }
                    }

                    if (ret != HARC_SUCCESS)
                    //if all letters fail, the emulator may not be running
                    //let's open the emulator, then try to connect again
                    {
                        try
                        {
                            proc = new System.Diagnostics.Process();
                            proc.EnableRaisingEvents = false;
                            proc.StartInfo.FileName = "PCSWS"; //ensure the IBM Personal communication is installed on the computer
                            proc.StartInfo.Arguments = "/Q /I " + (hideWindow == true ? "/H " : "") + wsFileName;
                            proc.Start();
                            System.Threading.Thread.Sleep(30000); //wait for 30 seconds after the emulator is ready
                            attempt++; //let's try again to connect the session

                        }
                        catch (Exception ex)
                        {
                            throw ex; //pass the error to the caller
                        }
                    }
                    //if the connection fails, even after the emulator is opened, then report an error
                } while (ret != HARC_SUCCESS && attempt < 1);
            }

            switch (ret)
            {
                //0 The Connect Presentation Space function was successful; the host presentation space is unlocked and ready for input. 
                case 1:
                    throw new Exception("An incorrect host presentation space ID was specified. The specified session either does not exist or is a logical printer session. This return code could also mean that the API Setting for DDE/EHLLAPI is not set on.");
                case 4:
                    throw new Exception("Successful connection was achieved, but the host presentation space is busy.");
                case 5:
                    throw new Exception("Successful connection was achieved, but the host presentation space is locked (input inhibited).");
                case 9:
                    throw new Exception("A system error was encountered.");
                case 11:
                    throw new Exception("This resource is unavailable. The host presentation space is already being used by another system function.");
            }

            return ret;
        }

        public void DisconnectHost()
        {
            /*####################################################
             * Purpose: to disconnect from the host presentation space.
             * 
             * Parameters: None
             * 
             * Return: uint
             * - 0 if success
             * - other integer number if error encountered
             *####################################################*/
            uint ret = 0;

            if (this.sessionId != "" && connected)
            {
                try
                {
                    StringBuilder Data = new StringBuilder(4);
                    Data.Append(this.sessionId);
                    UInt32 rc = 0;
                    UInt32 f = HA_DISCONNECT_PS;
                    UInt32 l = 4;
                    ret = hllapi(out f, Data, out l, out rc);

                    //close the emulator if it is opened from this program
                    try
                    {
                        if (proc != null)
                        {
                            proc.CloseMainWindow();
                            proc.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex; //pass the error to the caller
                    }

                }
                catch (Exception ex)
                {
                    throw ex; //pass the error to the caller
                }
            }
            this.sessionId = "";
            this.connected = false;

            switch (ret)
            {
                //0 The Disconnect Presentation Space function was successful.
                case 1:
                    throw new Exception("Your program was not currently connected to the host presentation space.");
                case 9:
                    throw new Exception("A system error was encountered.");
            }
        }

        public uint getScreenWidth()
        {
            return SCREEN_WIDTH;
        }

        public uint getScreenHeight()
        {
            return SCREEN_HEIGHT;
        }

        public string ReadText(uint rowPos, uint colPos, uint textLen)
        {
            /*####################################################
             * Purpose: to read a text from the current position of the cursor in the host presentation space.
             * 
             * Parameters:
             * (1) rowPos (uint) = the row (from the top edge, starting from 1) 
             * (2) colPos (uint) = the column (from the left edge, starting from 1) 
             * (3) textLen (uint) = the length of the text to be read 
             * 
             * Return: string
             * The text if read is successfull
             *####################################################*/
            string txt = "";
            uint ret = 1;
            try
            {
                StringBuilder Data = new StringBuilder(3000);
                UInt32 rc = (UInt32)((rowPos - 1) * SCREEN_WIDTH + colPos);

                UInt32 f = HA_COPY_PS_TO_STR;
                UInt32 l = (UInt32)textLen;
                ret = hllapi(out f, Data, out l, out rc);
                txt = Data.ToString().Substring(0, (int)textLen);
            }
            catch (Exception ex)
            {
                throw ex; //pass the error to the caller
            }

            switch (ret)
            {
                //0 The host presentation space contents were copied to the application program. The target presentation space was active, and the keyboard was unlocked. 
                case 1:
                    throw new Exception("Your program is not connected to a host session.");
                case 2:
                    throw new Exception("An error was made in specifying string length, or the sum of (Length - 1) + PS position is greater than the size of the connected host presentation space.");
                case 4:
                    throw new Exception("The host presentation space contents were copied. The host presentation space was waiting for host response.");
                case 5:
                    throw new Exception("The host presentation space was copied. The keyboard was locked.");
                case 7:
                    throw new Exception("The host presentation space position is not valid.");
                case 9:
                    throw new Exception("A system error was encountered.");
            }

            return txt;
        }

        public void SendKeys(string cmd)
        {
            /*####################################################
             * Purpose: to send key strokes to the current position of the cursor in the host presentation space.
             * 
             * Parameters:
             * (1) cmd (string) = the keys or text 
             * 
             * Return: None
             *####################################################*/
            uint ret = 1;
            try
            {
                StringBuilder Data = new StringBuilder(cmd.Length);
                Data.Append(cmd);
                UInt32 rc = 0;
                UInt32 f = HA_SENDKEY;
                UInt32 l = (UInt32)cmd.Length;
                ret = hllapi(out f, Data, out l, out rc);
            }
            catch (Exception ex)
            {
                throw ex; //pass the error to the caller
            }

            switch (ret)
            {
                //0 The keystrokes were sent; status is normal. 
                case 1:
                    throw new Exception("Your program is not connected to a host session.");
                case 2:
                    throw new Exception("Parameter error or zero length for copy.");
                case 4:
                    throw new Exception("The host session was busy; all of the keystrokes could not be sent.");
                case 5:
                    throw new Exception("The target presentation space is protected or inhibited, or incorrect data was sent to the target presentation space (such as a field attribute byte).");
                case 6:
                    throw new Exception("The copy was completed, but the data was truncated.");
                case 7:
                    throw new Exception("The host presentation space position is not valid.");
                case 9:
                    throw new Exception("A system error was encountered.");
            }
        }

        public void WaitHost()
        {
            /*####################################################
             * Purpose: to wait the response from the host after sending a command or requesting
             * 
             * Parameters: None
             *  
             * Return: None
             *####################################################*/
            uint ret = 1;
            try
            {
                StringBuilder Data = new StringBuilder(0);
                UInt32 rc = 0;
                UInt32 f = HA_WAIT;
                UInt32 l = 0;
                ret = hllapi(out f, Data, out l, out rc);
            }
            catch (Exception ex)
            {
                throw ex; //pass the error to the caller
            }

            switch (ret)
            {
                //0  The keyboard is unlocked and ready for input. 
                case 1:
                    throw new Exception("Your program is not currently connected to a host session.");
                case 4:
                    throw new Exception("Timeout while still in XCLOCK (X []) or XSYSTEM.");
                case 5:
                    throw new Exception("The keyboard is locked.");
                case 9:
                    throw new Exception("A system error was encountered.");
            }
        }

        private uint GetCursorPosition()
        {
            /*####################################################
             * Purpose: to get the current position of the cursor in the host presentation space.
             * This is a private function, not exposed to public
             * To retrieve the cursor location, use HostRow and HostCol members instead.
             * 
             * Parameters: None
             * 
             * Return: uint
             * The location of the cursor if this call is success
             *####################################################*/
            uint ret = 1;
            UInt32 l;
            try
            {
                StringBuilder Data = new StringBuilder(0);
                UInt32 rc = 0;
                UInt32 f = HA_QUERY_CURSOR_LOC;
                l = 0; //return position
                ret = hllapi(out f, Data, out l, out rc);
            }
            catch (Exception ex)
            {
                throw ex; //pass the error to the caller
            }

            switch (ret)
            {
                //0   The Query Cursor Location function was successful.
                case 1:
                    throw new Exception("Your program is not currently connected to a host session.");
                case 9:
                    throw new Exception("A system error was encountered.");
            }
            return l;
        }

        public void SetCursorPosition(uint newRow, uint newCol)
        {
            /*####################################################
             * Purpose: to set the new position of the cursor in the host presentation space.
             * 
             * Parameters: 
             * (1) newRow (uint) = the new row position
             * (2) newCol (uint) = the new column position
             * 
             * Return: None
             *####################################################*/
            uint p = (newRow - 1) * SCREEN_WIDTH + newCol;
            uint ret = 1;
            try
            {
                StringBuilder Data = new StringBuilder(0);
                UInt32 rc = (UInt32)p;
                UInt32 f = HA_SET_CURSOR;
                UInt32 l = 0;
                ret = hllapi(out f, Data, out l, out rc);
            }
            catch (Exception ex)
            {
                throw ex; //pass the error to the caller
            }

            switch (ret)
            {
                //0   Cursor was successfully located at the specified position.
                case 1:
                    throw new Exception("Your program is not currently connected to a host session.");
                case 4:
                    throw new Exception("The session is busy.");
                case 7:
                    throw new Exception("A cursor location less than 1 or greater than the size of the connected host presentation space was specified.");
                case 9:
                    throw new Exception("A system error occurred.");
            }
        }
    }


    public class ProfileString
    {
        private string iniPath = "";

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        static extern uint GetPrivateProfileString(
           string lpAppName,
           string lpKeyName,
           string lpDefault,
           StringBuilder lpReturnedString,
           uint nSize,
           string lpFileName);

        public ProfileString(string path)
        {
            this.iniPath = path;
        }

        public string IniReadValue(string Section, string Key)
        {
            StringBuilder temp = new StringBuilder(255);
            uint i = GetPrivateProfileString(Section, Key, "", temp,
                                            255, this.iniPath);
            return temp.ToString();

        }
    }
}
