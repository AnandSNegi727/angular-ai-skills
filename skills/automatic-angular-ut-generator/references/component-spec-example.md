# Angular 18+ component spec example

Adapt this pattern to the target component and nearby repository conventions. Do not copy imports, providers, selectors, or assertions that the component does not need.

```ts
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Component, computed, input, signal } from '@angular/core';
import { of } from 'rxjs';
import { ProfileComponent } from './profile.component';
import { ProfileApiService } from '../services/profile-api.service';

describe('ProfileComponent', () => {
  let fixture: ComponentFixture<ProfileComponent>;
  let component: ProfileComponent;
  let profileApi: jasmine.SpyObj<ProfileApiService>;

  beforeEach(async () => {
    profileApi = jasmine.createSpyObj<ProfileApiService>('ProfileApiService', ['load']);
    profileApi.load.and.returnValue(of({ name: 'Ada' }));

    await TestBed.configureTestingModule({
      imports: [ProfileComponent], // Use declarations instead for a non-standalone component.
      providers: [{ provide: ProfileApiService, useValue: profileApi }]
    }).compileComponents();

    fixture = TestBed.createComponent(ProfileComponent);
    component = fixture.componentInstance;
  });

  it('renders the value derived from a writable signal', () => {
    component.profile.set({ name: 'Ada' });

    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Ada');
  });

  it('updates rendered state when a signal input changes', () => {
    fixture.componentRef.setInput('title', 'Active profile');

    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('[data-testid="title"]').textContent)
      .toContain('Active profile');
  });

  it('loads through the mocked API service without a network request', () => {
    component.loadProfile();

    expect(profileApi.load).toHaveBeenCalled();
    expect(component.profile()).toEqual({ name: 'Ada' });
  });
});
```

## Signal rules

- For a writable `signal`, call `.set(...)` or the component's public method, then `fixture.detectChanges()` before asserting DOM state.
- For `computed`, drive its source signal and assert the derived public value or rendered result; do not attempt to set the computed signal.
- For `input()`/`model()` inputs, use `fixture.componentRef.setInput(name, value)` instead of mutating the `InputSignal`.
- For `output()`, subscribe or spy on the exposed output, trigger the user interaction/public method, and assert the emitted value.
- Keep the component's API service as a `jasmine.createSpyObj`; use `of`, `throwError`, `EMPTY`, or a `Subject` to cover success, failure, and loading transitions without network access.