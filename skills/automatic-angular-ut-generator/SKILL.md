---
name: automatic-angular-ut-generator
description: Use when the user asks to generate, extend, repair, or improve Angular 18+ unit tests from TypeScript source, existing .spec.ts files, or coverage reports; close coverage gaps; test components, services, guards, pipes, directives, interceptors, or standalone APIs without changing production code; use the target project's configured test runner; or report measured coverage changes.
---

# Automatic Angular Unit Test Generator

Generate production-safe tests for Angular 18 or later. Discover the target project's test stack and conventions, inspect source and existing specs, add focused tests, run validation, and report measured results.

Read [references/repository-testing.md](references/repository-testing.md) before writing tests. For component or service tests, also read [references/component-spec-example.md](references/component-spec-example.md) or [references/service-spec-example.md](references/service-spec-example.md).

## Eligibility and discovery

- Confirm `@angular/core` is version 18 or later; stop for earlier versions.
- Inspect `package.json`, workspace/test/TypeScript/coverage configuration, scripts, CI documentation, and nearby specs.
- Identify the installed runner, assertion, and mock APIs. Use the project's existing runner and conventions; do not install or replace its test stack unless explicitly asked.
- Identify coverage exclusions and configured thresholds. Do not claim excluded code improves measured coverage.
- Extend the matching `*.spec.ts` when it exists; otherwise create one using the local naming convention.

## Workflow

1. Inspect the target, dependencies, existing specs, runner, and coverage configuration.
2. Establish a current baseline when coverage is requested; otherwise run the configured coverage command.
3. Identify reachable uncovered statements and meaningful branches.
4. Add only test code; do not modify production code, packages, configuration, or existing test bodies unless explicitly requested.
5. Use Arrange-Act-Assert and descriptive behavior-oriented names.
6. Run the narrowest configured test command, then coverage where needed.
7. Achieve at least 80% line, branch, function, and statement coverage across in-scope code, or report exact remaining/non-coverable gaps.

## Angular 18+ test rules

- Use `TestBed` and narrow dependency fakes; avoid importing the application module.
- Mock every API-facing dependency. Never make real HTTP/API calls, use credentials, real browser storage, databases, or network services.
- Use the project's native mocking API. In Jasmine projects, use `jasmine.createSpyObj` and explicit returns for every path.
- Use deterministic RxJS values (`of`, `throwError`, `EMPTY`, `Subject`) and `fakeAsync`/`waitForAsync`; never use arbitrary timers.
- Assert DOM, outputs, navigation, state, values, errors, and relevant collaborator calls, not instance creation alone.
- Exercise success/failure, null/empty, boundaries, early returns, and error paths.
- For HTTP-owning services use the installed Angular HTTP test APIs; for API wrappers use a mock service.
- Execute functional guards and `inject()` code through `TestBed.runInInjectionContext`.
- Put standalone declarations in `imports`, non-standalone declarations in `declarations`, and use schemas only for irrelevant child rendering.
- Detect `signal`, `computed`, `input`, `model`, and `output`. Update the component spec; drive state through its public API, use `fixture.componentRef.setInput(...)` for signal inputs, call `fixture.detectChanges()`, and assert behavior after each transition.

## Constraints and report

- Do not use deprecated Angular APIs or guidance for Angular below 18.
- Do not lower coverage thresholds, disable tests, add broad schemas/imports merely to compile, or use `any` to hide type errors.
- Preserve current observable behavior and existing test intent.
- Report files changed, tests added, baseline/latest line-branch-function-statement coverage, remaining gaps, and exact validation commands. Mark coverage unavailable rather than estimate it.