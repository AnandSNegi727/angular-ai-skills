import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CompslipComponent } from './compslip.component';

describe('CompslipComponent', () => {
  let component: CompslipComponent;
  let fixture: ComponentFixture<CompslipComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [CompslipComponent]
    });
    fixture = TestBed.createComponent(CompslipComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
