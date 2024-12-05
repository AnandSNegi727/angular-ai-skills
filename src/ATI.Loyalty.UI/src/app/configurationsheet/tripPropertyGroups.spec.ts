import * as Excel from 'exceljs';
import { TripPropertyGroups } from './tripPropertyGroups';
import * as jsonConfigListData from 'src/assets/configurationlist.json';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('TripPropertyGroups', () => {

  let tripPropertyGroups: TripPropertyGroups;
  let workbook: Excel.Workbook;
  let worksheet: Excel.Worksheet;
  let datajson: any;
  let confgiList: any;

  beforeEach(() => {
    tripPropertyGroups = new TripPropertyGroups();
    workbook = new Excel.Workbook();
    worksheet = workbook.addWorksheet('sheet1');
    confgiList = jsonConfigListData;
    datajson = DummyData();
    tripPropertyGroups.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.TRIPPROPERTYGROUPSHEETNAME);
  });

  function DummyData(): any {
    return [{
      Id: '11', 'Add/Update': true, 'Group Name': 'testgroup', 'Description': 'testing', 'Active': true, 'Corp Props': 'PROP2, P7'
    }];
  }

  it('TestInstanceCreation', () => {
    expect(new TripPropertyGroups()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    const expectedRowCount = 103;
    tripPropertyGroups.AddBlankRow(worksheet, datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    if (worksheet) {
      worksheet.addRows(datajson);
      tripPropertyGroups.ApplyValidation(worksheet);
      let worksheetwithvalidation: any = worksheet;
      let validationModel: any = worksheetwithvalidation.dataValidations.model;
      expect(validationModel.E2.type).toEqual('list');
    } else {
      throw new Error('Worksheet is undefined');
    }
  });

  it('TestProcessData', () => {
    const bulkData = [{ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.TRIPPROPERTYGROUPSHEETNAME }];
    const bulkRequest = new BulkRequest();
    const bulkOperationRequest: BulkOperationRequest[] = [];
    bulkRequest.Requests = bulkOperationRequest;
    const importDataProcess = bulkData;
    tripPropertyGroups.ProcessData(bulkData, 0, bulkData, importDataProcess, bulkRequest);
    expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('TestMapAPIResponse', () => {
    let apiData = DummyGetApiResponse();
    let mappedData = tripPropertyGroups.MapAPIResponse(apiData);
    expect(mappedData.length).toBeGreaterThan(0);
  });

  function DummyGetApiResponse(): any {
    return [{
      "ID": 1,
            "Name": "Property 1",
            "Description": "Property 1",
            "CreatedBy": null,
            "UpdatedBy": null,
            "CreatedDate": "0001-01-01T00:00:00",
            "UpdatedDate": "0001-01-01T00:00:00",
            "PropertyGroupsProperties": [
                {
                    "PropertyId": 1,
                    "PropertyName": "Property 1",
                    "CorpProp": "E4",
                    "PropertyGroupId": 1,
                    "PropCode": "PROP1"
                }
            ],
            "Active": true,
            "TransactionPropertyGroupID": 1,
            "IsDefault": false,
            "TripTypeID": 0,
            "IsAutoConfig": false,
            "Extensions": []
    }];
  }

});
