---
name: 'API design'
description: 'REST API design rules. Use when adding or changing HTTP endpoints, routes, status codes or request/response models.'
---

# API design

No `applyTo` here: Copilot loads this file **on demand** when a request matches the description above.

- Routes are plural nouns: `/todos`, `/todos/{id}`. Actions that aren't CRUD use a sub-resource: `PUT /todos/{id}/complete`.
- Status codes: `201 Created` with a `Location` header for creates, `204 No Content` for deletes, `404` for unknown ids, `400` with a ValidationProblem body for bad input.
- Never break an existing route. Add a new one and mark the old one obsolete in the docs.
- Dates are ISO 8601 UTC (`DateTimeOffset`), serialized as strings.
