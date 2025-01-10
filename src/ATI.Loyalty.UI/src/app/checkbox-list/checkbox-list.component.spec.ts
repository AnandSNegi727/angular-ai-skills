import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CheckboxListComponent } from './checkbox-list.component';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { FormsModule } from '@angular/forms';

describe('CheckboxListComponent', () => {
  let component: CheckboxListComponent;
  let fixture: ComponentFixture<CheckboxListComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [CheckboxListComponent],
      imports:[MatCheckboxModule,FormsModule]
    });
    fixture = TestBed.createComponent(CheckboxListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
  it('Check Uncheck All', () => {
    component.items=[{label:'test',isChecked:true}];
    component.isMasterSelect=true;
    component.checkUncheckAll()
    expect(component).toBeTruthy();
  });
  it('Is All Selected', () => {
    component.items=[{label:'test',isChecked:true},{label:'test1',isChecked:true}];
    component.isAllSelected()
    expect(component).toBeTruthy();
  });

});
