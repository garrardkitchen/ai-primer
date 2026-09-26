# Requirements Document

## Introduction

Users want to give to-dos an optional due date and find the ones that are overdue. This feature adds a `dueDate` field to to-dos and an `/todos/overdue` endpoint. It does not add reminders or notifications (out of scope).

## Glossary

- **Due date**: an optional ISO 8601 UTC timestamp (`DateTimeOffset`) by which a to-do should be completed.
- **Overdue**: a to-do that is not complete and whose due date is earlier than the current time.

## Requirements

### Requirement 1: Set a due date

**User Story:** As a user, I want to set an optional due date when I create a to-do, so that I know when it needs to be done.

#### Acceptance Criteria

1. WHEN a user creates a to-do with a valid `dueDate` THE SYSTEM SHALL store it and return it in the response.
2. WHEN a user creates a to-do without a `dueDate` THE SYSTEM SHALL create the to-do with `dueDate` set to `null`.
3. IF the `dueDate` is in the past THEN THE SYSTEM SHALL reject the request with `400 Bad Request` and a validation error for `dueDate`.

### Requirement 2: List overdue to-dos

**User Story:** As a user, I want to list my overdue to-dos, so that I can focus on what is late.

#### Acceptance Criteria

1. WHEN a user calls `GET /todos/overdue` THE SYSTEM SHALL return every to-do that is not complete and whose due date is earlier than the current time.
2. THE SYSTEM SHALL order overdue to-dos by due date, oldest first.
3. WHEN no to-dos are overdue THE SYSTEM SHALL return `200 OK` with an empty array.

### Requirement 3: Completed to-dos are never overdue

**User Story:** As a user, I want completed to-dos to drop off the overdue list, so that the list only shows work that is still outstanding.

#### Acceptance Criteria

1. WHEN a to-do with a past due date is marked complete THE SYSTEM SHALL exclude it from `GET /todos/overdue`.
2. THE SYSTEM SHALL continue to return completed to-dos from `GET /todos` with their original `dueDate`.
