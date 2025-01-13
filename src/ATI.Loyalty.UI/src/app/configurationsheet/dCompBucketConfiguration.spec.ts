import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';
import { DCompBucketConfiguration } from './dCompBucketConfiguration';


describe('DCompBucketConfiguration', () => {

  let dCompBucketConfiguration: DCompBucketConfiguration;
  let workbook: Excel.Workbook;
  let worksheet: Excel.Worksheet;
  let datajson: any;
  let confgiList: any;

  beforeEach(() => {
    dCompBucketConfiguration = new DCompBucketConfiguration();
    workbook = new Excel.Workbook();
    worksheet = workbook.addWorksheet('sheet1');
    confgiList = jsonConfigListData;
    datajson = DummyData();
    dCompBucketConfiguration.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.DCOMPBUCKETCONFIGURATION);
  });

  function DummyData(): any {
    return [{
      Id: '161', 'Add/Update': true, 'Bucket View': 'Dcomps', 'ADT Range Group': 'global',
      'Calculation Basis': 'Local', 'Calculation Type': 'Average'
    }];
  }
  function DummyGetApiResponse(): any {
    return [{
      "BucketViewID": 161,
      "BucketViewDisplayName": "Dcomps",
      "ADTRangeGroupName": "global",
      "ADTRangeGroupID": 1,
      "CalculationBasis": "L",
      "CalculationType": "S",
      "Extensions": []
    },
    {
      "BucketViewID": 161,
      "BucketViewDisplayName": "Dcomps",
      "ADTRangeGroupName": "global",
      "ADTRangeGroupID": 1,
      "CalculationBasis": "R",
      "CalculationType": "S",
      "Extensions": []
    },
    {
      "BucketViewID": 161,
      "BucketViewDisplayName": "Dcomps",
      "ADTRangeGroupName": "global",
      "ADTRangeGroupID": 1,
      "CalculationBasis": "G",
      "CalculationType": "S",
      "Extensions": []
    },
    {
      "BucketViewID": 161,
      "BucketViewDisplayName": "Dcomps",
      "ADTRangeGroupName": "global",
      "ADTRangeGroupID": 1,
      "CalculationBasis": "A",
      "CalculationType": "S",
      "Extensions": []
    }
  ];
  }

  it('TestInstanceCreation', () => {
    expect(new DCompBucketConfiguration()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    const expectedRowCount = 103;
    dCompBucketConfiguration.AddBlankRow(worksheet, datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    if (worksheet) {
      worksheet.addRows(datajson);
      dCompBucketConfiguration.ApplyValidation(worksheet);
      let worksheetwithvalidation: any = worksheet;
      let validationModel: any = worksheetwithvalidation.dataValidations.model;
      expect(validationModel.E2.type).toEqual('list');
      expect(validationModel.F2.type).toEqual('list');
    } else {
      throw new Error('Worksheet is undefined');
    }
  });

  it('TestProcessData', () => {
    const bulkData = [{ 'Data': [{
      Id: '161', 'Add/Update': true, 'Bucket View': 'Dcomps', 'ADT Range Group': 'global',
      'Calculation Basis': 'Local', 'Calculation Type': 'Average'
    },
    {
      Id: '161', 'Add/Update': true, 'Bucket View': 'Dcomps', 'ADT Range Group': 'global',
      'Calculation Basis': 'Regional', 'Calculation Type': 'Average'
    },
    {
      Id: '161', 'Add/Update': true, 'Bucket View': 'Dcomps', 'ADT Range Group': 'global',
      'Calculation Basis': 'Global', 'Calculation Type': 'Average'
    },
    {
      Id: '161', 'Add/Update': true, 'Bucket View': 'Dcomps', 'ADT Range Group': 'global',
      'Calculation Basis': 'Standard', 'Calculation Type': 'Average'
    },
    
    
  ], 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.DCOMPBUCKETCONFIGURATION }];
    const bulkRequest = new BulkRequest();
    const bulkOperationRequest: BulkOperationRequest[] = [];
    bulkRequest.Requests = bulkOperationRequest;
    const importDataProcess = bulkData;
    dCompBucketConfiguration.ProcessData(bulkData, 0, bulkData, importDataProcess, bulkRequest);
    expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('TestMapAPIResponse', () => {
    let apiData = DummyGetApiResponse();
    let mappedData = dCompBucketConfiguration.MapAPIResponse(apiData);
    expect(mappedData.length).toBeGreaterThan(0);
  });
});
