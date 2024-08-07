import { Component, Input } from '@angular/core';
import { IFileUploadConfig } from '@aristocrat/components/molecules/file-uploader';
import * as XLSX from 'xlsx';
import { HttpClient } from '@angular/common/http';
import { CompService } from 'src/app/services/comp.service';
import { AuthService } from '@aristocrat/components/auth';
@Component({
  selector: 'app-update-configuration',
  templateUrl: './update-configuration.component.html',
  styleUrls: ['./update-configuration.component.css']
})
 export class UpdateConfigurationComponent {
  fileUploaderConfig:IFileUploadConfig = {
    backgroundColor:"#17a2b8",
    fileUploadText:"Select",
    seperatorText:"",
    supportedFiles:".xlsx",
    supportedFileText:"Excel File(.xlsx)",
    uploadBtnText:"Upload",
    borderColor:"#17a2b8",
    isExtended:true
  };
uploadedFile:File;
fileList:any;
arrayBuffer:any;
isFileUploading: boolean = false;
getCompButtonName:string="Get Comps"

constructor(httpClient:HttpClient,private compService:CompService,private authService:AuthService){

}

  handleFileUploaderEvents(event:any)
  {
    this.isFileUploading=true;
    console.log(this.isFileUploading);
    console.log('before setting file');
    this.uploadedFile=event[0];
    console.log('after setting file');
    console.log(this.isFileUploading);
    if(this.uploadedFile)
    {
      this.readFile();
    }
    else
    this.isFileUploading=false;
  }

  private readFile()
  {
    this.fileUploaderConfig.fileUploadText = this.uploadedFile.name;
    let fileReader = new FileReader();    
    fileReader.readAsArrayBuffer(this.uploadedFile);     
    fileReader.onload = (e) => {    
        this.arrayBuffer = fileReader.result;    
        var data = new Uint8Array(this.arrayBuffer);    
        var arr = new Array();    
        for(var i = 0; i != data.length; ++i) arr[i] = String.fromCharCode(data[i]);    
        var bstr = arr.join("");    
        var workbook = XLSX.read(bstr, {type:"binary"});    
        var first_sheet_name = workbook.SheetNames[0];    
        var worksheet = workbook.Sheets[first_sheet_name];    
        console.log(XLSX.utils.sheet_to_json(worksheet,{raw:true}));    
          var arraylist = XLSX.utils.sheet_to_json(worksheet,{raw:true});     
              this.fileList = [];    
              console.log(this.fileList)
              this.isFileUploading=false;
}
  }

logOutIDS()
{
  this.authService.signout();
}
getComps()
{
  this.compService.getCompItems()
  .subscribe( (res:any)=> {

    console.log(res);

  });
}

}