import { ComponentFixture, TestBed, tick } from '@angular/core/testing';

import { RewardRuleCriteriaComponent } from './reward-rule-criteria.component';
import { of } from 'rxjs';
import { ReactiveFormsModule } from '@angular/forms';
import { RewardruleService } from '../../services/rewardrule.service';

describe('RewardRuleCriteriaComponent', () => {
  let comp: RewardRuleCriteriaComponent;
  let fixture: ComponentFixture<RewardRuleCriteriaComponent>;
  let mockService: any;

  const mockCriteriaResponse = {
    result: {
      single: [{
        category: 'CatA',
        categoryDetails: [
          { name: 'BucketAmount', displayName: 'BucketAmount', controlType: 'TextBox', datatype: 'Int', dataValue: null, controlSortOrder: 1 },
          { name: 'BucketAmount', displayName: 'BucketAmount', controlType: 'TextBox', datatype: 'Int', dataValue: null, controlSortOrder: 2 },
          { name: 'Category', displayName: 'Category', controlType: 'DropDown', datatype: 'String', dataValue: [{ UniqueID: 'A', Value: 'A' }, { UniqueID: 'B', Value: 'B' }], controlSortOrder: 1 }
        ]
      }]
    }
  };
 /* let component: RewardRuleCriteriaComponent;
  let fixture: ComponentFixture<RewardRuleCriteriaComponent>;*/

  beforeEach(async () => {
    mockService = jasmine.createSpyObj(['GetRewardRuleCriteria', 'putRewardRule']);
    mockService.GetRewardRuleCriteria.and.returnValue(of(mockCriteriaResponse));
    mockService.putRewardRule.and.returnValue(of({ result: { single: [{ right: 'SUCCESS' }] } }));

    await TestBed.configureTestingModule({
      imports: [ReactiveFormsModule],
      declarations: [RewardRuleCriteriaComponent],
      providers: [{ provide: RewardruleService, useValue: mockService }]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RewardRuleCriteriaComponent);
    comp = fixture.componentInstance;
    fixture.detectChanges();
    tick();
  });

  it('should initialize and build form', () => {
    spyOn(comp, 'groupControlsAndBuildForm').and.callThrough();
    comp.ngOnInit();
    expect(comp.groupControlsAndBuildForm).toHaveBeenCalled();
    expect(Object.keys(comp.categoryForm.controls).length).toBeGreaterThan(0);
  });

  /*it('should create', () => {
    expect(component).toBeTruthy();
  });*/
});
