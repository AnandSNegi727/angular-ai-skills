import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { AppComponent } from './app.component';
import { AuthService } from '@aristocrat/components/auth';
import { of } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import { SnackbarService } from '@aristocrat/components/services/snackbar';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
import { ATStorageService } from '@aristocrat/components/services/storage';
import { WebappHeartbeatService } from './services/webapp-heartbeat.service';
const translateServiceMock = {
  instant: (key: string) => key,
  get: (key: string) => ({
    subscribe: (fn: (value: any) => void) => fn(key),
  }),
};
const mockSnackbarService = {
  openSnackbar: jasmine.createSpy('openSnackbar'),
};
const mockStorageService = {
  ls: {
    deleteItem: jasmine.createSpy('deleteItem'),
  }
};
const mockWebappHeartbeatService = {
  start: jasmine.createSpy('start'),
  stop: jasmine.createSpy('stop'),
};
describe('AppComponent', () => {
  let component: AppComponent;
  let fixture: ComponentFixture<AppComponent>;

  beforeEach(() => { 
    const authservicemock = jasmine.createSpyObj('AuthService', ['verifyAuthentication', 'notifyOtherTabs','signout', 'clearSessionTimeout', 'setUserDetails', 'isAuthenticated']);   
    authservicemock.isAuthenticated.and.returnValue(true);
    authservicemock.logoutFromOtherApp=of();
    authservicemock.manager = { removeUser: jasmine.createSpy('removeUser').and.returnValue(Promise.resolve()), events: { addUserSignedOut: jasmine.createSpy('addUserSignedOut'), addAccessTokenExpired: jasmine.createSpy('addAccessTokenExpired'), addSilentRenewError: jasmine.createSpy('addSilentRenewError') } };

    TestBed.configureTestingModule({    
    imports: [RouterTestingModule],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
    declarations: [AppComponent],
      providers: [{ provide: AuthService, useValue: authservicemock }, { provide: TranslateService, useValue: translateServiceMock },
        { provide: SnackbarService, useValue: mockSnackbarService }, { provide: ATStorageService, useValue: mockStorageService },
        { provide: WebappHeartbeatService, useValue: mockWebappHeartbeatService }]    
})
    fixture = TestBed.createComponent(AppComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
});

  it('should create the app', () => {  
    component.ngOnInit();
    expect(component).toBeTruthy();
  });  

  it('HandleLogout', () => {  
    component.handleLogout();
    expect(component).toBeTruthy();
  });  
});
