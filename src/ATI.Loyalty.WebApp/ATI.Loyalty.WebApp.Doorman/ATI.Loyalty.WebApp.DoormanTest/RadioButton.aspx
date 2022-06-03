<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RadioButton.aspx.cs" Inherits="DoormanTest.RadioButton" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link type="text/css" rel="stylesheet" href="style.css"/>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <style type="text/css">
    * { margin: 0; padding: 0; }  

    table.rblDays { 
	    font: normal 12px arial; 
    }
    table.rblDays span.label { 
	    display: block; 
    }
    table.rblDays input { 
	    margin: 0; 
	    padding: 0; 
	    float: left; 
    }
    table.rblDays label { 
	    display: block; 
	    float: left; 
	    margin-right: 15px; 
	    cursor: pointer;
    }
    table.rblDays span.radio-container { 
	    position: relative; 
	    float: left; 
	    margin-right: 0px; 
    }
    table.rblDays span.radio-container span.radio { 
	    display: block; 
	    width: 30px; 
	    height: 20px;  
	    color:White;
	    text-align:center;
	    background: #000000 no-repeat top left; 
    }
    table.rblDays span.radio-container span.radio.selected { 
	    background: red no-repeat top left; 
    }
    table.rblDays span.radio-container input { 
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

		<p class="radio">	
				<input type="radio" id="male" name="gender" value="male"/>
				<input type="radio" id="female" name="gender" value="female"/>
				<input type="radio" id="Radio1" name="gender" value="female"/>
				<input type="radio" id="Radio2" name="gender" value="female"/>
				<input type="radio" id="Radio3" name="gender" value="female"/>
				
			</p>
            <asp:RadioButtonList ID="rblDays" CssClass="rblDays" runat="server" RepeatColumns="7" CellPadding="0" CellSpacing="0" RepeatDirection="Horizontal">
            </asp:RadioButtonList>

   </div>
    </form>

    <script type="text/javascript">

        var numberArray = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28];

        $(function () {
            var i = 0;
            $.fn.fancyRadio = function () {
                return $(this).each(function () {
                    var p = $(this), container = $('<span class="radio-container"/>'), radio = $('<span class="radio"/>');
                    radio.text(this.name);
                    p.find('input[type="radio"]').wrap(container);
                    p.find('span.radio-container').each(function (i, value) {
                        var radio1 = $('<span class="radio"/>');
                        radio1.text(numberArray[i]);
                        $(this).append(radio1);
                    });

                    p.find('input:checked').parent().find('span.radio').addClass('selected');

                    p.find('input[type="radio"]').on('click', function () {
                        p.find('span.selected').removeClass('selected');
                        $(this).parent().find('span.radio').addClass('selected');
                    });
                });
            };


            $('table.rblDays').fancyRadio();
        });
</script>
</body>
</html>
