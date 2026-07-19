# Angular 18+ service spec example

Use the pattern matching the service under test. Keep the test offline and mock only the service’s direct dependencies.

## Service that owns HTTP calls

Use Angular’s functional HTTP test providers. Register `provideHttpClientTesting()` after `provideHttpClient()` so it replaces the real backend.

```ts
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { UserService } from './user.service';

describe('UserService', () => {
  let service: UserService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        UserService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(UserService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpTesting.verify());

  it('gets a user from the expected endpoint', async () => {
    const result = firstValueFrom(service.getUser('42'));
    const request = httpTesting.expectOne('/api/users/42');

    expect(request.request.method).toBe('GET');
    request.flush({ id: '42', name: 'Ada' });

    await expectAsync(result).toBeResolvedTo({ id: '42', name: 'Ada' });
  });

  it('propagates an HTTP failure', async () => {
    const result = firstValueFrom(service.getUser('42'));
    const request = httpTesting.expectOne('/api/users/42');

    request.flush({ message: 'Unavailable' }, { status: 503, statusText: 'Service Unavailable' });

    await expectAsync(result).toBeRejected();
  });
});
```

## Service that depends on an API wrapper

Use a Jasmine spy rather than `HttpTestingController`. The wrapped API service must not issue a real request.

```ts
import { TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { AccountFacadeService } from './account-facade.service';
import { AccountApiService } from './account-api.service';

describe('AccountFacadeService', () => {
  let service: AccountFacadeService;
  let accountApi: jasmine.SpyObj<AccountApiService>;

  beforeEach(() => {
    accountApi = jasmine.createSpyObj<AccountApiService>('AccountApiService', ['getAccount']);
    TestBed.configureTestingModule({
      providers: [
        AccountFacadeService,
        { provide: AccountApiService, useValue: accountApi }
      ]
    });
    service = TestBed.inject(AccountFacadeService);
  });

  it('maps the API result', () => {
    accountApi.getAccount.and.returnValue(of({ id: '42', displayName: 'Ada' }));

    service.loadAccount('42').subscribe(account => {
      expect(account.name).toBe('Ada');
    });

    expect(accountApi.getAccount).toHaveBeenCalledOnceWith('42');
  });

  it('propagates the API error', async () => {
    accountApi.getAccount.and.returnValue(throwError(() => new Error('Unavailable')));

    await expectAsync(firstValueFrom(service.loadAccount('42'))).toBeRejectedWithError('Unavailable');
  });
});
```

## Checklist

- Do not import an application module merely to test one service.
- Do not make network requests or use environment endpoints.
- Do not use arbitrary delays; control async behavior through RxJS or Angular test utilities.
- Verify `HttpTestingController` has no outstanding requests.
- Cover every reachable success, error, empty, and transformation branch that belongs to the service.