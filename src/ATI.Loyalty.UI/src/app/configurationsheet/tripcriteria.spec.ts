import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';
import { TripCriteria } from './tripcriteria'; 

describe('TripCriteria', () => {
    it('should create an instance', () => {
      expect(new TripCriteria()).toBeTruthy();
    });

    it('TestAddBlankRow', () => {
        let expectedRowCount:number=103;
        let d1 = new TripCriteria();
        const workbook = new Excel.Workbook();
        let worksheet: Excel.Worksheet;
        let datajson:any;
        let confgiList: any = jsonConfigListData;
        datajson=DummyData();
        worksheet = workbook.addWorksheet('sheet1');
        d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.TRIPCRITERIASHEETNAME)
        d1.AddBlankRow(worksheet,datajson);
        expect(worksheet.rowCount).toEqual(expectedRowCount);
      });

      it('TestApplyValidation', () => {
        let d1 = new TripCriteria();
        const workbook = new Excel.Workbook();
        let worksheet: Excel.Worksheet;
        let datajson:any;
        let confgiList: any = jsonConfigListData;
        datajson=DummyData();
        worksheet = workbook.addWorksheet('sheet1');
        d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.TRIPCRITERIASHEETNAME)
        worksheet.addRows(datajson);
        d1.ApplyValidation(worksheet);
        let worksheetwithvalidation:any= worksheet;
        let validationmodel: any = worksheetwithvalidation.dataValidations.model;   
        expect(worksheetwithvalidation.orderNo).toEqual(1);
      });

      it('TestProcessData', () => {
        let bulkData:any[]=[];
        let filterSecondOrderData:any[]=[];
        let ImportdataProcess: any;
        let bulkRequest: BulkRequest=new BulkRequest();
        let bulkOperationRequest: BulkOperationRequest[] = [];
        bulkRequest.Requests=bulkOperationRequest;
        let datajson:any;
        datajson = [{
          Id: '1', 'Add/Update': true, 'Trip Name': '', 'Trip Description': '', 'Trip Type': '', 'Country': '', 'State/Province': '', 'City': ''
        },
        {
          Id: '2', 'Add/Update': true, 'Trip Name': '', 'Trip Description': '', 'Trip Type': '', 'Country': 'USA', 'State/Province': 'test1', 'City': 'test1'
        }
      ];
        bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.TRIPCRITERIASHEETNAME });
        ImportdataProcess=filterSecondOrderData=bulkData;
        let compiteminstance = new TripCriteria();
        compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
         expect(bulkRequest.Requests.length).toBeGreaterThan(0);
      });

      it('MapAPIResponse', () => {
        let expectedRowCount:number=103;
        let d1 = new TripCriteria();
        const workbook = new Excel.Workbook();
        let worksheet: Excel.Worksheet;
        let datajson:any;
        let confgiList: any = jsonConfigListData;
        datajson=[{
            "TripDefinitionID": 1,
            "TripDefinitionName": "Local1",
            "TripDefinitionDescription": "Local@#",
            "TripTypeName": "Local",
            "Country": null,
            "States": [],
            "Cities": [],
            "CreatedBy": null,
            "UpdatedBy": null,
            "CreatedDate": "0001-01-01T00:00:00",
            "UpdatedDate": "0001-01-01T00:00:00",
            "IsAutoConfig": false,
            "Extensions": [] } ,
            
            {"TripDefinitionID": 13,
            "TripDefinitionName": "Trip_Yanks",
            "TripDefinitionDescription": "Trip_Yanks",
            "TripTypeName": "Local",
            "Country": {
                "CountryCodeId": 253,
                "CountryCodeMasterID": 0,
                "CountryCode": null,
                "CountryName": "United States",
                "Active": false,
                "CreatedBy": null,
                "UpdatedBy": null,
                "CreatedDate": "0001-01-01T00:00:00",
                "UpdatedDate": "0001-01-01T00:00:00"
            },
            "States": [
                {
                    "StateCodeID": 785,
                    "StateCode": null,
                    "StateCodeDesc": "Alabama",
                    "Active": false,
                    "CreatedBy": null,
                    "UpdatedBy": null,
                    "CreatedDate": "0001-01-01T00:00:00",
                    "UpdatedDate": "0001-01-01T00:00:00"
                }
            ],
            "Cities": [
                {
                    "CityCodeID": 450186,
                    "CityCode": null,
                    "CityCodeDesc": "Akron",
                    "Active": false,
                    "StateCodeID": 0,
                    "CreatedBy": null,
                    "UpdatedBy": null,
                    "CreatedDate": "0001-01-01T00:00:00",
                    "UpdatedDate": "0001-01-01T00:00:00"
                }
            ],
            "CreatedBy": null,
            "UpdatedBy": null,
            "CreatedDate": "0001-01-01T00:00:00",
            "UpdatedDate": "0001-01-01T00:00:00",
            "IsAutoConfig": false,
            "Extensions": []},

            {
              "TripDefinitionID": 1,
              "TripDefinitionName": "Local1",
              "TripDefinitionDescription": "Local@#",
              "TripTypeName": "Local",
              "Country": 'USA',
              "States": [],
              "Cities": [],
              "CreatedBy": null,
              "UpdatedBy": null,
              "CreatedDate": "0001-01-01T00:00:00",
              "UpdatedDate": "0001-01-01T00:00:00",
              "IsAutoConfig": false,
              "Extensions": [] }
        ];
        worksheet = workbook.addWorksheet('sheet1'); 
        let v1=d1.MapAPIResponse(datajson);
        expect(v1.length).toBeGreaterThan(0);
      });

      function DummyData():any
      {
        return [{
          Id: '1', 'Add/Update': true, 'Trip Name': '', 'Trip Description': '', 'Trip Type': '', 'Country': '', 'State/Province': '', 'City': ''
        }];
      }
});