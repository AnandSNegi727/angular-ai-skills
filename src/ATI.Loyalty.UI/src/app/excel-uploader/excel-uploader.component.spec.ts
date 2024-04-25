import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ExcelUploaderComponent } from './excel-uploader.component';

describe('ExcelUploaderComponent', () => {
  let component: ExcelUploaderComponent;
  let fixture: ComponentFixture<ExcelUploaderComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [ExcelUploaderComponent]
    });
    fixture = TestBed.createComponent(ExcelUploaderComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
