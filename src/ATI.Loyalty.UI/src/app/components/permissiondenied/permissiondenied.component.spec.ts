/* tslint:disable:no-unused-variable */
import { async, ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { DebugElement } from '@angular/core';

import { PermissiondeniedComponent } from './permissiondenied.component';

describe('PermissiondeniedComponent', () => {
  let component: PermissiondeniedComponent;
  let fixture: ComponentFixture<PermissiondeniedComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PermissiondeniedComponent ]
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
