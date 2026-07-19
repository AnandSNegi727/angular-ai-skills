# Angular project testing guidance

Use this reference for any Angular project. Do not carry test commands, versions, coverage thresholds, exclusions, or conventions from one repository into another.

## Project discovery

Before testing, determine:

- Angular and TypeScript versions from `package.json`; proceed only with Angular 18+.
- The existing runner, assertions, mocks, scripts, coverage output, exclusions, and thresholds.
- Test entry points and runtime setup from workspace/TypeScript/test configuration and CI docs.
- Naming, provider, fixture, standalone, and helper conventions from nearby specs.

Use the installed runner—Jasmine/Karma, Jest, Vitest, Web Test Runner, or another configured solution. Do not replace or reconfigure it unless explicitly asked.

## Coverage and shared rules

Respect existing coverage exclusions and thresholds, while targeting at least 80% statements, lines, branches, and functions for in-scope code. Never estimate coverage or lower thresholds.

- Keep specs beside source and follow local naming.
- Use `TestBed` with direct collaborators only; prefer mocks to application modules and infrastructure.
- Mock API-facing dependencies and use deterministic RxJS values. Never call real endpoints, databases, or credentials.
- Run functional guards through `TestBed.runInInjectionContext`.
- For signals, computed values, inputs, models, or outputs, update the adjacent spec. Set writable signals with `.set(...)`, inputs with `fixture.componentRef.setInput(...)`, call `fixture.detectChanges()`, and assert behavior after each transition.

## Service unit-test best practices

Read [service-spec-example.md](service-spec-example.md) before adding or updating a service `.spec.ts`.

- Test public behavior and observable contracts, not private methods.
- Configure only the service and direct collaborators.
- For an HTTP-owning service, use the installed Angular HTTP test API. With functional providers, register `provideHttpClient()` then `provideHttpClientTesting()` and call `HttpTestingController.verify()` in `afterEach`.
- For API-wrapper dependencies, inject a native mock; for Jasmine, use `jasmine.createSpyObj` with deterministic RxJS returns. Never combine a mock with a real API call.
- Cover success, empty, error, mapping, and boundary paths; control async execution with `firstValueFrom`, Angular async helpers, or a `Subject`.