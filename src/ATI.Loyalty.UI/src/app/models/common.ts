export interface BaseResponse<T> {
  success: boolean;
  correlationId: string;
  errors: Error[];
  result: T;
}

export interface IndexedPage {
  [key: string]: any;
}

export interface Extension {
  name: string;
  type: string;
  value: any;
}

export interface Error {
  httpStatus: number;
  responseCode: number;
  errorCode: string;
  message: string;
  detail: string;
  errorInfoUrl: any;
}
