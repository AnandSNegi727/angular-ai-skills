import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MultiplierscreenComponent } from './multiplierscreen.component';

describe('MultiplierscreenComponent', () => {
  let component: MultiplierscreenComponent;
  let fixture: ComponentFixture<MultiplierscreenComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [MultiplierscreenComponent]
    });
    fixture = TestBed.createComponent(MultiplierscreenComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
