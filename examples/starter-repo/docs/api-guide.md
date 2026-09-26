# TodoApi guide

## Endpoints

| Method | Route | Success | Errors |
|---|---|---|---|
| `GET` | `/todos` | `200` with all to-dos, ordered by id | none |
| `GET` | `/todos/{id}` | `200` with the to-do | `404` if the id is unknown |
| `POST` | `/todos` | `201 Created` + `Location` header | `400` ValidationProblem if `title` is missing or blank |
| `PUT` | `/todos/{id}/complete` | `200` with the updated to-do | `404` if the id is unknown |
| `DELETE` | `/todos/{id}` | `204 No Content` | `404` if the id is unknown |

## Request and response shapes

```json
// POST /todos
{ "title": "Buy milk" }

// 201 Created
{ "id": 1, "title": "Buy milk", "isComplete": false }
```

## Running locally

```bash
dotnet run --project src/TodoApi
curl -X POST http://localhost:5228/todos -H 'Content-Type: application/json' -d '{"title":"Buy milk"}'
```

The default `http` profile listens on `http://localhost:5228` (see `src/TodoApi/Properties/launchSettings.json`).

## Why it's built this way

See the architecture decision records in `docs/adr/`.
