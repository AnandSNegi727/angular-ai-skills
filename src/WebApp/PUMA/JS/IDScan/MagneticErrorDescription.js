//Error Handler for Magnetic Scan Lib SDK
function MagErrors(value)
{
	   switch(value)
	   {
            case 2: //if error detecting card
                alert("MAG_ERR_CARD_DETECTED"); //prompt error detecting card
                break;
            case -30: //if no free com port
                alert("MAG_ERR_NO_FREE_COM"); //prompt error message
                break;
            case -31: //if no reader found
                alert("MAG_ERR_NO_READER_FOUND"); //prompt error message for reader not found
                break;
            case -32: //if invalid parameter
                alert("MAG_ERR_BAD_PARAM"); //prompt invalid parameter message
                break;
            case -33: //if card not detected
                alert("MAG_ERR_CARD_NOT_DETECTED"); //prompt error card not detected
                break;
            case -34: //serial port not initialized
                alert("SERIAL_NOT_INIT"); //prompt error message
                break;
            case -35: //if serial port not open
                alert("SERIAL_PORT_NOT_OPEN"); //prompt error message
                break;
            case -36: //if serial port couldn't be configured
                alert("SERIAL_PORT_CONFIG_FAIL"); //prompt error message of failed configuration
                break;
            case -37: //if serial comm. timeouts
                alert("SERIAL_COM_TIMEOUT_FAIL"); // prompt error message for timeout
                break;
            case -38: //if serial port transfer failed
                alert("SERIAL_FAIL_TO_TX"); //prompt error message
                break;
			case -20://if license key expired
			   alert("LICENSE KEY EXPIRED");
			   break;	
	   }
}