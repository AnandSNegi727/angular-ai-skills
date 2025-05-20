import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RewardruleComponent } from './rewardrule.component';

describe('RewardruleComponent', () => {
  let component: RewardruleComponent;
  let fixture: ComponentFixture<RewardruleComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [RewardruleComponent]
    });
    fixture = TestBed.createComponent(RewardruleComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
