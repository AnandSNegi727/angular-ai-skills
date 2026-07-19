# Automatic Angular Unit Test Generator

## Purpose

This skill generates and improves Angular 18+ Jasmine/Karma unit tests from local TypeScript source, existing `.spec.ts` files, and coverage reports. It focuses on real executable line, branch, function, and statement coverage while preserving production code and existing tests.

## Canonical Skill Definition

`SKILL.md` is the operational contract. Keep it, this README, and the files in `references/` aligned whenever the skill changes.

Use this skill to:

- generate or extend tests for Angular components, services, guards, pipes, directives, and interceptors
- close measured coverage gaps from a baseline report
- create deterministic Jasmine tests for RxJS and asynchronous behavior
- test Angular signals, computed state, signal inputs, models, and outputs
- add test doubles for API-facing dependencies without making real network calls
- produce evidence-based before/after coverage summaries

## Expected Inputs

The skill accepts one or more of:

- TypeScript implementation file(s) or folders
- a local Angular 18+ repository
- existing `.spec.ts` test files
- coverage reports or a coverage output directory
- target components, services, or exclusions
- requests such as “generate tests for this component” or “raise coverage to 80%”

Example requests:

- “Generate Jasmine tests for this Angular 18 component.”
- “Add signal-state coverage to this component’s spec.”
- “Close branch coverage gaps for this service without changing production code.”
- “Mock the API service and add component tests.”

## Expected Outputs

Typical results include:

- added or modified `.spec.ts` files only
- Jasmine tests following Arrange-Act-Assert
- `jasmine.createSpyObj` mocks for dependencies and API-facing services
- deterministic `of`, `throwError`, `EMPTY`, `Subject`, `fakeAsync`, or `waitForAsync` test flows
- signal-aware component tests using `.set(...)` or `fixture.componentRef.setInput(...)`
- before/after coverage summary and exact remaining gaps
- exact test and coverage commands run

The skill must:

- support Angular 18 or later only
- attain at least 80% statement, line, branch, and function coverage for in-scope code
- avoid real API/network calls, credentials, and external infrastructure
- preserve production code and existing test methods unless explicitly asked to change them
- state unavailable coverage rather than estimate it

## Tools and Test Stack

Inspect each target project's Angular version, runner, scripts, coverage configuration, and nearby specs. Use its existing Angular 18+ test stack and configured commands; do not assume a particular runner or command.

The skill is portable across Codex-style skill packages, GitHub Copilot project skills, and Claude Code project skills. The copies live in:

- `skills/automatic-angular-ut-generator/`
- `.github/skills/automatic-angular-ut-generator/`
- `.claude/skills/automatic-angular-ut-generator/`

Keep the portable copies synchronized when the skill changes.

## Included Resources

### `SKILL.md`

Operational workflow, Angular 18+ constraints, coverage target, API-mocking rules, and final report format.

### `references/repository-testing.md`

Repository test commands, Karma thresholds, coverage exclusions, Jasmine patterns, mock-only API rules, and signal-test conventions.

### `references/component-spec-example.md`

A reusable Angular 18+ component-spec example covering `TestBed`, API-service mocks, writable signals, signal inputs, and DOM assertions.

### `agents/openai.yaml`

Codex UI metadata. It is intentionally present only in the primary `skills/` package.

### `references/service-spec-example.md`

Angular 18+ service test patterns for `HttpTestingController`, API-wrapper spies, RxJS success/error paths, and offline validation.
## Usage Examples

### Component with API dependency

```text
Generate tests for profile.component.ts. Mock ProfileApiService; do not make API calls. Cover loading, success, empty, and error paths.
```

Expected behavior:

```text
- Inspect the component and its existing spec
- Provide a Jasmine spy for ProfileApiService
- Return deterministic RxJS values from the spy
- Add behavior-focused assertions
- Run the relevant test command and coverage when available
```

### Signal-based component

```text
Update the tests for this Angular signal component. Cover writable signals, computed state, and input() changes.
```

Expected behavior:

```text
- Detect signal, computed, and input APIs
- Use .set(...) for writable signals
- Use fixture.componentRef.setInput(...) for input signals
- Call fixture.detectChanges() after meaningful state transitions
- Assert derived values and rendered behavior
```

### Coverage closure

```text
Use the current coverage report and raise in-scope branch coverage to at least 80% without modifying application code.
```

Expected behavior:

```text
- Establish a compatible baseline
- Identify reachable uncovered branches
- Add only new or extended tests
- Re-run coverage
- Report exact before/after percentages and remaining gaps
```