# Implementation Plan

- [ ] 1. Add the due date to the models
  - Add `DateTimeOffset? DueDate = null` to `Todo` and `NewTodo` in `src/TodoApi/Todos.cs`
  - Update the existing tests so they still compile and pass
  - _Requirements: 1.1, 1.2_

- [ ] 2. Inject the clock
  - [ ] 2.1 Register `TimeProvider.System` as a singleton in `Program.cs`
  - [ ] 2.2 Give `TodoStore` a `TimeProvider` constructor parameter
  - [ ] 2.3 Add `Microsoft.Extensions.TimeProvider.Testing` to the test project (ask first, then pin the version)
  - _Requirements: 2.1_

- [ ] 3. Validate and store the due date on create
  - Reject a `dueDate` earlier than `TimeProvider.GetUtcNow()` with a ValidationProblem keyed `dueDate`
  - Write tests for 1.1, 1.2 and 1.3
  - _Requirements: 1.1, 1.2, 1.3_

- [ ] 4. Add `GET /todos/overdue`
  - Implement `TodoStore.Overdue()` (incomplete, `DueDate < now`, ordered oldest first)
  - Map the endpoint before `GET /todos/{id:int}`
  - Write tests for 2.1, 2.2, 2.3 and 3.1 using `FakeTimeProvider.Advance(...)`
  - _Requirements: 2.1, 2.2, 2.3, 3.1_

- [ ] 5. Check completed to-dos keep their due date
  - Test that `GET /todos` still returns the original `dueDate` after completion
  - _Requirements: 3.2_

- [ ] 6. Final check
  - Run `dotnet test` and `dotnet format --verify-no-changes`
