import { ComponentFixture, TestBed, waitForAsync } from '@angular/core/testing';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
import { RewardRuleListComponent } from './rewardRuleList.component';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { AuthService } from '@aristocrat/components/auth';
import { of } from 'rxjs';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { ExcelService } from '../../services/excel.service';
class MockAuthService {
  isLoggedIn = jasmine.createSpy().and.returnValue(true);
  getUser = jasmine.createSpy().and.returnValue(of({ name: 'Test User' }));
}
describe('RewardRuleListComponent', () => {
  let component: RewardRuleListComponent;
  let fixture: ComponentFixture<RewardRuleListComponent>;

  beforeEach(waitForAsync(() => {
    TestBed.configureTestingModule({
      declarations: [RewardRuleListComponent],
      imports: [
        HttpClientTestingModule,
        MatSnackBarModule
      ],
      providers: [ExcelService,
        { provide: AuthService, useClass: MockAuthService }
      ],
      schemas: [CUSTOM_ELEMENTS_SCHEMA] 
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(RewardRuleListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
