
//Error Handler for Cheque Scanning
function ChequeErrors(value)
    {
        switch(value)
        {
            case -1: //if check file not there
                alert("CHECK_FILE_NOT_FOUND"); //prompt error message
				break;
            case -2: //if can't load file
                alert("CHECK_CANNOT_LOAD_FILE"); //prompt error message
				break;
            case -5: //invalid field
                alert("CHECK_INVALID_FIELD"); //prompt error message
				break;
            default:
                alert("SDK Error - " + value);
				break; 
        }
    } 