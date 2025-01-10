import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { AppComponent } from './app.component';
import { AuthService } from '@aristocrat/components/auth';
import { of } from 'rxjs';

describe('AppComponent', () => {
  let component: AppComponent;
  let fixture: ComponentFixture<AppComponent>;

  beforeEach(() => { 
    const authservicemock = jasmine.createSpyObj('AuthService', ['verifyAuthentication', 'notifyOtherTabs','signout','logoutFromOtherApp']);   
    authservicemock.logoutFromOtherApp=of();

    TestBed.configureTestingModule({    
    imports: [RouterTestingModule],
    declarations: [AppComponent],
    providers:[{provide:AuthService,useValue: authservicemock}]    
})
    fixture = TestBed.createComponent(AppComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
});

  it('should create the app', () => {  
    component.ngOnInIt();
    expect(component).toBeTruthy();
  });  

  it('HandleLogout', () => {  
    component.handleLogout(false);
    expect(component).toBeTruthy();
  });  
});
