

var BIZ_FILE_NOT_FOUND = -1;
var BIZ_CANNOT_LOAD_FILE = -2;
var BIZ_NO_LINES = -3;
var BIZ_IMAGE_NOT_LOADED = -4;
var BIZ_INVALID_FIELD = -5;
var BIZ_LAST_DATA = -7;
var BIZ_NO_DATA = -6;
var BIZ_NEXT_DATA_EXIST = -8;

function BizErrors(value)
{
        switch(value)
		{
			case -132://If state not supported
                alert("INVALID_INTERNAL_IMAGE"); //prompt error message invalid internal image
                break;
	        case -1: //if bad param
                alert("BC_ERR_BAD_PARAM"); //prompt error message bad param
                break;
			default:
				alert("BizCard Error: " + value);
		}
}