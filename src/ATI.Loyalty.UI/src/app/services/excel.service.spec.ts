import { fakeAsync, TestBed, tick } from '@angular/core/testing';

import { ExcelService } from './excel.service';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { HttpClient } from '@angular/common/http';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationService } from './bulk-operation.service';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { Observable } from 'rxjs';
import { ExcelDataValidationHelper } from '../helpers/ExcelDataValidationHelper';

describe('ExcelService', () => {
  let service: ExcelService;
  let Mock_BulkOperationservice: jasmine.SpyObj<BulkOperationService>;
  let httpClient: HttpClient;
  let httpTestingController: HttpTestingController;
  beforeEach(() => {
    const Dummy_BulkOperationService = jasmine.createSpyObj('BulkOperationService', ['BulkOperationProcess', 'GetBulkOperationDetail']);
    const Mock_ExcelDataValidationHelper = jasmine.createSpyObj('ExcelDataValidationHelper', ['SnackbarOpen']);
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule, MatSnackBarModule, BrowserAnimationsModule],
      providers: [ExcelService, { provide: BulkOperationService, useValue: Dummy_BulkOperationService },
        { provide: ExcelDataValidationHelper, useValue: Mock_ExcelDataValidationHelper },],
      teardown: { destroyAfterEach: false }
    });
    httpClient = TestBed.inject(HttpClient);
    httpTestingController = TestBed.inject(HttpTestingController);
    service = TestBed.inject(ExcelService);
    Mock_BulkOperationservice = TestBed.inject(BulkOperationService) as jasmine.SpyObj<BulkOperationService>;
    service.exhelper = Mock_ExcelDataValidationHelper;

    service.errorList = [
      { requestcorelationid: '123', errormessge: 'Error message 1' },
      { requestcorelationid: '456', errormessge: 'Error message 2' }
    ];
    service.importdataCache = [
      {
        Data: [
          { CorrelationId: '123', someOtherField: 'data1' },
          { CorrelationId: '789', someOtherField: 'data2' }
        ]
      },
      {
        Data: [
          { CorrelationId: '456', someOtherField: 'data3' },
          { CorrelationId: '123', someOtherField: 'data4' }
        ]
      }
    ];


  });

  it('TestInstanceCreation', () => {
    expect(service).toBeTruthy();
  });
  it('TestBulkOperationProcess_SecondOrderData_Success', fakeAsync(() => {
    const bulkid_observable =GetDummyBulkID();
    Mock_BulkOperationservice.BulkOperationProcess.and.returnValue(bulkid_observable)
    const success_observable = new Observable<any>(observer => {
      // This is the logic that will be executed when the observable is subscribed to.
      let dummysuccessresponse: any = {
        "success": true,
        "correlationId": "4e466354-bc54-4355-acd7-24a477d6ee3e",
        "errors": null,
        "result": {
          "modelType": "BulkOperationGetStatusResult",
          "single": {
            "responses": [
              {
                "id": "600474ae-f394-4c88-a248-408a01eedf62",
                "status": 200,
                "headers": {
                  "content-type": "application/json; charset=utf-8"
                },
                "body": {
                  "BulkId": "600474ae-f394-4c88-a248-408a01eedf62",
                  "BulkStatus": "Done"
                }
              },
              {
                "id": "c8036c19-344a-4ea9-b691-794ac9694211",
                "status": 200,
                "headers": {
                  "content-type": "application/json"
                },
                "body": {
                  "CorrelationId": "190f7a28-5d37-45bb-ab9e-18c36ca349bd",
                  "IsSuccess": true,
                  "ModelType": "System.Int64",
                  "Result": 0
                }
              }
            ]
          },
          "indexedPage": null
        }
      }
      observer.next(dummysuccessresponse);
      observer.complete();
    });
    Mock_BulkOperationservice.GetBulkOperationDetail.and.returnValue(success_observable)
    let datajson: any = DummyData();
    let bulkData: any[] = [];
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.COUNTDOWNSHEETNAME });
    service.BulkOperationProcess(bulkData);
    tick(5000)
    expect(service.errorList.length).toEqual(0);
  }));
  it('TestBulkOperationProcess_SecondOrderData_Failure', fakeAsync(() => {
    const bulkid_observable = GetDummyBulkID();
    Mock_BulkOperationservice.BulkOperationProcess.and.returnValue(bulkid_observable)
    const failure_observable = new Observable<any>(observer => {
      // This is the logic that will be executed when the observable is subscribed to.
      let dummyfailureresponse: any = {
        "success": true,
        "correlationId": "a30b7d27-527e-4f92-b78e-c40e1a31b2f2",
        "errors": null,
        "result": {
          "modelType": "BulkOperationGetStatusResult",
          "single": {
            "responses": [
              {
                "id": "7de66db6-01fd-4ed5-97e6-949d74639ef7",
                "status": 200,
                "headers": {
                  "content-type": "application/json; charset=utf-8"
                },
                "body": {
                  "BulkId": "7de66db6-01fd-4ed5-97e6-949d74639ef7",
                  "BulkStatus": "Done"
                }
              },
              {
                "id": "d10f07f4-2087-483b-8929-40977637c2d1",
                "status": 400,
                "headers": {
                  "content-type": "application/json; charset=utf-8"
                },
                "body": {
                  "httpStatusForResponse": 400,
                  "success": false,
                  "correlationId": "77fea01e-46ef-497a-b1ea-b54c1a836ed2",
                  "errors": [
                    {
                      "httpStatus": 400,
                      "errorCode": "EB000101",
                      "message": "Invalid Tier, Please provide a valid Tier.",
                      "detail": "d10f07f4-2087-483b-8929-40977637c2d1",
                      "errorInfoUrl": null
                    }
                  ],
                  "result": {
                    "modelType": "String",
                    "single": ""
                  }
                }
              }
            ]
          },
          "indexedPage": null
        }
      }
      observer.next(dummyfailureresponse);
      observer.complete();
    });
    Mock_BulkOperationservice.GetBulkOperationDetail.and.returnValue(failure_observable)
    let datajson: any = DummyData();
    let bulkData: any[] = [];
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.COUNTDOWNSHEETNAME });
    service.BulkOperationProcess(bulkData);
    tick(5000)
    expect(service.errorList.length).toEqual(1);
  }));


  it('TestBulkOperationProcess_FirstOrder_Success', fakeAsync(() => {
    const bulkid_observable =GetDummyBulkID();
    Mock_BulkOperationservice.BulkOperationProcess.and.returnValue(bulkid_observable)
    const success_observable = new Observable<any>(observer => {
      // This is the logic that will be executed when the observable is subscribed to.
      let dummysuccessresponse: any = {
        "success": true,
        "correlationId": "4e466354-bc54-4355-acd7-24a477d6ee3e",
        "errors": null,
        "result": {
          "modelType": "BulkOperationGetStatusResult",
          "single": {
            "responses": [
              {
                "id": "600474ae-f394-4c88-a248-408a01eedf62",
                "status": 200,
                "headers": {
                  "content-type": "application/json; charset=utf-8"
                },
                "body": {
                  "BulkId": "600474ae-f394-4c88-a248-408a01eedf62",
                  "BulkStatus": "Done"
                }
              },
              {
                "id": "c8036c19-344a-4ea9-b691-794ac9694211",
                "status": 200,
                "headers": {
                  "content-type": "application/json"
                },
                "body": {
                  "CorrelationId": "190f7a28-5d37-45bb-ab9e-18c36ca349bd",
                  "IsSuccess": true,
                  "ModelType": "System.Int64",
                  "Result": 0
                }
              }
            ]
          },
          "indexedPage": null
        }
      }
      observer.next(dummysuccessresponse);
      observer.complete();
    });
    Mock_BulkOperationservice.GetBulkOperationDetail.and.returnValue(success_observable)
    let datajson: any = DummyData();
    let bulkData: any[] = [];
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 1, 'SheetName': Configuiconstant.PROPERTY });
    service.BulkOperationProcess(bulkData);
    tick(5000)
    expect(service.errorList.length).toEqual(0);
  }));
  it('TestBulkOperationProcess_FirstOrder_Failure', fakeAsync(() => {
    const bulkid_observable = GetDummyBulkID();
    Mock_BulkOperationservice.BulkOperationProcess.and.returnValue(bulkid_observable)
    const failure_observable = new Observable<any>(observer => {
      // This is the logic that will be executed when the observable is subscribed to.
      let dummyfailureresponse: any = {
        "success": true,
        "correlationId": "a30b7d27-527e-4f92-b78e-c40e1a31b2f2",
        "errors": null,
        "result": {
          "modelType": "BulkOperationGetStatusResult",
          "single": {
            "responses": [
              {
                "id": "7de66db6-01fd-4ed5-97e6-949d74639ef7",
                "status": 200,
                "headers": {
                  "content-type": "application/json; charset=utf-8"
                },
                "body": {
                  "BulkId": "7de66db6-01fd-4ed5-97e6-949d74639ef7",
                  "BulkStatus": "Done"
                }
              },
              {
                "id": "d10f07f4-2087-483b-8929-40977637c2d1",
                "status": 400,
                "headers": {
                  "content-type": "application/json; charset=utf-8"
                },
                "body": {
                  "httpStatusForResponse": 400,
                  "success": false,
                  "correlationId": "77fea01e-46ef-497a-b1ea-b54c1a836ed2",
                  "errors": [
                    {
                      "httpStatus": 400,
                      "errorCode": "EB000101",
                      "message": "Invalid Tier, Please provide a valid Tier.",
                      "detail": "d10f07f4-2087-483b-8929-40977637c2d1",
                      "errorInfoUrl": null
                    }
                  ],
                  "result": {
                    "modelType": "String",
                    "single": ""
                  }
                }
              }
            ]
          },
          "indexedPage": null
        }
      }
      observer.next(dummyfailureresponse);
      observer.complete();
    });
    Mock_BulkOperationservice.GetBulkOperationDetail.and.returnValue(failure_observable)
    let datajson: any = DummyData();
    let bulkData: any[] = [];
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 1, 'SheetName': Configuiconstant.PROPERTY });
    service.BulkOperationProcess(bulkData);
    tick(5000)
    expect(service.errorList.length).toEqual(1);
  }));

  it('TestBulkOperationProcess_Third_Success', fakeAsync(() => {
    const bulkid_observable =GetDummyBulkID();
    Mock_BulkOperationservice.BulkOperationProcess.and.returnValue(bulkid_observable)
    const success_observable = new Observable<any>(observer => {
      // This is the logic that will be executed when the observable is subscribed to.
      let dummysuccessresponse: any = {
        "success": true,
        "correlationId": "4e466354-bc54-4355-acd7-24a477d6ee3e",
        "errors": null,
        "result": {
          "modelType": "BulkOperationGetStatusResult",
          "single": {
            "responses": [
              {
                "id": "600474ae-f394-4c88-a248-408a01eedf62",
                "status": 200,
                "headers": {
                  "content-type": "application/json; charset=utf-8"
                },
                "body": {
                  "BulkId": "600474ae-f394-4c88-a248-408a01eedf62",
                  "BulkStatus": "Done"
                }
              },
              {
                "id": "c8036c19-344a-4ea9-b691-794ac9694211",
                "status": 200,
                "headers": {
                  "content-type": "application/json"
                },
                "body": {
                  "CorrelationId": "190f7a28-5d37-45bb-ab9e-18c36ca349bd",
                  "IsSuccess": true,
                  "ModelType": "System.Int64",
                  "Result": 0
                }
              }
            ]
          },
          "indexedPage": null
        }
      }
      observer.next(dummysuccessresponse);
      observer.complete();
    });
    Mock_BulkOperationservice.GetBulkOperationDetail.and.returnValue(success_observable)
    let datajson: any = DummyData();
    let bulkData: any[] = [];
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 3, 'SheetName': Configuiconstant.PROPERTY });
    service.BulkOperationProcess(bulkData);
    tick(5000)
    expect(service.errorList.length).toEqual(0);
  }));
  it('TestBulkOperationProcess_Third_Failure', fakeAsync(() => {
    const bulkid_observable = GetDummyBulkID();
    Mock_BulkOperationservice.BulkOperationProcess.and.returnValue(bulkid_observable)
    const failure_observable = new Observable<any>(observer => {
      // This is the logic that will be executed when the observable is subscribed to.
      let dummyfailureresponse: any = {
        "success": true,
        "correlationId": "a30b7d27-527e-4f92-b78e-c40e1a31b2f2",
        "errors": null,
        "result": {
          "modelType": "BulkOperationGetStatusResult",
          "single": {
            "responses": [
              {
                "id": "7de66db6-01fd-4ed5-97e6-949d74639ef7",
                "status": 200,
                "headers": {
                  "content-type": "application/json; charset=utf-8"
                },
                "body": {
                  "BulkId": "7de66db6-01fd-4ed5-97e6-949d74639ef7",
                  "BulkStatus": "Done"
                }
              },
              {
                "id": "d10f07f4-2087-483b-8929-40977637c2d1",
                "status": 400,
                "headers": {
                  "content-type": "application/json; charset=utf-8"
                },
                "body": {
                  "httpStatusForResponse": 400,
                  "success": false,
                  "correlationId": "77fea01e-46ef-497a-b1ea-b54c1a836ed2",
                  "errors": [
                    {
                      "httpStatus": 400,
                      "errorCode": "EB000101",
                      "message": "Invalid Tier, Please provide a valid Tier.",
                      "detail": "d10f07f4-2087-483b-8929-40977637c2d1",
                      "errorInfoUrl": null
                    }
                  ],
                  "result": {
                    "modelType": "String",
                    "single": ""
                  }
                }
              }
            ]
          },
          "indexedPage": null
        }
      }
      observer.next(dummyfailureresponse);
      observer.complete();
    });
    Mock_BulkOperationservice.GetBulkOperationDetail.and.returnValue(failure_observable)
    let datajson: any = DummyData();
    let bulkData: any[] = [];
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 3, 'SheetName': Configuiconstant.PROPERTY });
    service.BulkOperationProcess(bulkData);
    tick(5000)
    expect(service.errorList.length).toEqual(1);
  }));

  it('TestBulkOperationProcess_Fourth_Success', fakeAsync(() => {
    const bulkid_observable =GetDummyBulkID();
    Mock_BulkOperationservice.BulkOperationProcess.and.returnValue(bulkid_observable)
    const success_observable = new Observable<any>(observer => {
      // This is the logic that will be executed when the observable is subscribed to.
      let dummysuccessresponse: any = {
        "success": true,
        "correlationId": "4e466354-bc54-4355-acd7-24a477d6ee3e",
        "errors": null,
        "result": {
          "modelType": "BulkOperationGetStatusResult",
          "single": {
            "responses": [
              {
                "id": "600474ae-f394-4c88-a248-408a01eedf62",
                "status": 200,
                "headers": {
                  "content-type": "application/json; charset=utf-8"
                },
                "body": {
                  "BulkId": "600474ae-f394-4c88-a248-408a01eedf62",
                  "BulkStatus": "Done"
                }
              },
              {
                "id": "c8036c19-344a-4ea9-b691-794ac9694211",
                "status": 200,
                "headers": {
                  "content-type": "application/json"
                },
                "body": {
                  "CorrelationId": "190f7a28-5d37-45bb-ab9e-18c36ca349bd",
                  "IsSuccess": true,
                  "ModelType": "System.Int64",
                  "Result": 0
                }
              }
            ]
          },
          "indexedPage": null
        }
      }
      observer.next(dummysuccessresponse);
      observer.complete();
    });
    Mock_BulkOperationservice.GetBulkOperationDetail.and.returnValue(success_observable)
    let datajson: any = DummyData();
    let bulkData: any[] = [];
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 4, 'SheetName': Configuiconstant.PROPERTY });
    service.BulkOperationProcess(bulkData);
    tick(5000)
    expect(service.errorList.length).toEqual(0);
  }));
  it('TestBulkOperationProcess_Fourth_Failure', fakeAsync(() => {
    const bulkid_observable = GetDummyBulkID();
    Mock_BulkOperationservice.BulkOperationProcess.and.returnValue(bulkid_observable)
    const failure_observable = new Observable<any>(observer => {
      // This is the logic that will be executed when the observable is subscribed to.
      let dummyfailureresponse: any = {
        "success": true,
        "correlationId": "a30b7d27-527e-4f92-b78e-c40e1a31b2f2",
        "errors": null,
        "result": {
          "modelType": "BulkOperationGetStatusResult",
          "single": {
            "responses": [
              {
                "id": "7de66db6-01fd-4ed5-97e6-949d74639ef7",
                "status": 200,
                "headers": {
                  "content-type": "application/json; charset=utf-8"
                },
                "body": {
                  "BulkId": "7de66db6-01fd-4ed5-97e6-949d74639ef7",
                  "BulkStatus": "Done"
                }
              },
              {
                "id": "d10f07f4-2087-483b-8929-40977637c2d1",
                "status": 400,
                "headers": {
                  "content-type": "application/json; charset=utf-8"
                },
                "body": {
                  "httpStatusForResponse": 400,
                  "success": false,
                  "correlationId": "77fea01e-46ef-497a-b1ea-b54c1a836ed2",
                  "errors": [
                    {
                      "httpStatus": 400,
                      "errorCode": "EB000101",
                      "message": "Invalid Tier, Please provide a valid Tier.",
                      "detail": "d10f07f4-2087-483b-8929-40977637c2d1",
                      "errorInfoUrl": null
                    }
                  ],
                  "result": {
                    "modelType": "String",
                    "single": ""
                  }
                }
              }
            ]
          },
          "indexedPage": null
        }
      }
      observer.next(dummyfailureresponse);
      observer.complete();
    });
    Mock_BulkOperationservice.GetBulkOperationDetail.and.returnValue(failure_observable)
    let datajson: any = DummyData();
    let bulkData: any[] = [];
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 4, 'SheetName': Configuiconstant.PROPERTY });
    service.BulkOperationProcess(bulkData);
    tick(5000)
    expect(service.errorList.length).toEqual(1);
  }));

  it('TestBulkOperationProcess_Fifth_Success', fakeAsync(() => {
    const bulkid_observable =GetDummyBulkID();
    Mock_BulkOperationservice.BulkOperationProcess.and.returnValue(bulkid_observable)
    const success_observable = new Observable<any>(observer => {
      // This is the logic that will be executed when the observable is subscribed to.
      let dummysuccessresponse: any = {
        "success": true,
        "correlationId": "4e466354-bc54-4355-acd7-24a477d6ee3e",
        "errors": null,
        "result": {
          "modelType": "BulkOperationGetStatusResult",
          "single": {
            "responses": [
              {
                "id": "600474ae-f394-4c88-a248-408a01eedf62",
                "status": 200,
                "headers": {
                  "content-type": "application/json; charset=utf-8"
                },
                "body": {
                  "BulkId": "600474ae-f394-4c88-a248-408a01eedf62",
                  "BulkStatus": "Done"
                }
              },
              {
                "id": "c8036c19-344a-4ea9-b691-794ac9694211",
                "status": 200,
                "headers": {
                  "content-type": "application/json"
                },
                "body": {
                  "CorrelationId": "190f7a28-5d37-45bb-ab9e-18c36ca349bd",
                  "IsSuccess": true,
                  "ModelType": "System.Int64",
                  "Result": 0
                }
              }
            ]
          },
          "indexedPage": null
        }
      }
      observer.next(dummysuccessresponse);
      observer.complete();
    });
    Mock_BulkOperationservice.GetBulkOperationDetail.and.returnValue(success_observable)
    let datajson: any = DummyData();
    let bulkData: any[] = [];
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 5, 'SheetName': Configuiconstant.PROPERTY });
    service.BulkOperationProcess(bulkData);
    tick(5000)
    expect(service.errorList.length).toEqual(0);
  }));


  it('should update importdataCache and call ExportExcelUsingLib when errors are found', () => {
    // Spy on the ExportExcelUsingLib method to check if it's called
    spyOn(service, 'ExportExcelUsingLib');

    // Call the method
    service.ExportErrorExcel();

    // Verify the modifications to importdataCache
    expect(service.importdataCache[0].Data[0][Configuiconstant.EXCELERRORCOLUMN]).toBe('Error message 1');
    expect(service.importdataCache[1].Data[0][Configuiconstant.EXCELERRORCOLUMN]).toBe('Error message 2');

    // Verify that the CorrelationId is deleted
    expect(service.importdataCache[0].Data[0].CorrelationId).toBeUndefined();
    expect(service.importdataCache[1].Data[0].CorrelationId).toBeUndefined();

    // Verify that ExportExcelUsingLib was called with the correct arguments
    expect(service.ExportExcelUsingLib).toHaveBeenCalledWith(service.importdataCache, true);
  });

  function DummyData(): any {
    return [{
      Id: '1', 'Add/Update': true, 'PropertyCode': 'PS', 'Tier': 'Copper', 'Game Type': 'BG',
      'Subgame Type': 'PL', 'Meter Denom': '1', 'Subgame Denom': '2', 'Coin In': '3', 'Balance Earned': '4',
      'AccountId': 'Comps', Active: 'true'
    }];
  }
  function GetDummyBulkID():Observable<any>
  {
    return new Observable<any>(observer => {
      // This is the logic that will be executed when the observable is subscribed to.
      let dummy_getbulkid_result: any = {
        "success": true,
        "correlationId": "190f7a28-5d37-45bb-ab9e-18c36ca349bd",
        "errors": null,
        "result": {
          "modelType": "BulkResponse",
          "single": {
            "responses": [
              {
                "id": "600474ae-f394-4c88-a248-408a01eedf62",
                "status": 200,
                "headers": {
                  "content-type": "application/json; charset=utf-8"
                },
                "body": {
                  "bulkId": "600474ae-f394-4c88-a248-408a01eedf62",
                  "status": "queued"
                }
              }
            ]
          },
          "indexedPage": null
        }
      }
      observer.next(dummy_getbulkid_result);
      observer.complete();
    });
  }
});


