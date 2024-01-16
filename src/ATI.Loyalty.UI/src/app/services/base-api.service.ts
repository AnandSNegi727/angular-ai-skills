import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

export abstract class BaseApiService {
  readonly apiUrl: string;
  private readonly http: HttpClient;

  constructor(apiUrl: string, httpClient: HttpClient) {
    this.apiUrl = apiUrl;
    this.http = httpClient;
  }

  /**
   * Gets full api url (hostname and actual api path like GET /api/samples)
   */
  get apiUrlFull() {
    return `${environment.web_api_url}/api/${environment.web_api_version}/${this.apiUrl}`;
  }

  /**
   * Gets full eapi url (hostname and actual api path like GET /api/v1/ConfigurationSettings)
   */
  get eapiUrlFull() {
    return `${environment.web_eapi_url}/api/${environment.web_api_version}/ConfigurationSettings`;
  }

  /**
   * Gets all items from restfull api like GET /api/samples
   * @returns an array of objects observable
   */
  getAll<T>(path: string = ''): Observable<T[]> {
    return this.http.get(`${this.apiUrlFull}${path}`) as Observable<T[]>;
  }

  /**
   * Gets all items from restfull api like GET /api/v1/ConfigurationSettings
   * @returns an array of objects observable
   */
  getAllApplicationSetting<T>(path: string = ''): Observable<T[]> {
    return this.http.get(`${this.eapiUrlFull}${path}`) as Observable<T[]>;
  }

  getAllStack<T>(path: string = ''): Observable<T[]> {
    return this.http.get(`${this.apiUrlFull}${path}`) as Observable<T[]>;
    //https://localhost:44304/api/v1/Stacks

  }

  /**
   * Gets an object by id like GET /api/samples/1
   * @returns single object observablce
   */
  getById<T>(id: string | number): Observable<T> {
    return this.http.get(`${this.apiUrlFull}/${id}`) as Observable<T>;
  }

  /**
   * Posts an object to api like POST /api/samples
   * @returns observable of post result
   */
  post<T>(obj: T) {
    return this.http.post(`${this.apiUrlFull}`, obj);
  }

  /**
   * Deletes an object by id like DELETE /api/samples/1
   * @returns observable of delete result
   */
  deleteById<T>(id: string | number) {
    return this.http.delete(`${this.apiUrlFull}/${id}`);
  }

  /**
   * Updates an object like PUT /api/samples
   * @returns observable of update result
   */
  put<T>(obj: T) {
    return this.http.put(`${this.apiUrlFull}`, obj);
  }

  /**
   * Updates an object like PUT /api/samples
   * @returns observable of update result
   */
   updateApplicationSetting<T>(obj: T) {
    return this.http.put(`${this.eapiUrlFull}`, obj);
  }
}
