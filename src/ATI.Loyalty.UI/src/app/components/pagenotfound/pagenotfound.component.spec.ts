/* tslint:disable:no-unused-variable */
import { ComponentFixture, TestBed, waitForAsync } from '@angular/core/testing';
import { ATFooterModule } from '@aristocrat/components/organisms/shell/footer';
import { AuthService } from '@aristocrat/components/auth';
import { of } from 'rxjs';
import { MatIconModule } from '@angular/material/icon';
import { PageNotFoundComponent } from './pagenotfound.component';
class MockAuthService {
  isLoggedIn = jasmine.createSpy().and.returnValue(true);
  getUser = jasmine.createSpy().and.returnValue(of({ name: 'Test User' }));
}
describe('PageNotFoundComponent', () => {
  let component: PageNotFoundComponent;
  let fixture: ComponentFixture<PageNotFoundComponent>;

  beforeEach(waitForAsync(() => {
    TestBed.configureTestingModule({
      imports: [
        MatIconModule,
        ATFooterModule
      ],
      declarations: [PageNotFoundComponent],
       providers: [
        { provide: AuthService, useClass: MockAuthService }
      ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PageNotFoundComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
