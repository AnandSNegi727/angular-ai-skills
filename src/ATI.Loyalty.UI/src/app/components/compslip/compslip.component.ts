import { JsonPipe } from '@angular/common';
import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import * as printJS from 'print-js';
@Component({
  selector: 'app-compslip',
  templateUrl: './compslip.component.html',
  styleUrls: ['./compslip.component.css']
})
export class CompslipComponent implements OnInit {
  @ViewChild('canvas') canvas: ElementRef;
  print2() {
    let domParser = new DOMParser();
    let xmldoc = domParser.parseFromString(this.DocNumber, "text/xml")
    let sample: any = xmldoc.getElementsByTagName("DataList")[0].childNodes[0].nodeValue;
    var canvas = <HTMLCanvasElement>document.getElementById('myCanvas');

    // Set canvas dimensions
    // canvas.width = canvas.offsetWidth;
    // canvas.height = canvas.offsetHeight;

    var ctx = canvas?.getContext('2d');
    ctx?.clearRect(0, 0, canvas.width, canvas.height);





    for (let index = 0; index < xmldoc.getElementsByTagName("DataList")[0].children.length; index++) {
      if (ctx != null) {
        let canvasX: any = xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[0].value
        let canvasY: any = xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[1].value
        let canvasText: string = xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[9].value
        let fontsize:number=parseInt(xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[3].value)
        let font:string=xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[2].value


        fontsize=fontsize+3.5;

        let canvasBold:string=xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[4].value=='1'?'bold':''
        canvasBold=canvasBold.concat(xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[5].value=='1'?' italic':'')

        canvasBold=canvasBold.trim();

        let color:string=xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[6].value;

        ctx.font = ""+canvasBold+" "+fontsize+"px "+font+"";

        // if (canvasText == 'EXAMPLE COMP SLIP PLEASE UPDATE')
        //   ctx.font = ""+canvasBold+" 15.5px Arial";
        // else if (canvasText.indexOf('Employee') > -1 || canvasText.indexOf('redeemed') > -1 || canvasText.indexOf('Customer') > -1 || canvasText.indexOf('Gratuity') > -1)
        //   ctx.font = ""+canvasBold+" 10.5px Arial";
        // else
        //   ctx.font = ""+canvasBold+" 12.5px Arial";

        ctx.fillStyle = color;
        ctx.fillText(canvasText, canvasX, canvasY);
      }
    }

    // Scale canvas context
//    ctx?.scale(window.devicePixelRatio, window.devicePixelRatio);
    //printJS(canvas.toDataURL(),'image')

    //ctx?.translate(100, 0);
  }

  print3()
  {
    var canvas = <HTMLCanvasElement>document.getElementById('myCanvas');
    const ctx = canvas?.getContext('2d');


    ctx?.clearRect(0, 0, canvas.width, canvas.height);

    ctx?.rect(0, 0, 1200, 1000); // draw a rectangle that is larger than the canvas

    canvas.addEventListener('wheel', (e) => {
      const deltaY = e.deltaY;
      ctx?.translate(0, deltaY);
      ctx?.clearRect(0, 0, canvas.width, canvas.height);
      ctx?.rect(0, 0, 1200, 1000); // redraw the scrollable area
    });

    canvas.addEventListener('touchmove', (e) => {
      const deltaY = e.touches[0].clientY;
      ctx?.translate(0, deltaY);
      ctx?.clearRect(0, 0, canvas.width, canvas.height);
      ctx?.rect(0, 0, 1200, 1000); // redraw the scrollable area
    });
  }

  print1()
  {
    let domParser = new DOMParser();
    let xmldoc = domParser.parseFromString(this.DocNumber, "text/xml")
    let sample: any = xmldoc.getElementsByTagName("DataList")[0].childNodes[0].nodeValue;
    var canvas = <HTMLCanvasElement>document.getElementById('myCanvas');



    var ctx = canvas?.getContext('2d');

    ctx?.setTransform(1, 0, 0, 1, 0, 0);

    ctx?.clearRect(0, 0, canvas.width, canvas.height);

    ctx?.translate(0,20)




    for (let index = 0; index < xmldoc.getElementsByTagName("DataList")[0].children.length; index++) {
      if (ctx != null) {
        let canvasX: any = xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[0].value
        let canvasY: any = xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[1].value
        let canvasText: string = xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[9].value
        let fontsize:number=parseInt(xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[3].value)
        let font:string=xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[2].value


        fontsize=fontsize+3.5;

        let canvasBold:string=xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[4].value=='1'?'bold':''
        canvasBold=canvasBold.concat(xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[5].value=='1'?' italic':'')

        canvasBold=canvasBold.trim();

        let color:string=xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[6].value;

        ctx.font = ""+canvasBold+" "+fontsize+"px "+font+"";

        ctx.fillStyle = color;
        ctx.fillText(canvasText, canvasX, canvasY);
      }
    }




  }

  template: any = '<PrintTemplate>    <PrintSettings>      <Orientation>Landscape</Orientation>    </PrintSettings>    <DataList>      <Data X="85" Y="30" Font="Arial" Size="12" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Line" Text="EXAMPLE COMP SLIP PLEASE UPDATE" />      <Data X="5" Y="75" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="SerialNumber" Text="Document#: " />      <Data X="150" Y="75" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="IssuedBy" Text="Issued By: " />      <Data X="285" Y="75" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="IssueDate" Text="Date: " />      <Data X="385" Y="75" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="IssueTime" Text=" Time: " />      <Data X="525" Y="75" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Text" DataItem="" Text="." />      <Data X="5" Y="105" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Name" Text="Player Name: " />      <Data X="285" Y="105" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Account" Text="Player Number: " />      <Data X="5" Y="130" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Outlet" Text="Outlet: " />      <Data X="285" Y="135" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Amount" Text="Maximum Value: " />      <Data X="5" Y="165" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Line" Text="Number of Guests: 1" />      <Data X="60" Y="195" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Comments" Text="" />      <Data X="5" Y="220" Font="Arial" Size="7" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Line" Text="Employee Sig:_____________________Auth:________________Customer Sig:_____________________" />      <Data X="65" Y="235" Font="Arial" Size="7" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="line" Text="This comp is Non-Transferable and must be redeemed within 48 hours or comp is void." />      <Data X="125" Y="250" Font="Arial" Size="7" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="line" Text="Customer must show valid picture ID upon request." />      <Data X="160" Y="265" Font="Arial" Size="7" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="line" Text="Gratuity NOT Included. No Cash Value" />    </DataList>  </PrintTemplate>  '



  DocNumber: any;
  IssueBy: any;
  issuedate: any;
  time: any;
  playername: any;
  playernumber: any;
  outletname: any;
  maximumvalue: any;

  ngOnInit(): void {

    //this.DocNumber='<PrintTemplate>    <PrintSettings>      <Orientation>Landscape</Orientation>    </PrintSettings>    <DataList>      <Data X="85" Y="30" Font="Arial" Size="12" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Line" Text="EXAMPLE COMP SLIP PLEASE UPDATE" />      <Data X="5" Y="75" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="SerialNumber" Text="Document#: " />      <Data X="150" Y="75" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="IssuedBy" Text="Issued By: " />      <Data X="285" Y="75" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="IssueDate" Text="Date: " />      <Data X="385" Y="75" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="IssueTime" Text=" Time: " />      <Data X="525" Y="75" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Text" DataItem="" Text="." />      <Data X="5" Y="105" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Name" Text="Player Name: " />      <Data X="285" Y="105" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Account" Text="Player Number: " />      <Data X="5" Y="130" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Outlet" Text="Outlet: " />      <Data X="285" Y="135" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Amount" Text="Maximum Value: " />      <Data X="55" Y="165" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Line" Text="Number of Guests: 1" />      <Data X="60" Y="195" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Comments" Text="" />      <Data X="5" Y="220" Font="Arial" Size="7" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Line" Text="Employee Sig:_____________________Auth:________________Customer Sig:_____________________" />      <Data X="65" Y="235" Font="Arial" Size="7" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="line" Text="This comp is Non-Transferable and must be redeemed within 48 hours or comp is void." />      <Data X="125" Y="250" Font="Arial" Size="7" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="line" Text="Customer must show valid picture ID upon request." />      <Data X="160" Y="265" Font="Arial" Size="7" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="line" Text="Gratuity NOT Included. No Cash Value" />    </DataList>  </PrintTemplate>  '


    this.DocNumber = '<PrintTemplate>    <PrintSettings>      <Orientation>Landscape</Orientation>    </PrintSettings>    <DataList>      <Data X=\"85\" Y=\"30\" Font=\"Arial\" Size=\"12\" Bold=\"1\" Italics=\"0\" ColorName=\"Black\" Type=\"Database\" DataItem=\"Line\" Text=\"EXAMPLE COMP SLIP PLEASE UPDATE\" />      <Data X=\"5\" Y=\"75\" Font=\"Arial\" Size=\"9\" Bold=\"1\" Italics=\"0\" ColorName=\"Black\" Type=\"Database\" DataItem=\"SerialNumber\" Text=\"Document#: \" />      <Data X=\"180\" Y=\"75\" Font=\"Arial\" Size=\"9\" Bold=\"1\" Italics=\"0\" ColorName=\"Black\" Type=\"Database\" DataItem=\"IssuedBy\" Text=\"Issued By: \" />      <Data X=\"285\" Y=\"75\" Font=\"Arial\" Size=\"9\" Bold=\"1\" Italics=\"0\" ColorName=\"Black\" Type=\"Database\" DataItem=\"IssueDate\" Text=\"Date: \" />      <Data X=\"385\" Y=\"75\" Font=\"Arial\" Size=\"9\" Bold=\"1\" Italics=\"0\" ColorName=\"Black\" Type=\"Database\" DataItem=\"IssueTime\" Text=\" Time: \" />      <Data X=\"525\" Y=\"75\" Font=\"Arial\" Size=\"9\" Bold=\"1\" Italics=\"0\" ColorName=\"Black\" Type=\"Text\" DataItem=\"\" Text=\".\" />      <Data X=\"5\" Y=\"105\" Font=\"Arial\" Size=\"9\" Bold=\"1\" Italics=\"0\" ColorName=\"Black\" Type=\"Database\" DataItem=\"Name\" Text=\"Player Name: \" />      <Data X=\"285\" Y=\"105\" Font=\"Arial\" Size=\"9\" Bold=\"1\" Italics=\"0\" ColorName=\"Black\" Type=\"Database\" DataItem=\"Account\" Text=\"Player Number: \" />      <Data X=\"5\" Y=\"130\" Font=\"Arial\" Size=\"9\" Bold=\"1\" Italics=\"0\" ColorName=\"Black\" Type=\"Database\" DataItem=\"Outlet\" Text=\"Outlet: \" />      <Data X=\"285\" Y=\"135\" Font=\"Arial\" Size=\"9\" Bold=\"1\" Italics=\"0\" ColorName=\"Black\" Type=\"Database\" DataItem=\"Amount\" Text=\"Maximum Value: \" />      <Data X=\"55\" Y=\"165\" Font=\"Arial\" Size=\"9\" Bold=\"1\" Italics=\"0\" ColorName=\"Black\" Type=\"Database\" DataItem=\"Line\" Text=\"Number of Guests: 1\" />      <Data X=\"60\" Y=\"195\" Font=\"Arial\" Size=\"9\" Bold=\"1\" Italics=\"0\" ColorName=\"Black\" Type=\"Database\" DataItem=\"Comments\" Text=\"\" />      <Data X=\"5\" Y=\"220\" Font=\"Arial\" Size=\"7\" Bold=\"1\" Italics=\"0\" ColorName=\"Black\" Type=\"Database\" DataItem=\"Line\" Text=\"Employee Sig:_____________________Auth:________________Customer Sig:_____________________\" />      <Data X=\"65\" Y=\"235\" Font=\"Arial\" Size=\"7\" Bold=\"1\" Italics=\"0\" ColorName=\"Black\" Type=\"Database\" DataItem=\"line\" Text=\"This comp is Non-Transferable and must be redeemed within 48 hours or comp is void.\" />      <Data X=\"125\" Y=\"250\" Font=\"Arial\" Size=\"7\" Bold=\"1\" Italics=\"0\" ColorName=\"Black\" Type=\"Database\" DataItem=\"line\" Text=\"Customer must show valid picture ID upon request.\" />      <Data X=\"160\" Y=\"265\" Font=\"Arial\" Size=\"7\" Bold=\"1\" Italics=\"0\" ColorName=\"Black\" Type=\"Database\" DataItem=\"line\" Text=\"Gratuity NOT Included. No Cash Value\" />    </DataList>  </PrintTemplate>  '



    // var canvas = <HTMLCanvasElement>document.getElementById('myCanvas');

    // // Set canvas dimensions
    // // canvas.width = canvas.offsetWidth;
    // // canvas.height = canvas.offsetHeight;


    // if (1 == 1) {
    //   var ctx = canvas?.getContext('2d');

    //   // Update canvas dimensions on window resize
    //   window.addEventListener('resize', () => {
    //     canvas.width = canvas.offsetWidth;
    //     canvas.height = canvas.offsetHeight;

    //     if (ctx != null) {
    //       ctx.font = "bold 15.5px Arial";
    //       ctx.fillStyle = "black"
    //       ctx.fillText("EXAMPLE COMP SLIP PLEASE UPDATE", 85, 30);

    //       ctx.font = "bold 12.5px Arial";
    //       ctx.fillText("Document#: PS2147493887", 5, 75);
    //       ctx.fillText("Issued By: Oladmin", 165, 75);
    //       ctx.fillText("Date: ", 285, 75);
    //       ctx.fillText("Time: ", 385, 75);
    //       ctx.fillText("Player Name:  ", 5, 105);
    //       ctx.fillText("Player Number: ", 285, 105);
    //       ctx.fillText("Outlet: ", 5, 130);
    //       ctx.fillText("Maximum Value: ", 285, 135);
    //       ctx.fillText("Number of Guests: 1 ", 5, 165);


    //       ctx.font = "bold 10.5px Arial";
    //       ctx.fillText("Employee Sig:_____________________Auth:________________Customer Sig:_____________________", 5, 220);
    //       ctx.fillText("This comp is Non-Transferable and must be redeemed within 48 hours or comp is void.", 65, 235);
    //       ctx.fillText("Customer must show valid picture ID upon request.", 125, 250);
    //       ctx.fillText("Gratuity NOT Included. No Cash Value", 160, 265);

    //       ctx?.scale(window.devicePixelRatio, window.devicePixelRatio);
    //     }
    //   });

    //   if (ctx != null) {
    //     // ctx.font = "15px Arial";

    //     ctx.font = "bold 15.5px Arial";
    //     ctx.fillStyle = "black"
    //     ctx.fillText("EXAMPLE COMP SLIP PLEASE UPDATE", 85, 30);

    //     ctx.font = "bold 12.5px Arial";
    //     ctx.fillText("Document#: ", 5, 75);
    //     ctx.fillText("Issued By: ", 165, 75);
    //     ctx.fillText("Date: ", 285, 75);
    //     ctx.fillText("Time: ", 385, 75);
    //     ctx.fillText("Player Name:  ", 5, 105);
    //     ctx.fillText("Player Number: ", 285, 105);
    //     ctx.fillText("Outlet: ", 5, 130);
    //     ctx.fillText("Maximum Value: ", 285, 135);
    //     ctx.fillText("Number of Guests: 1 ", 5, 165);


    //     ctx.font = "bold 10.5px Arial";
    //     ctx.fillText("Employee Sig:_____________________Auth:________________Customer Sig:_____________________", 5, 220);
    //     ctx.fillText("This comp is Non-Transferable and must be redeemed within 48 hours or comp is void.", 65, 235);
    //     ctx.fillText("Customer must show valid picture ID upon request.", 125, 250);
    //     ctx.fillText("Gratuity NOT Included. No Cash Value", 160, 265);

    //     // Scale canvas context
    //     //ctx?.scale(window.devicePixelRatio, window.devicePixelRatio);
    //   }

    //   ctx?.translate(100, 0);
    // }


    this.loaddata();

  }
  loaddata() {

    var canvas = <HTMLCanvasElement>document.getElementById('myCanvas');
    var ctx = canvas?.getContext('2d');
    const container = document.getElementById('canvas-container');

    // if(container!=null)
    // {
    // canvas.width = container?.offsetWidth;
    // canvas.height = container?.offsetHeight;
    // }

    ctx?.translate(0,20)

          if (ctx != null) {
        // ctx.font = "15px Arial";

        ctx.font = "bold 15.5px Arial";
        ctx.fillStyle = "black"
        ctx.fillText("EXAMPLE COMP SLIP PLEASE UPDATE", 85, 30);

        ctx.font = "bold 12.5px Arial";
        ctx.fillText("Document#: ", 5, 75);
        ctx.fillText("Issued By: ", 165, 75);
        ctx.fillText("Date: ", 285, 75);
        ctx.fillText("Time: ", 385, 75);
        ctx.fillText("Player Name:  ", 5, 105);
        ctx.fillText("Player Number: ", 285, 105);
        ctx.fillText("Outlet: ", 5, 130);
        ctx.fillText("Maximum Value: ", 285, 135);
        ctx.fillText("Number of Guests: 1 ", 5, 165);


        ctx.font = "bold 10.5px Arial";
        ctx.fillText("Employee Sig:_____________________Auth:________________Customer Sig:_____________________", 5, 220);
        ctx.fillText("This comp is Non-Transferable and must be redeemed within 48 hours or comp is void.", 65, 235);
        ctx.fillText("Customer must show valid picture ID upon request.", 125, 250);
        ctx.fillText("Gratuity NOT Included. No Cash Value", 160, 265);

        // Scale canvas context
        ctx?.scale(window.devicePixelRatio, window.devicePixelRatio);
      }



  }
  xaxisvalue: any = 85;
  yaxisvalue: any = 175;



  compsliptemplate: any[] = [
    {
      X: '85', Y: '30', Font: 'Arial',
      Size: '12', Bold: '1', Italics: '0', ColorName: 'Black', DataItem: "Line", Text: 'EXAMPLE COMP SLIP PLEASE UPDATE', Td: 5
    },
    {
      X: '5', Y: '75', Font: 'Arial',
      Size: '9', Bold: '1', Italics: '0', ColorName: 'Black', DataItem: "SerialNumber", Text: 'Document#:', Td: 1
    },
    {
      X: '150', Y: '75', Font: 'Arial',
      Size: '9', Bold: '1', Italics: '0', ColorName: 'Black', DataItem: "IssuedBy", Text: 'Issued By:', Td: 1
    },

    {
      X: '285', Y: '75', Font: 'Arial',
      Size: '9', Bold: '1', Italics: '0', ColorName: 'Black', DataItem: "IssueDate", Text: 'Date:', Td: 1
    },
    {
      X: '385', Y: '75', Font: 'Arial',
      Size: '9', Bold: '1', Italics: '0', ColorName: 'Black', DataItem: "IssueTime", Text: 'Time:', Td: 1
    },

    {
      X: '5', Y: '105', Font: 'Arial',
      Size: '9', Bold: '1', Italics: '0', ColorName: 'Black', DataItem: "Name", Text: 'Player Name:', Td: 1
    },

    {
      X: '285', Y: '105', Font: 'Arial',
      Size: '9', Bold: '1', Italics: '0', ColorName: 'Black', DataItem: "Account", Text: 'Player Number:', Td: 1
    },

    {
      X: '5', Y: '130', Font: 'Arial',
      Size: '9', Bold: '1', Italics: '0', ColorName: 'Black', DataItem: "Outlet", Text: 'Outlet:', Td: 1
    },
    {
      X: '285', Y: '135', Font: 'Arial',
      Size: '9', Bold: '1', Italics: '0', ColorName: 'Black', DataItem: "Amount", Text: 'Maximum Value:', Td: 1
    },

    {
      X: '5', Y: '165', Font: 'Arial',
      Size: '9', Bold: '1', Italics: '0', ColorName: 'Black', DataItem: "Line", Text: 'Number of Guests: 1', Td: 1
    },

  ];

}
