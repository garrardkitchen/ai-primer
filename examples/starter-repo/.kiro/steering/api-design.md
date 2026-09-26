---
inclusion: auto
name: api-design
description: REST API design rules. Use when adding or changing HTTP endpoints, routes, status codes or request/response models.
---

# API design

Kiro loads this automatically when a request matches the description, or you can run it with `/api-design`.

- Routes are plural nouns: `/todos`, `/todos/{id}`. Non-CRUD actions use a sub-resource: `PUT /todos/{id}/complete`.
- `201 Created` + `Location` header for creates, `204` for deletes, `404` for unknown ids, `400` + ValidationProblem for bad input.
- Never break an existing route.
- Dates are ISO 8601 UTC (`DateTimeOffset`).

The current endpoints are defined here: #[[file:src/TodoApi/Program.cs]]
