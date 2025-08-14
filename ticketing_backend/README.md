Ticketing Backend (ASP.NET Core 8 Minimal API)

Features:
- Authentication: POST /api/auth/register, POST /api/auth/login, GET /api/auth/me
- Tickets: GET /api/tickets, GET /api/tickets/{id}, POST /api/tickets, PUT /api/tickets/{id}, DELETE /api/tickets/{id}
- OpenAPI docs at /docs
- CORS: Allow all by default
- Persistence: EF Core InMemory (default)
- JWT: Bearer token authentication

Environment variables:
- JWT__Secret (required)
- JWT__Issuer (optional)
- JWT__Audience (optional)
- JWT__ExpirationMinutes (optional)
- DB_PROVIDER (optional; default InMemory)
- DB_CONNECTION_STRING (optional)

Run:
- dotnet run
- Browse /docs for API testing

Roles:
- Admin: full access including delete
- Agent: access to all tickets except delete
- User: access only to own tickets
