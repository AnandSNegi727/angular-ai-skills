<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="EnrollDemo.aspx.cs" Inherits="ATI.Loyalty.WebApp.EnrollDemo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
    <link href="CSS/layout.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="css/demoButtons.css" />
    <script type="text/javascript" src="js/wacom/BigInt.js"></script>
    <script type="text/javascript" src="js/wacom/sjcl.js"></script>
    <script type="text/javascript" src="js/wacom/demobuttons_encryption.js"></script>
    <script type="text/javascript" src="js/wacom/demobuttons.js"></script>
    <script type="text/javascript">
        var infomationfound = false;

        function initDemo() {
            var signatureForm = new SignatureForm(document.getElementById('<%= imgSignature.ClientID%>'), document.getElementById('<%= hidData.ClientID%>'));
            signatureForm.connect();
        }

        function checkfile(filename) {
            var myObject;
            try {
                myObject = new ActiveXObject("Scripting.FileSystemObject");
                if (myObject.FileExists(filename)) {
                    infomationfound = true;
                    setTimeout(function () {
                        // Do Something Here
                        // Then recall the parent function to
                        // create a recursive loop.
                        processfile(filename);
                        timeout();
                    }, 500);
                }
            }
            catch (e) {
                if (e.number == -2146827859) {
                    alert('Unable to access local files due to browser security settings. ' +
                        'To overcome this, go to Tools->Internet Options->Security->Custom Level. ' +
                        'Find the setting for "Initialize and script ActiveX controls not marked as safe" and change it to "Enable" or "Prompt"');
                }
            }
        }

        function processfile(filename) {
            var myObject;
            try {
                myObject = new ActiveXObject("Scripting.FileSystemObject");
                var file = myObject.OpenTextFile(filename, 1); //ActiveX File Object
                str = file.ReadAll(); //text contents of file
                file.Close();

                // Display the contents of the file.
                var lines = str.split(";");
                for (i in lines) {
                    var keypair = lines[i].split("=");
                    switch (keypair[0]) {
                        case "FNAME":
                            document.getElementById('<%= txtFirstName.ClientID%>').value = keypair[1];
                            infomationfound = true;
                            break;
                        case "LNAME":
                            document.getElementById('<%= txtLastName.ClientID%>').value = keypair[1];
                            break;
                    }
                }
                deletefile(filename);
            }
            catch (e) {
                if (e.number == -2146827859) {
                    alert('Unable to access local files due to browser security settings. ' +
                        'To overcome this, go to Tools->Internet Options->Security->Custom Level. ' +
                        'Find the setting for "Initialize and script ActiveX controls not marked as safe" and change it to "Enable" or "Prompt"');
                }
            }
        }

        function deletefile(filename) {
            var myObject;
            try {
                myObject = new ActiveXObject("Scripting.FileSystemObject");
                if (myObject.FileExists(filename)) {
                    myObject.DeleteFile(filename, true);
                }
            }
            catch (e) {
                if (e.number == -2146827859) {
                    alert('Unable to access local files due to browser security settings. ' +
                        'To overcome this, go to Tools->Internet Options->Security->Custom Level. ' +
                        'Find the setting for "Initialize and script ActiveX controls not marked as safe" and change it to "Enable" or "Prompt"');
                }
            }
        }



        function timeout() {
            if (!infomationfound) {
                setTimeout(function () {
                    // Do Something Here
                    // Then recall the parent function to
                    // create a recursive loop.
                    checkfile(document.getElementById('<%= hidIDPath.ClientID%>').value);
                    timeout();
                }, 1000);
            }
        }

        function startwaiting() {
            infomationfound = false;
            deletefile(document.getElementById('<%= hidIDPath.ClientID%>').value);
            timeout();
        }

        function addpatron() {
            startwaiting();
            window.location.href = "ATI.Loyalty.Assist:[Add / Update Patron - Add Patron]";
        }

        function patrondetail() {
            window.location.href = "ATI.Loyalty.Assist:[Patron Details] [55555]";
        }

        function printcard() {
            window.location.href = "ATI.Loyalty.Assist:PRN[" + document.getElementById('<%= hidkey.ClientID%>').value + "] [" + document.getElementById('<%= hidplayer.ClientID%>').value + "]";
        }


    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hidkey" Value="" runat="server" />
    <asp:HiddenField ID="hidplayer" Value="" runat="server" />
    <asp:HiddenField ID="hidIDPath" Value="C:\temp\DLSCANDATA\ID.TXT" runat="server" />
    <div >
        <asp:Panel ID="pnlPlayer1" runat="server">
            <input id="Button1" type="button" value="Add Patron" onclick="addpatron()" />
            <input id="Button2" type="button" value="Patron Detail" onclick="patrondetail()" />
            <input id="Button3" type="button" value="Print Card" onclick="printcard()" />
            <br />
            <asp:Label ID="Label1" runat="server">First Name</asp:Label>
            <asp:TextBox runat="server" ID="txtFirstName" Text=""></asp:TextBox>
            <br />
            <asp:Label ID="Label2" runat="server">Last Name</asp:Label>
            <asp:TextBox runat="server" ID="txtLastName" Text=""></asp:TextBox>
            <br />
            <asp:Image ID="imgWebCam" runat="server" Width="200" Height="150" ImageUrl="~/Images/blank.png" /><br />
            <asp:Button ID="btnShowWebCam" runat="server" Text="Show WebCam" OnClick="btnShowWebCam_Click" />
            <asp:Button ID="btnShowDL" runat="server" Text="Show Driver License" OnClick="btnShowDL_Click" />
        </asp:Panel>
        <div id="signatureDiv">
            Signature Preview:<br />
            <asp:Image ID="imgSignature" runat="server" Width="150" Height="50" />
            <asp:HiddenField ID="hidData" runat="server" />
        </div>
        <div style="clear: both">
        </div>
        <div>
            <input type="button" id="signButton" value="Capture Signature" onclick="javascript:initDemo()" />
        </div>
        <div>
            <br />
            <br />
            <br />
            <br />
            Signature Demo Page, IE required, Wacom Signture Pad STU-300 required<br />
            Click Save to save the signature to Database<br />
            <asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" Text="Save" />
        </div>
    </div>
    <object id="wgssSTU" type="application/x-wgssSTU">
    </object>
    <div class="thirdPartyLicenses">
        <div>
            Diffie-Hellman key exchange uses the Big Integer Library by Leemon Baird. Public
            domain.
        </div>
        <div>
            AES decryption provided by the SJCL library, Copyright 2009-2010 Emily Stark, Mike
            Hamburg, Dan Boneh. All rights reserved.
            <div style="display: none; white-space: pre; font-family: monospace">
                Copyright 2009-2010 Emily Stark, Mike Hamburg, Dan Boneh. All rights reserved. Redistribution
                and use in source and binary forms, with or without modification, are permitted
                provided that the following conditions are met: 1. Redistributions of source code
                must retain the above copyright notice, this list of conditions and the following
                disclaimer. 2. Redistributions in binary form must reproduce the above copyright
                notice, this list of conditions and the following disclaimer in the documentation
                and/or other materials provided with the distribution. THIS SOFTWARE IS PROVIDED
                BY THE AUTHORS &ldquo;AS IS&rdquo; AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING,
                BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A
                PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL &lt;COPYRIGHT HOLDER&gt; OR
                CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY,
                OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE
                GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER
                CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR
                TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS
                SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE. The views and conclusions
                contained in the software and documentation are those of the authors and should
                not be interpreted as representing official policies, either expressed or implied,
                of the authors.</div>
        </div>
    </div>
</asp:Content>
