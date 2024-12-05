import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { AppComponent } from './app.component';
import { AuthService } from '@aristocrat/components/auth';

describe('AppComponent', () => {
  let component: AppComponent;
  let fixture: ComponentFixture<AppComponent>;

  beforeEach(() => {
    const Dummy_BulkOperationService = jasmine.createSpyObj('AuthService', ['verifyAuthentication', 'notifyOtherTabs','signout','logoutFromOtherApp']);    
    TestBed.configureTestingModule({    
    imports: [RouterTestingModule],
    declarations: [AppComponent],
    providers:[{provide:AuthService,useValue: Dummy_BulkOperationService}]    
})
    fixture = TestBed.createComponent(AppComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
});

  it('should create the app', () => {  
    expect(component).toBeTruthy();
  });  

  it('HandleLogout', () => {  
    component.handleLogout(false);
    expect(component).toBeTruthy();
  });  
});
