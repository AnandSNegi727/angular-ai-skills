
//Error Handler for Medical Card Scan Lib
function MedErrors(value)
{
        switch(value)
		{
            case -1: //if medical card's file not found
                alert("MED_FILE_NOT_FOUND"); //prompt error message
                break;
            case -2: //if couldn't load file
                alert("MED_CANNOT_LOAD_FILE"); //prompt error message
                break;
            case -3: //if no data extracted
                alert("MED_NO_LINES"); //prompt error message
                break;
		    case -4: //if image not loaded
                alert("MED_IMAGE_NOT_LOADED"); //prompt error message
                break;
            case -5: //if field invalid
                alert("MED_INVALID_FIELD"); //prompt error message
                break;
            case -6: //if no data found
                alert("MED_NO_DATA"); //prompt error message
                break;
            case -7: //if last field of data being extracted
                alert("MED_LAST_DATA"); //prompt error message
                break;
            case -8: //if more fields to follow exist
                alert("MED_NEXT_DATA_EXIST"); //prompt error message
                break;
		}
}
