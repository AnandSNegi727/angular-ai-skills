import { Component, ElementRef, EventEmitter, Input, OnInit, Output, Pipe, ViewChild } from '@angular/core';

import xmlFormat from 'xml-formatter';

@Component({
  selector: 'app-compslip',
  templateUrl: './compslip.component.html',
  styleUrls: ['./compslip.component.css']
})
export class CompslipComponent implements OnInit {
paperselectchange() {
this.width=Number(this.selectedValue.split('x')[0])
this.height=Number(this.selectedValue.split('x')[1])
}
  @ViewChild('canvas') canvas: ElementRef;

  height: number = 400;
  width: number = 500;
  DocNumber: any;
  selectedValue: string='500x400'//Default

  @Input()
  compSlipTemplate: string;

  @Output()
  compslipremoved: EventEmitter<boolean> =
    new EventEmitter<boolean>();   
  ngOnInit(): void {
    
    this.DocNumber = xmlFormat(this.compSlipTemplate);
    this.previewcompslip();
  }
  closecompslippreview() {
    this.compslipremoved
      .emit(false);
  } 
  previewcompslip() {
    let domParser = new DOMParser();
    let xmldoc = domParser.parseFromString(this.DocNumber, "text/xml")    
    let canvas = <HTMLCanvasElement>document.getElementById('myCanvas');
    let ctx = canvas?.getContext('2d');
    this.width=this.width==undefined || this.width==0 ?500:this.width;
    this.height=this.height==undefined || this.height==0 ?400:this.height;
    canvas.width = this.width;
    canvas.height = this.height;
    //ctx?.clearRect(0, 0, canvas.width, canvas.height);
    ctx?.translate(10, 20);
    window.addEventListener('resize', () => {
      canvas.width = this.width;
      canvas.height = this.height;
      if (ctx != null) {
        //ctx?.clearRect(0, 0, canvas.width, canvas.height);
        ctx?.translate(10, 20)
        this.BindCanvasElement(xmldoc, ctx);
      }
    });


    if (ctx != null) {
      this.BindCanvasElement(xmldoc, ctx);
    }
  } 



  private BindCanvasElement(xmldoc: Document, ctx: CanvasRenderingContext2D) {
    for (let index = 0; index < xmldoc.getElementsByTagName("DataList")[0]?.children.length; index++) {
      let canvasX: any = xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[0].value;
      let canvasY: any = xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[1].value;
      let canvasText: string = xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[9].value;
      let fontsize: number = parseInt(xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[3].value);
      let font: string = xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[2].value;
      fontsize = fontsize + 3.5;
      let canvasBold: string = xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[4].value == '1' ? 'bold' : '';
      canvasBold = canvasBold.concat(xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[5].value == '1' ? ' italic' : '');
      canvasBold = canvasBold.trim();
      let color: string = xmldoc.getElementsByTagName("DataList")[0].children[index].attributes[6].value;
      ctx.font = "" + canvasBold + " " + fontsize + "px " + font + "";
      ctx.fillStyle = color;
      ctx.fillText(canvasText, canvasX, canvasY);
    }
  }
}
