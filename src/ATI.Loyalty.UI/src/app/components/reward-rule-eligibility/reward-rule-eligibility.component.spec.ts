import { ComponentFixture, TestBed, fakeAsync, tick } from '@angular/core/testing';
import { RewardRuleEligibilityComponent } from './reward-rule-eligibility.component';
import { Router } from '@angular/router';
import { RewardruleService } from '../../services/rewardrule.service';
import { AuthService } from '@aristocrat/components/auth';
import { ExternalService } from '../../services/external.service';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { FormBuilder, ReactiveFormsModule, AbstractControl, FormControl } from '@angular/forms';
import { of, throwError } from 'rxjs';
import { DatePipe } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';

describe('RewardRuleEligibilityComponent', () => {
  let component: RewardRuleEligibilityComponent;
  let fixture: ComponentFixture<RewardRuleEligibilityComponent>;
  const mockRouter = { navigate: jasmine.createSpy('navigate') };
  const mockRewardRuleService = {
    GetRewardRuleCriteria: jasmine.createSpy(),
    GetEnrollmentOtherConfiguration: jasmine.createSpy(),
    isEditOrCopyModeEnable: jasmine.createSpy().and.returnValue(false)
  };
  const mockAuthService = { signout: jasmine.createSpy('signout') };
  const mockHelper = {
    getDefaultErrorSnabarConfig: jasmine.createSpy().and.returnValue({}),
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [RewardRuleEligibilityComponent],
      imports: [ReactiveFormsModule],
      providers: [
        FormBuilder,
        DatePipe,
        { provide: Router, useValue: mockRouter },
        { provide: RewardruleService, useValue: mockRewardRuleService },
        { provide: AuthService, useValue: mockAuthService },
        { provide: ExternalService, useValue: {} },
        { provide: RewardRuleHelper, useValue: mockHelper }
      ],
      schemas: [CUSTOM_ELEMENTS_SCHEMA]
    }).compileComponents();
  });

  beforeEach(() => {
    mockRewardRuleService.GetRewardRuleCriteria.and.returnValue(of({ result: { single: [] } }));
    mockRewardRuleService.GetEnrollmentOtherConfiguration.and.returnValue(of({ Result: [] }));

    fixture = TestBed.createComponent(RewardRuleEligibilityComponent);
    component = fixture.componentInstance;
    component.dropdownOriginalLists = {
      'gender': [
        { UniqueID: 'M', Value: 'Male' },
        { UniqueID: 'F', Value: 'Female' }
      ]
    };

    component.groupedEligibilityDetails = [
      {
        displayName: 'Gender',
        controls: [
          {
            controlName: 'gender',
            config: { list: [] },
            controlType: 'DropDown'
          }
        ]
      },
      {
        displayName: 'TripCount',
        controls: [
          { controlName: 'tripCount_1', controlType: 'TextBox', config: { placeholder: '' } },
          { controlName: 'tripCount_2', controlType: 'DateTime', config: { placeholder: '' } }
        ]
      },
      {
        displayName: 'Age',
        controls: [
          { controlName: 'age_1', controlType: 'TextBox', config: {} },
          { controlName: 'age_2', controlType: 'TextBox', config: {} }
        ]
      }
    ];

    component.eligibilityForm = new FormBuilder().group({
      'tripCount_1': [''],
      'tripCount_2': [''],
      'age_1': [''],
      'age_2': [''],
      'gender': ['']
    });

    component.operatorValues = [
      { UniqueID: '=', Value: 'equals to' },
      { UniqueID: 'in between', Value: 'in between' },
      { UniqueID: 'Select date range', Value: 'Select date range' }
    ];

    component.operatorSelectionMap = new Map();
    component.minimumEnrollmentAge = 18;
    component.checkedDisplayNamesInOrder = [];
    component.selectedDisplayNames = new Set();
    component.eligibilityWithUniqueDisplayNames = [
      {
        category: { id: 1, title: 'Category1' },
        uniqueDisplayNames: [
          { label: 'Age', isChecked: false },
          { label: 'Gender', isChecked: false }
        ]
      }
    ];

    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should set errorSnackbarConfig on init', () => {
    component.ngOnInit();
    expect(component.errorSnackbarConfig).toEqual({});
  });

  it('should call getEligibilityControls and getEnrollmentOtherConfiguration on init', () => {
    spyOn(component, 'getEligibilityControls');
    spyOn(component, 'getEnrollmentOtherConfiguration');
    component.ngOnInit();
    expect(component.getEligibilityControls).toHaveBeenCalled();
    expect(component.getEnrollmentOtherConfiguration).toHaveBeenCalled();
  });

  it('should set minimumEnrollmentAge from API', fakeAsync(() => {
    const mockResponse = { Result: [{ MinEnrollmentAge: 21 }] };
    mockRewardRuleService.GetEnrollmentOtherConfiguration.and.returnValue(of(mockResponse));
    component.getEnrollmentOtherConfiguration();
    tick();
    expect(component.minimumEnrollmentAge).toBe(21);
  }));

  it('should sign out if API returns 401 in getEnrollmentOtherConfiguration', fakeAsync(() => {
    mockRewardRuleService.GetEnrollmentOtherConfiguration.and.returnValue(
      throwError({ status: 401 })
    );
    component.getEnrollmentOtherConfiguration();
    tick();
    expect(mockAuthService.signout).toHaveBeenCalled();
  }));

  it('should detect operator dropdown correctly when valid operators', () => {
    const result = component.isOperator([
      { UniqueID: '=', Value: 'equals to' },
      { UniqueID: '>', Value: 'greater than' }
    ]);
    expect(result).toBeTrue();
  });

  it('should return false if custom operator found', () => {
    const result = component.isOperator([
      { UniqueID: '=', Value: 'equals to' },
      { UniqueID: 'CustomOperator', Value: 'something else' }
    ]);
    expect(result).toBeFalse();
  });

  it('should set up form controls and group eligibility controls correctly', fakeAsync(() => {
    const mockControls = [
      {
        category: 'Test Category',
        categoryDetails: [
          {
            name: 'age',
            controlSortOrder: 1,
            controlType: 'TextBox',
            datatype: 'number',
            displayName: 'Age',
            dataValue: [],
            dataValueCustom: [],
            dropdownConfig: {},
            inputConfig: {},
            dtConfig: {},
            isChecked: false
          },
          {
            name: 'gender',
            controlSortOrder: 2,
            controlType: 'DropDown',
            datatype: 'string',
            displayName: 'Gender',
            dataValue: [
              { UniqueID: 'M', Value: 'Male' },
              { UniqueID: 'F', Value: 'Female' }
            ],
            dataValueCustom: [],
            dropdownConfig: {},
            inputConfig: {},
            dtConfig: {},
            isChecked: false
          }
        ]
      }
    ];

    mockRewardRuleService.GetRewardRuleCriteria.and.returnValue(of({ result: { single: mockControls } }));
    component.getEligibilityControls();
    tick();

    expect(component.ControlsResult.length).toBe(1);
    expect(component.ControlsResult[0].category).toBe('Test Category');
    expect(component.ControlsResult[0].categoryDetails.length).toBe(2);
    expect(component.ControlsResult[0].categoryDetails[0].name).toBe('age');
    expect(component.ControlsResult[0].categoryDetails[1].name).toBe('gender');
  }));

  it('should call signout on unauthorized error in getEligibilityControls', fakeAsync(() => {
    mockRewardRuleService.GetRewardRuleCriteria.and.returnValue(throwError({ status: 401 }));
    component.getEligibilityControls();
    tick();
    expect(mockAuthService.signout).toHaveBeenCalled();
  }));

  describe('searchDropdownItems', () => {
    beforeEach(() => {
      component.groupedEligibilityDetails = [
        {
          displayName: 'Gender',
          controls: [
            {
              controlName: 'gender',
              config: {
                list: [
                  { UniqueID: 'M', Value: 'Male' },
                  { UniqueID: 'F', Value: 'Female' }
                ]
              },
              controlType: 'DropDown'
            }
          ]
        }
      ];
    });
    it('should reset list if search text is empty', () => {
      component.groupedEligibilityDetails[0].controls[0].config.list = [];
      component.searchDropdownItems({ data: '  ' }, 'gender');
      expect(component.groupedEligibilityDetails[0].controls[0].config.list.length).toBe(2);
    });

    it('should filter list by search text ignoring case', () => {
      component.groupedEligibilityDetails = [
        {
          controls: [
            {
              config: {
                list: [
                  { Value: 'Male' },
                  { Value: 'Female' },
                  { Value: 'Other' }
                ]
              }
            }
          ]
        }
      ];
      component.searchDropdownItems({ data: 'male' }, 'gender');
      const list = component.groupedEligibilityDetails[0].controls[0].config.list;
      expect(list.length).toBe(1);
      expect(list[0].Value.toLowerCase()).toBe('male');
    });


    it('should return early if control not found', () => {
      expect(() => component.searchDropdownItems({ data: 'test' }, 'nonexistent')).not.toThrow();
    });
  });


  describe('removeDisplayName', () => {
    it('should remove displayName from selections and uncheck uniqueDisplayNames', () => {
      const label = 'Age';
      component.eligibilityWithUniqueDisplayNames = [
        {
          category: { id: 1, title: 'Category1' },
          uniqueDisplayNames: [
            { label: 'Age', isChecked: true },
            { label: 'Gender', isChecked: false }
          ]
        }
      ];
      component.selectedDisplayNames = new Set([label]);
      component.checkedDisplayNamesInOrder = [label];
      component.operatorSelectionMap.set(label, '=');
      const controlKey = 'age_1';
      component.eligibilityForm.addControl(controlKey, new FormControl('some initial value'));

      component.removeDisplayName(label);

      expect(component.selectedDisplayNames.has(label)).toBeFalse();
      expect(component.checkedDisplayNamesInOrder).not.toContain(label);
      expect(component.operatorSelectionMap.has(label)).toBeFalse();
      expect(component.eligibilityWithUniqueDisplayNames[0].uniqueDisplayNames.find(u => u.label === label)?.isChecked).toBeFalse();

      const control = component.eligibilityForm.get(controlKey);
      expect(control).toBeDefined();
      expect(control?.value).toBeNull();
    });


    describe('onSearch', () => {
      beforeEach(() => {
        component.eligibilityWithUniqueDisplayNames = [
          {
            category: { id: 1, title: 'Category1' },
            uniqueDisplayNames: [
              { label: 'Age', isChecked: false },
              { label: 'Gender', isChecked: false }
            ]
          },
          {
            category: { id: 2, title: 'Category2' },
            uniqueDisplayNames: [
              { label: 'TripCount', isChecked: false }
            ]
          }
        ];
        component.filteredCategories = [];
      });

      it('should reset filteredCategories if search text is empty or whitespace', () => {
        component.onSearch({ data: ' ' });
        expect(component.filteredCategories.length).toBe(2);
      });

      it('should filter categories and uniqueDisplayNames based on search text', () => {
        component.onSearch({ data: 'age' });
        expect(component.filteredCategories.length).toBe(1);
        expect(component.filteredCategories[0].uniqueDisplayNames.length).toBe(1);
        expect(component.filteredCategories[0].uniqueDisplayNames[0].label).toBe('Age');
      });

      it('should filter multiple matches for search text', () => {
        component.onSearch({ data: 'count' });
        expect(component.filteredCategories.length).toBe(1);
        expect(component.filteredCategories[0].uniqueDisplayNames[0].label).toBe('TripCount');
      });
    });

    describe('dateRangeValidator', () => {
      it('should validate correct date within range', () => {
        const validator = component.dateRangeValidator(new Date('2020-01-01'), new Date('2025-12-31'));
        const control = { value: '2022-05-05' } as AbstractControl;
        expect(validator(control)).toBeNull();
      });

      it('should return error for invalid date string', () => {
        const validator = component.dateRangeValidator(new Date('2020-01-01'), new Date('2025-12-31'));
        const control = { value: 'invalid-date' } as AbstractControl;
        expect(validator(control)).toEqual({ invalidDate: true });
      });

      it('should return error if date is out of range', () => {
        const validator = component.dateRangeValidator(new Date('2020-01-01'), new Date('2025-12-31'));
        const control = { value: '2019-12-31' } as AbstractControl;
        expect(validator(control)).toEqual({ dateOutOfRange: true });
      });
    });

    describe('minValueValidator', () => {
      it('should return error if value is less than min', () => {
        const validator = component.minValueValidator(10);
        expect(validator({ value: '5' } as AbstractControl)).toEqual({ minValue: { requiredMin: 10 } });
      });

      it('should return null if value is equal or greater than min', () => {
        const validator = component.minValueValidator(10);
        expect(validator({ value: '10' } as AbstractControl)).toBeNull();
        expect(validator({ value: '15' } as AbstractControl)).toBeNull();
      });

      it('should return error if value is NaN', () => {
        const validator = component.minValueValidator(10);
        expect(validator({ value: 'abc' } as AbstractControl)).toEqual({ minValue: { requiredMin: 10 } });
      });
    });

  });
})
