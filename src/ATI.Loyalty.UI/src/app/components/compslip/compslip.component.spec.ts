import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CompslipComponent } from './compslip.component';
import { MatFormFieldModule } from '@angular/material/form-field';
import { FormsModule } from '@angular/forms';
import { ATButtonModule } from '@aristocrat/components/atoms/button';
import { MatInputModule } from '@angular/material/input';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';

describe('CompslipComponent', () => {
  let component: CompslipComponent;
  let fixture: ComponentFixture<CompslipComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [CompslipComponent],
      imports:[MatFormFieldModule,MatInputModule,ATButtonModule,FormsModule,BrowserAnimationsModule]
    });
    fixture = TestBed.createComponent(CompslipComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
