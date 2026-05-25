# UserManagementAPI

Simple ASP.NET Core minimal API for user management (CRUD) backed by an in-memory repository.

Prerequisites
- .NET SDK (net7.0 or compatible)

Run

```bash
dotnet restore
dotnet run
```

The API will be available at `http://localhost:5000` (or the default URL printed by `dotnet run`).

Endpoints
- `GET /api/users` — list users
- `GET /api/users/{id}` — get user by id
- `POST /api/users` — create user (JSON body: `firstName`, `lastName`, `email`) — validates required fields and email format
- `PUT /api/users/{id}` — update user (partial OK) — validates fields and prevents duplicate emails
- `DELETE /api/users/{id}` — delete user

Validation & Error Handling
- Input DTOs use DataAnnotations; endpoints perform server-side validation and return `400 Bad Request` with error details for invalid input.
- Duplicate emails return `409 Conflict`.
- The API uses a global exception handler and per-endpoint logging; unexpected errors return `500` with a generic message.

Examples (curl)

```bash
# Create
curl -s -X POST http://localhost:5000/api/users \
  -H "Content-Type: application/json" \
  -d '{"firstName":"Alice","lastName":"Smith","email":"alice@example.com"}'

# List
curl -s http://localhost:5000/api/users

# Update
curl -s -X PUT http://localhost:5000/api/users/{id} \
  -H "Content-Type: application/json" \
  -d '{"firstName":"Alicia"}'

# Delete
curl -s -X DELETE http://localhost:5000/api/users/{id}
```
