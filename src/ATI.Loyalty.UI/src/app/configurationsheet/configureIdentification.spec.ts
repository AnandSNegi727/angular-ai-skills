import * as Excel from 'exceljs';
import { ConfigureIdentification } from './configureIdentification';
import * as jsonConfigListData from 'src/assets/configurationlist.json';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('ConfigureIdentification', () => {

  let configIdentification: ConfigureIdentification;
  let workbook: Excel.Workbook;
  let worksheet: Excel.Worksheet;
  let datajson: any;
  let confgiList: any;

  beforeEach(() => {
    configIdentification = new ConfigureIdentification();
    workbook = new Excel.Workbook();
    worksheet = workbook.addWorksheet('sheet1');
    confgiList = jsonConfigListData;
    datajson = DummyData();
    configIdentification.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.CONFIGUREIDENTIFICATION);
  });

  function DummyData(): any {
    return [{
      Id: '8', 'Add/Update': true, 'Identification Type': 'Alien Registration','ID Number': 'Optional', 'Date Of Birth': 'Optional', 'Expiration Date': 'Required', 'Country': 'Not Visible',
      'State': 'Required', 'Nationality': 'Not Visible', 'Gender': 'Required'
    }];
  }

  function DummyGetApiResponse(): any {
    return [{
      "IdentifcationTypeId": 3, "IdentificationTypeName": "Social Security", "IdentificationAttributes":
        [{ "FieldName": "ID Number", "FieldValue": 1 },
        { "FieldName": "Date of Birth", "FieldValue": 1 },
        { "FieldName": "Expiration Date", "FieldValue": 1 },
        { "FieldName": "Country", "FieldValue": 1 },
        { "FieldName": "State", "FieldValue": 1 },
        { "FieldName": "Nationality", "FieldValue": 1 },
        { "FieldName": "Gender", "FieldValue": 1 }],
      "Extensions": []
    }];
  }

  it('TestInstanceCreation', () => {
    expect(new ConfigureIdentification()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    const expectedRowCount = 103;
    configIdentification.AddBlankRow(worksheet, datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    if (worksheet) {
      worksheet.addRows(datajson);
      configIdentification.ApplyValidation(worksheet);
      let worksheetwithvalidation: any = worksheet;
      let validationModel: any = worksheetwithvalidation.dataValidations.model;
      expect(validationModel.D2.type).toEqual('list');
      expect(validationModel.E2.type).toEqual('list');
      expect(validationModel.F2.type).toEqual('list');
      expect(validationModel.G2.type).toEqual('list');
      expect(validationModel.H2.type).toEqual('list');
      expect(validationModel.I2.type).toEqual('list');
      expect(validationModel.J2.type).toEqual('list');
    } else {
      throw new Error('Worksheet is undefined');
    }
  });

  it('TestProcessData', () => {
    const bulkData = [{ 'Data': datajson, 'DataCount': 1, 'Order': 1, 'SheetName': Configuiconstant.CONFIGUREIDENTIFICATION }];
    const bulkRequest = new BulkRequest();
    const bulkOperationRequest: BulkOperationRequest[] = [];
    bulkRequest.Requests = bulkOperationRequest;
    const importDataProcess = bulkData;
    configIdentification.ProcessData(bulkData, 0, bulkData, importDataProcess, bulkRequest);
    expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('TestMapAPIResponse', () => {
    let apiData = DummyGetApiResponse();
    let mappedData=configIdentification.MapAPIResponse(apiData);
    expect(mappedData.length).toBeGreaterThan(0);
  });

});
