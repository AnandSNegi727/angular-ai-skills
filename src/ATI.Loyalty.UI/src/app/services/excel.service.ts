import { Injectable } from '@angular/core';
import * as XLSX from 'xlsx';
const EXCEL_TYPE = 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8';
const EXCEL_EXTENSION = '.xlsx';

@Injectable({
  providedIn: 'root'
})
export class ExcelService {
  header: any[][] = [];
  constructor() { }
  ExportExcel(json: any[], excelFileName: string): void {
    //Had to create a new workbook and then add the header
    const workbook = XLSX.utils.book_new();
    for (let index = 0; index < json.length; index++) {
      const outboundWorksheet: XLSX.WorkSheet = XLSX.utils.json_to_sheet(json[index]);
      XLSX.utils.sheet_add_aoa(outboundWorksheet, this.Getheader(json[index]));//TODO
      //Starting in the second row to avoid overriding and skipping headers
      XLSX.utils.sheet_add_json(outboundWorksheet, json[index], { origin: 'A2', skipHeader: true });
      XLSX.utils.book_append_sheet(workbook, outboundWorksheet, 'Sheet' + (index + 1));//TODO
    }
    const excelBuffer: any = XLSX.writeFile(workbook, excelFileName);
  }
  //TODO:
  private Getheader(data: any): any[][] {
    if (data[0].OutletType != null) {
      this.header = [
        ['Id','Outletype', 'Description', 'Active', 'External', 'Freeplay','Add/Update']
      ];
    }
    return this.header;
  }
}
