import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BucketearningComponent } from './bucketearning.component';

describe('BucketearningComponent', () => {
  let component: BucketearningComponent;
  let fixture: ComponentFixture<BucketearningComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BucketearningComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(BucketearningComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
