Environment configuration (do not commit secrets):

Required:
- JWT__Secret: Strong symmetric key for signing JWT tokens (>= 16 characters)

Optional:
- JWT__Issuer: Token issuer (default: ticketing-backend)
- JWT__Audience: Token audience (default: ticketing-api-clients)
- JWT__ExpirationMinutes: Token expiration in minutes (default: 60)
- DB_PROVIDER: Database provider selector. Supported: InMemory (default)
- DB_CONNECTION_STRING: Connection string for a real database when provider is implemented

Notes:
- The app currently uses EF Core InMemory provider by default. To switch to a real database, install the relevant EF Core provider (e.g., Npgsql.EntityFrameworkCore.PostgreSQL for PostgreSQL) and update Program.cs accordingly.
