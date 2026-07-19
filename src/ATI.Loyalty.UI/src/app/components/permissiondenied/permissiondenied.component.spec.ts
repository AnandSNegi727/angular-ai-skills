/* tslint:disable:no-unused-variable */
import { ComponentFixture, TestBed, waitForAsync } from '@angular/core/testing';
import { ATFooterModule } from '@aristocrat/components/organisms/shell/footer';

import { PermissiondeniedComponent } from './permissiondenied.component';
import { AuthService } from '@aristocrat/components/auth';
import { of } from 'rxjs';
import { MatIconModule } from '@angular/material/icon';
class MockAuthService {
  isLoggedIn = jasmine.createSpy().and.returnValue(true);
  getUser = jasmine.createSpy().and.returnValue(of({ name: 'Test User' }));
}
describe('PermissiondeniedComponent', () => {
  let component: PermissiondeniedComponent;
  let fixture: ComponentFixture<PermissiondeniedComponent>;

  beforeEach(waitForAsync(() => {
    TestBed.configureTestingModule({
      imports: [
        MatIconModule,
        ATFooterModule
      ],
      declarations: [PermissiondeniedComponent],
       providers: [
        { provide: AuthService, useClass: MockAuthService }
      ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PermissiondeniedComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
