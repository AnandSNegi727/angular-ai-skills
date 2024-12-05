import { BucketExpirationRule } from './bucket-expiration-rule';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('BucketExpirationRule', () => {
  it('should create an instance', () => {
    expect(new BucketExpirationRule()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new BucketExpirationRule();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.BUCKETEXPIRATIONRULE)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new BucketExpirationRule();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.BUCKETEXPIRATIONRULE)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation:any= worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;
    expect(validationmodel.E2.type).toEqual('list');
    expect(validationmodel.E2.error).toEqual('Please select valid value from dropdown');
  });

  it('TestProcessData', () => {
    let bulkData:any[]=[];
    let filterSecondOrderData:any[]=[];
    let ImportdataProcess: any;
    let bulkRequest: BulkRequest=new BulkRequest();
    let bulkOperationRequest: BulkOperationRequest[] = [];
    bulkRequest.Requests=bulkOperationRequest;
    let datajson:any;
    datajson = DummyData();
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 1, 'SheetName': Configuiconstant.BUCKETEXPIRATIONRULE });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new BucketExpirationRule();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new BucketExpirationRule();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{
      "BalanceExpirationRuleId": 1,
            "BalanceExpirationRuleName": "Test_Tier_Expiration_Rule",
            "ExpirationRuleTypeId": 4,
            "BucketViewId": 101,
            "Value": "5",
            "TimePeriodId": null,
            "IsActive": false,
            "ExpirationSchedule": {
                "ExpirationScheduleId": 48,
                "BalanceExpirationRuleId": 1,
                "ScheduleTypeID": 2,
                "ScheduleDate": null,
                "ScheduleTime": "01:00:00",
                "Value": null,
                "TimePeriodId": null,
                "ScheduleMonth": null,
                "Frequency": 1,
                "ScheduleTypeName": "DailyFrequency",
                "Extensions": []
            },
            "ExpirationBucketSeeding": null,
            "ExecutionDTO": "2024-08-20T05:49:05.2809159-07:00",
            "Status": "P",
            "BucketViewDisplayName": "Tier Points",
            "ExpirationRuleTypeName": "NumberOfTrips",
            "Extensions": [] },
      {
        "BalanceExpirationRuleId": 2,
            "BalanceExpirationRuleName": "TierExpire_Sah",
            "ExpirationRuleTypeId": 2,
            "BucketViewId": 101,
            "Value": "10",
            "TimePeriodId": 4,
            "IsActive": false,
            "ExpirationSchedule": {
                "ExpirationScheduleId": 2,
                "BalanceExpirationRuleId": 2,
                "ScheduleTypeID": 2,
                "ScheduleDate": null,
                "ScheduleTime": "01:00:00",
                "Value": null,
                "TimePeriodId": null,
                "ScheduleMonth": null,
                "Frequency": 1,
                "ScheduleTypeName": "DailyFrequency",
                "Extensions": []
            },
            "ExpirationBucketSeeding": null,
            "ExecutionDTO": "2023-08-01T01:09:03.4819536-07:00",
            "Status": "P",
            "BucketViewDisplayName": "Tier Points",
            "ExpirationRuleTypeName": "Rolling",
            "Extensions": []}    
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(2);
  });

  it('GetSheduleMonthByName', () => {
    let expectedRowCount:number=103;
    let d1 = new BucketExpirationRule();
  
    let v1=d1.GetSheduleMonthByName('December');
    expect(v1).toEqual(12);
  });

  it('MapAPIResponse_TimePeriodId', () => {
    let expectedRowCount:number=103;
    let d1 = new BucketExpirationRule();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[
      {
        "BalanceExpirationRuleId": 2,
            "BalanceExpirationRuleName": "TierExpire_Sah",
            "ExpirationRuleTypeId": 2,
            "BucketViewId": 101,
            "Value": "10",
            "TimePeriodId": 1,
            "IsActive": false,
            "ExpirationSchedule": {
                "ExpirationScheduleId": 2,
                "BalanceExpirationRuleId": 2,
                "ScheduleTypeID": 2,
                "ScheduleDate": null,
                "ScheduleTime": "01:00:00",
                "Value": null,
                "TimePeriodId": null,
                "ScheduleMonth": null,
                "Frequency": 1,
                "ScheduleTypeName": "DailyFrequency",
                "Extensions": []
            },
            "ExpirationBucketSeeding": null,
            "ExecutionDTO": "2023-08-01T01:09:03.4819536-07:00",
            "Status": "P",
            "BucketViewDisplayName": "Tier Points",
            "ExpirationRuleTypeName": "Rolling",
            "Extensions": []}    
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse_TimePeriodId', () => {
    let expectedRowCount:number=103;
    let d1 = new BucketExpirationRule();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[
      {
        "BalanceExpirationRuleId": 2,
            "BalanceExpirationRuleName": "TierExpire_Sah",
            "ExpirationRuleTypeId": 2,
            "BucketViewId": 101,
            "Value": "10",
            "TimePeriodId": 2,
            "IsActive": false,
            "ExpirationSchedule": {
                "ExpirationScheduleId": 2,
                "BalanceExpirationRuleId": 2,
                "ScheduleTypeID": 2,
                "ScheduleDate": null,
                "ScheduleTime": "01:00:00",
                "Value": null,
                "TimePeriodId": null,
                "ScheduleMonth": null,
                "Frequency": 1,
                "ScheduleTypeName": "DailyFrequency",
                "Extensions": []
            },
            "ExpirationBucketSeeding": null,
            "ExecutionDTO": "2023-08-01T01:09:03.4819536-07:00",
            "Status": "P",
            "BucketViewDisplayName": "Tier Points",
            "ExpirationRuleTypeName": "Rolling",
            "Extensions": []}  ,
            {
              "BalanceExpirationRuleId": 2,
                  "BalanceExpirationRuleName": "TierExpire_Sah",
                  "ExpirationRuleTypeId": 2,
                  "BucketViewId": 101,
                  "Value": "10",
                  "TimePeriodId": 5,
                  "IsActive": false,
                  "ExpirationSchedule": {
                      "ExpirationScheduleId": 2,
                      "BalanceExpirationRuleId": 2,
                      "ScheduleTypeID": 2,
                      "ScheduleDate": null,
                      "ScheduleTime": "01:00:00",
                      "Value": null,
                      "TimePeriodId": null,
                      "ScheduleMonth": null,
                      "Frequency": 1,
                      "ScheduleTypeName": "DailyFrequency",
                      "Extensions": []
                  },
                  "ExpirationBucketSeeding": null,
                  "ExecutionDTO": "2023-08-01T01:09:03.4819536-07:00",
                  "Status": "P",
                  "BucketViewDisplayName": "Tier Points",
                  "ExpirationRuleTypeName": "Rolling",
                  "Extensions": []}  ,
                  {
                    "BalanceExpirationRuleId": 2,
                        "BalanceExpirationRuleName": "TierExpire_Sah",
                        "ExpirationRuleTypeId": 2,
                        "BucketViewId": 101,
                        "Value": "10",
                        "TimePeriodId": 3,
                        "IsActive": false,
                        "ExpirationSchedule": {
                            "ExpirationScheduleId": 2,
                            "BalanceExpirationRuleId": 2,
                            "ScheduleTypeID": 2,
                            "ScheduleDate": null,
                            "ScheduleTime": "01:00:00",
                            "Value": null,
                            "TimePeriodId": null,
                            "ScheduleMonth": null,
                            "Frequency": 1,
                            "ScheduleTypeName": "DailyFrequency",
                            "Extensions": []
                        },
                        "ExpirationBucketSeeding": null,
                        "ExecutionDTO": "2023-08-01T01:09:03.4819536-07:00",
                        "Status": "P",
                        "BucketViewDisplayName": "Tier Points",
                        "ExpirationRuleTypeName": "Rolling",
                        "Extensions": []},
                        {
                          "BalanceExpirationRuleId": 2,
                              "BalanceExpirationRuleName": "TierExpire_Sah",
                              "ExpirationRuleTypeId": 2,
                              "BucketViewId": 101,
                              "Value": "10",
                              "TimePeriodId": 3,
                              "IsActive": false,
                              "ExpirationSchedule": {
                                  "ExpirationScheduleId": 2,
                                  "BalanceExpirationRuleId": 2,
                                  "ScheduleTypeID": 2,
                                  "ScheduleDate": null,
                                  "ScheduleTime": "01:00:00",
                                  "Value": null,
                                  "TimePeriodId": null,
                                  "ScheduleMonth": null,
                                  "Frequency": 1,
                                  "ScheduleTypeName": "Fixed",
                                  "Extensions": []
                              },
                              "ExpirationBucketSeeding": null,
                              "ExecutionDTO": "2023-08-01T01:09:03.4819536-07:00",
                              "Status": "P",
                              "BucketViewDisplayName": "Tier Points",
                              "ExpirationRuleTypeName": "Rolling",
                              "Extensions": []},

                              {
                                "BalanceExpirationRuleId": 2,
                                    "BalanceExpirationRuleName": "TierExpire_Sah",
                                    "ExpirationRuleTypeId": 2,
                                    "BucketViewId": 101,
                                    "Value": "10",
                                    "TimePeriodId": 3,
                                    "IsActive": false,
                                    "ExpirationSchedule": {
                                        "ExpirationScheduleId": 2,
                                        "BalanceExpirationRuleId": 2,
                                        "ScheduleTypeID": 2,
                                        "ScheduleDate": null,
                                        "ScheduleTime": "01:00:00",
                                        "Value": null,
                                        "TimePeriodId": null,
                                        "ScheduleMonth": null,
                                        "Frequency": 1,
                                        "ScheduleTypeName": "WeeklyFrequency",
                                        "Extensions": []
                                    },
                                    "ExpirationBucketSeeding": null,
                                    "ExecutionDTO": "2023-08-01T01:09:03.4819536-07:00",
                                    "Status": "P",
                                    "BucketViewDisplayName": "Tier Points",
                                    "ExpirationRuleTypeName": "Rolling",
                                    "Extensions": []},

                                    {
                                      "BalanceExpirationRuleId": 2,
                                          "BalanceExpirationRuleName": "TierExpire_Sah",
                                          "ExpirationRuleTypeId": 2,
                                          "BucketViewId": 101,
                                          "Value": "10",
                                          "TimePeriodId": 3,
                                          "IsActive": false,
                                          "ExpirationSchedule": {
                                              "ExpirationScheduleId": 2,
                                              "BalanceExpirationRuleId": 2,
                                              "ScheduleTypeID": 2,
                                              "ScheduleDate": null,
                                              "ScheduleTime": "01:00:00",
                                              "Value": null,
                                              "TimePeriodId": null,
                                              "ScheduleMonth": null,
                                              "Frequency": 1,
                                              "ScheduleTypeName": "MonthlyFrequency",
                                              "Extensions": []
                                          },
                                          "ExpirationBucketSeeding": null,
                                          "ExecutionDTO": "2023-08-01T01:09:03.4819536-07:00",
                                          "Status": "P",
                                          "BucketViewDisplayName": "Tier Points",
                                          "ExpirationRuleTypeName": "Rolling",
                                          "Extensions": []},

                                          {
                                            "BalanceExpirationRuleId": 2,
                                                "BalanceExpirationRuleName": "TierExpire_Sah",
                                                "ExpirationRuleTypeId": 2,
                                                "BucketViewId": 101,
                                                "Value": "10",
                                                "TimePeriodId": 3,
                                                "IsActive": false,
                                                "ExpirationSchedule": {
                                                    "ExpirationScheduleId": 2,
                                                    "BalanceExpirationRuleId": 2,
                                                    "ScheduleTypeID": 2,
                                                    "ScheduleDate": null,
                                                    "ScheduleTime": "01:00:00",
                                                    "Value": null,
                                                    "TimePeriodId": null,
                                                    "ScheduleMonth": null,
                                                    "Frequency": 1,
                                                    "ScheduleTypeName": "Yearly",
                                                    "Extensions": []
                                                },
                                                "ExpirationBucketSeeding": null,
                                                "ExecutionDTO": "2023-08-01T01:09:03.4819536-07:00",
                                                "Status": "P",
                                                "BucketViewDisplayName": "Tier Points",
                                                "ExpirationRuleTypeName": "Rolling",
                                                "Extensions": []}
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toBeGreaterThan(0);
  });

  function DummyData():any
  {
    return [{
     Id: '', 'Add/Update': true, 'Expiration Rule Name': '', 'Bucket view': '', 'Rule Type': '', 'Value': '', 'Time Period': '', 'Schedule Type': '',
      'Expiration Date': '', 'Start/Expiration Time': '', 'Frequency': '', 'Month': '', 'Month Day': '', 'Week Day': '', 'Active': '', 'ExpirationScheduleId': ''
    }];
  }

});
