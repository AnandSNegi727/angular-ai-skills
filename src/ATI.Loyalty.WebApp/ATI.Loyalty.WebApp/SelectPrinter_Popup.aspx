<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SelectPrinter_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.SelectPrinter_Popup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
    <script language ="javascript" type ="text/javascript" >
            
        function Cancel() 
        {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <div style="height:50px"></div>
    <table style="margin-left:100px">
    <tr>
            <td>
            </td>
        </tr>
        <tr>
            <td>
            </td>
        </tr>
        <tr>
            <td>
            </td>
        </tr>
        <tr>
            <td>
            </td>
        </tr>
        <tr>
        <td>Select a printer and click <b>PRINT</b> , or click Cancel below.</td>
        </tr>
         <tr>
        <td></td>
        </tr>
        <tr>
            <td>
                <asp:DropDownList ID="ddlPrinterName" runat="server" Width="200">
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
               
            </td>
        </tr>
        <tr>
            <td>
               
            </td>
        </tr>
        <tr>
            <td>
               
            </td>
        </tr>
        <tr>
        <td align="right" >
        <asp:ImageButton ID="BtnNext" runat="server" AlternateText="Next" 
                                                        ImageUrl="~/Images/print-btn.png"     />
                                                        &nbsp; &nbsp;
                                                          <asp:ImageButton ID="btnCancel" runat="server" AlternateText="Cancel" ImageUrl="~/Images/cancel-btn.png"
                                                       />
        
        </td>
        <td>
      </td>
        </tr>
    </table>
    
    </div>
    </form>
</body>
</html>
