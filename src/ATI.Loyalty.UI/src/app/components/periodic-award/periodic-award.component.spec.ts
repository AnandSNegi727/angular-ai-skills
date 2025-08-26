import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PeriodicAwardComponent } from './periodic-award.component';

describe('PeriodicAwardComponent', () => {
  let component: PeriodicAwardComponent;
  let fixture: ComponentFixture<PeriodicAwardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PeriodicAwardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PeriodicAwardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
