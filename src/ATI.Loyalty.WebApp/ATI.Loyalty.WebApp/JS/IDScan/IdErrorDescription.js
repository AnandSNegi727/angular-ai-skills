

        var ID_ERR_NO_NEXT_COUNTRY = -9;
        var ID_ERR_NO_NEXT_STATE = -11;
        var ID_ERR_NO_MATCH = -4;
        var ID_TRUE = 1;



//Error Handler for Id Lib SDK - Extraction of Data from Driver's License
function IdLibErrors(value)
{
        switch(value)
		{
            case -2://If state not supported
                alert("ID_ERR_STATE_NOT_SUPORTED"); //prompt error message not supported
                break;
	        case -3: //if bad param
                alert("ID_ERR_BAD_PARAM"); //prompt error message bad param
                break;
            case -4: //if no match
                alert("ID_ERR_NO_MATCH"); //prompt error message no match
                break;
            case -5: //If error in file opening
                alert("ID_ERR_FILE_OPEN"); //prompt error message for file opening error
                break;
            case -6: //if destination file is bad
                alert("ID_BAD_DESTINATION_FILE"); //prompt error message for bad destination file
                break;
            case -7: //if feature not supported
                alert("ID_ERR_FEATURE_NOT_SUPPORTED"); //prompt error message for feature not supported
                break;
            case -8: //if country not initialized
                alert("ID_ERR_COUNTRY_NOT_INIT"); //prompt error message not initialized
                break;
		    case -9: //if no next country
                alert("ID_ERR_NO_NEXT_COUNTRY"); //prompt error message of no next country
                break;
            case -10: //if state not initialized
                alert("ID_ERR_STATE_NOT_INIT"); //prompt error message of state not initialized
                break;
            case -11: //if no next state
                alert("ID_ERR_NO_NEXT_STATE"); //prompt error message of no next state
                break;
            case -12: //if can't delete destination image
                alert("ID_ERR_CANNOT_DELETE_DESTINATION_IMAGE"); //prompt error of unable to delete destination image
                break;
            case -13: //if can't copy to destination
                alert("ID_ERR_CANNOT_COPY_TO_DESTONATION"); //prompt error of unable to copy to destination
                break;
            case -14: //if face image not found
                alert("ID_ERR_FACE_IMAGE_NOT_FOUND"); //prompt error of face image not found
                break;
            case -15: //if state not recognized
                alert("ID_ERR_STATE_NOT_RECOGNIZED"); //prompt error message of unrecognized state
                break;
            case -16: //if usa templates not found
                alert("ID_ERR_USA_TEMPLATES_NOT_FOUND"); //prompt error message of templates not found
                break;
            case -17: //if wrong template file
                alert("ID_ERR_WRONG_TEMPLATE_FILE"); //prmopt error message of wrong template file
                break;
            case -18: //if region not initialized
                alert("ID_ERR_REGION_NOT_INIT"); //prompt error message of uninitialization of region
                break;
            case -19: //if auto detect not supported
                alert("ID_ERR_AUTO_DETECT_NOT_SUPPORTED"); //prompt error message of auto detect not supported
                break;
            case -20: //if no text found
                alert("ID_ERR_COMPARE_NO_TEXT"); //prompt error message of no text found
				break;
            case -21: //if no barcode found
                alert("ID_ERR_COMPARE_NO_BARCODE"); //prompt error message of no barcode found
                break;
            case -22: //if BC Lib not found
                alert("ID_ERR_COMPARE_BC_LIB_NOT_FOUND"); //prompt error message of BC Lib not found
                break;
            case -23: //if license not matches BC Lib
                alert("ID_ERR_COMPARE_LICENSE_DONT_MATCH_BC_LIBRARY"); //prompt error mesage
                break;
			default:
		alert("IdDataLib Error: " + value);
		}
}

//Error Handler for Bar Code Scan Lib SDK
function BCErrors(value)
{
        switch(value)
		{
            case -1: //if parameter invalid
                alert("BC_ERR_BAD_PARAM"); //prompt invalid parameter message
                break;
            case 0: //if barcode not found
                alert("BC_ERR_NO_BC_FOUND"); //prompt barcode not found message
                break;
			default:
		alert("BarcodeLib Error: " + value);
		}
}

	function PassportErrors(value)
{
    switch(value)
    {
        case -132:
            alert("INVALID_INTERNAL_IMAGE");
            break;
        case -40:
            alert("PASS_ERR_BAD_PARAM");
			break;
        case -41:
            alert("PASS_ERR_CANNOT_DELETE_DESTINATION_IMAGE");
            break;
        case -42:
            alert("PASS_ERR_CANNOT_COPY_TO_DESTINATION");
			break;
        case -43:
            alert("PASS_ERR_CANNOT_DELETE_DESTINATION_IMAGE");
			break;
		default:
		alert("PassportLib Error: " + value);
    }
}