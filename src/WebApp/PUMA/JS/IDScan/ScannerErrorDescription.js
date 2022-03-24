
//Error Handler for Scanner Lib SDK Errors
function ScannerErrors(value)

{
    switch(value)

    {
        case 1:
 
                alert("Scanner Connected");
    
            break;
   
             case -1:

                alert("SLIB_ERR_INVALID_SCANNER");
            
                break;

             case -10:
 
                alert("SLIB_ERR_FILE_IO_ERROR");
    
            break;

             case -11:
    
            alert("SLIB_ERR_PRINTER_PORT_USED");

                break;
       
             case -12:
                           
                alert("SLIB_ERR_OUT_OF_MEMORY");
    
            break;

            //case -13:

           //   alert("SLIB_ALREADY_INITIALIZED");

           //   break;
     
        case -14:

                alert("SLIB_ERR_DRIVER_NOT_FOUND");
    
            break;
     
        case -15:
    
            alert("SLIB_ERR_SCANNER_BUSY");
    
            break;
        
             case -16:
        
                alert("SLIB_ERR_IMAGE_CONVERSION");
    
            break;
     
        case -17:
    
            alert("SLIB_UNLOAD_FAILED_BAD_PARENT");
    
            break;

             case -18:

                alert("SLIB_NOT_INITILIZED");
    
            break;

             case -19:

                alert("SLIB_LIBRARY_ALREADY_USED_BY_OTHER_APP");

                break;

             case -2:
    
            alert("SLIB_ERR_BAD_WIDTH_PARAM OR SLIB_ERR_SCANNER_GENERAL_FAIL");
    
            break;
  
             case -20:
    
            alert("LICENSE KEY EXPIRED OR SLIB_CONFLICT_WITH_INOUTSCAN_PARAM ");
    
            break;
       
             case -200:

                alert("GENERAL_ERR_PLUG_NOT_FOUND");
    
            break;
     
        case -201:
    
            alert("ERR_SCANNER_ALREADY_IN_USE");

                break;
 
             case -202:

                alert("SLIB_ERR_SCANNER_ALREADY_IN_USE");
    
            break;
     
        case -205:
    
            alert("SLIB_ERR_NO_NEXT_VALUE");
    
            break;

             case -21:
    
            alert("LICENSE INVALID OR SLIB_CONFLICT_WITH_SCAN_SIZE_PARAM ");
    
            break;

             case -22:

                alert("LICENSE KEY DOES NOT MATCH LIBRARY OR SLIB_NO_SUPPORT_MULTIPLE_DEVICES");
 
                break;

             case -23:
    
            alert("SLIB_ERR_CAM_ALREADY_ASSIGNED");
 
                break;

             case -24:
     
                alert("SLIB_ERR_NO_FREE_CAM_FOUND");
    
            break;
 
             case -25:
    
            alert("SLIB_ERR_CAM_NOT_FOUND");
    
            break;
     
        case -26:
    
            alert("SLIB_ERR_CAM_NOT_ASSIGNED_TO_THIS_APP");
 
                break;
     
        case -27:
    
            alert("SLIB_ERR_IP_SCAN_VERSION_TOO_OLD");
    
            break;
     
        case -28:
    
            alert("SLIB_ERR_ASYNC_SCANS_IN_QUEUE");

                break;
   
             case -3:
 
                alert("SLIB_ERR_BAD_HEIGHT_PARAM OR SLIB_ERR_CANCELED_BY_USER");

                break;
 
             case -4:

                alert("SLIB_ERR_SCANNER_NOT_FOUND");
    
            break;

             case -5:
               
                alert("SLIB_ERR_HARDWARE_ERROR");
 
               break;

             case -6:
 
                alert("SLIB_ERR_PAPER_FED_ERROR");

                break;

             case -7:

                alert("SLIB_ERR_SCAN_ABORT");

                break;
    
             case -8:
 
                alert("SLIB_ERR_NO_PAPER");

                break;
     
        case -9:

                alert("SLIB_ERR_PAPER_JAM");

                break;
		default:
		alert("Slib Error: " + value);

     }

}



//Error Handler for Image Lib SDK Errors
function ImageErrors(value)
{
         switch(value)
       {
            case -100: //if error opening image file
                alert("IMG_ERR_FILE_OPEN"); //prompt error message opening a file
                break;
            case -101: //if angle_0 is invalid
                alert("IMG_ERR_BAD_ANGLE_0"); //prompt error message for invalid angle
                break;
            case -102: //if angle_1 is invalid
                alert("IMG_ERR_BAD_ANGLE_1");//prompt error message for invalid angle
                break;
            case -103: //if destination is invalid
                alert("IMG_ERR_BAD_DESTINATION"); //prompt error message for invalid destination
                break;
            case -104: //if error saving to file
                alert("IMG_ERR_FILE_SAVE_TO_FILE"); //prompt error message for error saving to file
                break;
            case -105: //if error saving to clipboard
                alert("IMG_ERR_FILE_SAVE_TO_CLIPBOARD"); //prompt error saving to clipboard
                break;
            case -106: //if error opening first file
                alert("IMG_ERR_FILE_OPEN_FIRST"); //prompt error opening first file
                break;
            case -107: //if error opening second file
                alert("IMG_ERR_FILE_OPEN_SECOND"); //prompt error opening second file
                break;
            case -108: //if error comb type
                alert("IMG_ERR_COMB_TYPE"); //prompt error message
                break;
            case -130: //if color is bad/invalid
                alert("IMG_ERR_BAD_COLOR"); //prompt bad color
                break;
            case -131: //if dpi setting is invalid
                alert("IMG_ERR_BAD_DPI"); //prompt bad setting of dpi
                break;
            case -132: //if internal image is invalid
                alert("INVALID_INTERNAL_IMAGE"); //prompt error message for invalid image
                break;
			default:
		alert("ImageLib Error: " + value);
      }
}

//Error Handler for Activation of Twain Scanner on Machine
function ActivationErrors(value)
{
        switch (value)
       {
            case -1: //if activation key is invalid
                alert("Invalid Activation Key");//prompt error message
                break;
            case -2: //can't find network card
                alert("Cannot find network card");//prompt error message
                break;
            case -3: //activation key already used on another PC
                alert("Activation failed. Activation key already used on another PC");//prompt error message
		break;
            case -4: //comm. error
                alert("Communication error, unable to reach to the Activation server. Check firewall settings");//prompt error message
                break;		
            case -5: //can't create activation
                alert("Cannot create activation"); //prompt error message
                break;
            case -11: //activation failed
                alert("Activation Failed"); //prompt error message
                break;
            case -12: //activation failed
                alert("Activation Failed"); //prompt error message
                break;
			default:
		alert("Activation Error: " + value);
        }
}
