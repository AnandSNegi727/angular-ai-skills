import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RewardruleformComponent } from './rewardruleform.component';

describe('RewardruleformComponent', () => {
  let component: RewardruleformComponent;
  let fixture: ComponentFixture<RewardruleformComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [RewardruleformComponent]
    });
    fixture = TestBed.createComponent(RewardruleformComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
