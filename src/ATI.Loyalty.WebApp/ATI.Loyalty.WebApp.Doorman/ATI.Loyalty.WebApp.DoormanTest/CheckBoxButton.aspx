<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CheckBoxButton.aspx.cs" Inherits="DoormanTest.CheckboxButton" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link type="text/css" rel="stylesheet" href="style.css"/>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <style type="text/css">
    * { margin: 0; padding: 0; }  

    div.cblWeeks { 
	    font: normal 12px arial; 
    }
    div.cblWeeks span.label { 
	    display: block; 
    }
    div.cblWeeks input { 
	    margin: 0; 
	    padding: 0; 
	    float: left; 
    }
    div.cblWeeks label { 
	    display: block; 
	    float: left; 
	    margin-right: 15px; 
	    cursor: pointer;
    }
    div.cblWeeks span.checkbox-container { 
	    position: relative; 
	    float: left; 
	    margin-right: 0px; 
    }
    div.cblWeeks span.checkbox-container span.checkbox { 
	    display: block; 
	    width: 30px; 
	    height: 20px;  
	    color:White;
	    text-align:center;
	    background: #000000 no-repeat top left; 
    }
    div.cblWeeks span.checkbox-container span.checkbox.selected { 
	    background: red no-repeat top left; 
    }
    div.cblWeeks span.checkbox-container input { 
	    position: absolute; 
	    top: 0; 
	    left: 0; 
	    opacity: 0; 
	    filter: alpha(opacity=0); 
	    z-index: 101; 
	    cursor: pointer; 
	    width: 30px;
	    height: 20px;
    }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>

		<p class="checkbox">	
            <asp:CheckBoxList ID="cblWeeks" runat="server" RepeatColumns="7" CssClass="cblWeeks">
            <asp:ListItem Text="" Value="0"></asp:ListItem>
            <asp:ListItem Text="" Value="1"></asp:ListItem>
            <asp:ListItem Text="" Value="2"></asp:ListItem>
            <asp:ListItem Text="" Value="3"></asp:ListItem>
            <asp:ListItem Text="" Value="4"></asp:ListItem>
            <asp:ListItem Text="" Value="5"></asp:ListItem>
            <asp:ListItem Text="" Value="6"></asp:ListItem>
            </asp:CheckBoxList>
    	</p>

    <div class="cblWeeks">
    <asp:CheckBox ID="chkDay1" runat="server" />
    <asp:CheckBox ID="chkDay2" runat="server" />
    <asp:CheckBox ID="chkDay3" runat="server" />
    <asp:CheckBox ID="chkDay4" runat="server" />
    <asp:CheckBox ID="chkDay5" runat="server" />
    <asp:CheckBox ID="chkDay6" runat="server" />
    <asp:CheckBox ID="chkDay7" runat="server" />
    </div>
   </div>
    </form>

    <script type="text/javascript">

        var weekArray = ['Mo','Tu', 3, 4, 5, 6, 7, 8, 9, 10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28];

        $(function () {
            var i = 0;
            $.fn.fancycheckbox = function () {
                return $(this).each(function () {
                    var p = $(this), container = $('<span class="checkbox-container"/>'), checkbox = $('<span class="checkbox"/>');
                    checkbox.text(this.name);
                    p.find('input[type="checkbox"]').wrap(container);
                    p.find('span.checkbox-container').each(function (i, value) {
                        var checkbox1 = $('<span class="checkbox"/>');
                        checkbox1.text(weekArray[i]);
                        $(this).append(checkbox1);
                    });

                    p.find('input:checked').parent().find('span.checkbox').addClass('selected');

                    p.find('input[type="checkbox"]').on('click', function () {
                        //p.find('span.selected').removeClass('selected');
                        $(this).parent().find('span.checkbox').toggleClass('selected');
                    });
                });
            };


            $('div.cblWeeks').fancycheckbox();
        });
</script>
</body>
</html>
