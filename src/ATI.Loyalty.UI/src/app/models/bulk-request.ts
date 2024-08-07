export class BulkRequest {
  Requests: BulkOperationRequest[] = [];
}

export class BulkOperationRequest {
  Url: string = '';
  Body: object | undefined;
  Method: string | undefined;
  Id:string='';
  Headers:any;
  DependsOn:any[];
}
export enum HttpMethod {
  //
  // Summary:
  //     "Get"
  Get,
  //
  // Summary:
  //     "Delete"
  Delete,
  //
  // Summary:
  //     "Patch"
  Patch,
  //
  // Summary:
  //     "Post"
  Post,
  //
  // Summary:
  //     "Put"
  Put
}
