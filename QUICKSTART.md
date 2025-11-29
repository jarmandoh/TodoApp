# Quick Start Guide

Get up and running with the Todo App in 5 minutes!

## Prerequisites
- .NET 9 SDK installed
- Visual Studio 2022, VS Code, or any text editor

## Step 1: Build the Project

```bash
cd TodoApp
dotnet build
```

## Step 2: Run the Application

```bash
dotnet run
```

You should see output like:
```
Building...
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to exit.
```

## Step 3: Register a User

Open a terminal or use curl to register:

```bash
curl -X POST https://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
  "email": "user@example.com",
    "password": "MyPassword123!",
    "confirmPassword": "MyPassword123!"
  }'
```

**Expected Response:**
```json
{
  "message": "Registration successful"
}
```

## Step 4: Login and Get Token

```bash
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "MyPassword123!"
  }'
```

**Expected Response:**
```json
{
  "userId": 1,
  "email": "user@example.com",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**Save the token** - you'll need it for the next steps!

## Step 5: Create Your First Todo

Replace `YOUR_TOKEN` with the token from Step 4:

```bash
curl -X POST https://localhost:5001/api/todos \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -d '{
    "title": "Welcome to Todo App!",
    "description": "This is my first todo"
  }'
```

**Expected Response:**
```json
{
  "id": 1,
  "title": "Welcome to Todo App!",
  "description": "This is my first todo",
  "isCompleted": false,
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": null
}
```

## Step 6: View All Todos

```bash
curl -X GET https://localhost:5001/api/todos \
  -H "Authorization: Bearer YOUR_TOKEN"
```

**Expected Response:**
```json
[
  {
    "id": 1,
    "title": "Welcome to Todo App!",
    "description": "This is my first todo",
    "isCompleted": false,
    "createdAt": "2024-01-15T10:30:00Z",
    "updatedAt": null
  }
]
```

## Available Endpoints

### Authentication
- `POST /api/auth/register` - Create a new account
- `POST /api/auth/login` - Login and get JWT token

### Todos
- `GET /api/todos` - List all todos (with optional `?status=completed|pending` filter)
- `GET /api/todos/{id}` - Get a specific todo
- `POST /api/todos` - Create a new todo
- `PUT /api/todos/{id}` - Update a todo
- `DELETE /api/todos/{id}` - Delete a todo
- `PATCH /api/todos/{id}/toggle` - Toggle completion status

## Common Operations

### Mark a Todo as Complete
```bash
curl -X PATCH https://localhost:5001/api/todos/1/toggle \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### View Only Completed Todos
```bash
curl -X GET "https://localhost:5001/api/todos?status=completed" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### Update a Todo
```bash
curl -X PUT https://localhost:5001/api/todos/1 \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -d '{
    "title": "Updated todo title",
    "isCompleted": false
  }'
```

### Delete a Todo
```bash
curl -X DELETE https://localhost:5001/api/todos/1 \
  -H "Authorization: Bearer YOUR_TOKEN"
```

## Run Tests

Test the application to ensure everything works:

```bash
dotnet test
```

You should see output showing all tests passing:
```
Test Run Successful.
Total tests: 25
     Passed: 25
     Failed: 0
```

## Using with Postman

1. **Import the API**: Use [this Postman collection](./postman-collection.json) (if available)
2. **Create an Environment Variable**:
   - Variable name: `token`
   - Initial value: (leave empty)
   - Current value: (leave empty)

3. **Update Variables After Login**:
   - In the Login endpoint, add to Tests:
   ```javascript
     if (pm.response.code === 200) {
       pm.environment.set("token", pm.response.json().token);
     }
     ```

4. **Use Token in Requests**:
   - Add header: `Authorization: Bearer {{token}}`

## API Explorer (Development Only)

When running in development, you can also access:
- OpenAPI docs (Swagger UI): `https://localhost:5001/openapi` or `http://localhost:5000/openapi`

## Password Requirements

Passwords must have:
- ? Minimum 8 characters
- ? At least one uppercase letter (A-Z)
- ? At least one lowercase letter (a-z)
- ? At least one digit (0-9)

Example valid password: `MySecure123Password`

## Troubleshooting

### Port already in use
If port 5001/5000 is in use, modify `appsettings.json` or run:
```bash
dotnet run --urls "https://localhost:5002"
```

### SSL Certificate Error
If you get SSL certificate errors:
```bash
dotnet dev-certs https --clean
dotnet dev-certs https --trust
```

### Database Connection Issues
The app uses an in-memory database by default, so no setup is needed. Data resets when you restart the app.

## Next Steps

1. Read the full [README.md](README.md) for comprehensive documentation
2. Check [API_USAGE.md](API_USAGE.md) for detailed API examples
3. Review [CONFIGURATION.md](CONFIGURATION.md) for advanced configuration
4. Explore the source code in the `TodoApp` directory
5. Run tests with `dotnet test` to understand the test structure

## Project Structure at a Glance

```
TodoApp/
??? Controllers/    # API endpoints
??? Services/    # Business logic
??? Models/           # Data entities
??? Data/            # Database context
??? DTOs/         # Data transfer objects
??? Validators/    # Input validation
??? Middleware/   # Custom middleware

TodoApp.Tests/     # Unit tests
??? Controllers/    # Controller tests
??? Services/       # Service tests
```

## Key Features Implemented

? JWT Authentication with secure token generation
? User registration and login
? Full CRUD operations for todos
? Todo filtering by status (completed/pending)
? Input validation with FluentValidation
? Entity Framework Core ORM
? In-Memory database (easily switchable to SQL Server/PostgreSQL)
? Comprehensive error handling and logging
? Unit tests for services and controllers
? CORS support for frontend integration

## Need Help?

- **Full Documentation**: See [README.md](README.md)
- **API Examples**: See [API_USAGE.md](API_USAGE.md)
- **Configuration**: See [CONFIGURATION.md](CONFIGURATION.md)
- **Tests**: Run `dotnet test --verbosity detailed`

## Quick Reference

| Task | Command |
|------|---------|
| Build | `dotnet build` |
| Run | `dotnet run` |
| Test | `dotnet test` |
| Add Package | `dotnet add package <name>` |
| Create Migration | `dotnet ef migrations add <name>` |
| Update Database | `dotnet ef database update` |
| View OpenAPI | `https://localhost:5001/openapi` |

## Sample Complete Workflow Script

Save this as `test-workflow.sh`:

```bash
#!/bin/bash
set -e

TOKEN_URL="https://localhost:5001/api/auth/login"
TODO_URL="https://localhost:5001/api/todos"

# Skip SSL verification for development
CURL_OPTS="-k"

echo "?? Logging in..."
LOGIN_RESPONSE=$(curl $CURL_OPTS -s -X POST "$TOKEN_URL" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "MyPassword123!"
  }')

TOKEN=$(echo $LOGIN_RESPONSE | grep -o '"token":"[^"]*' | cut -d'"' -f4)

if [ -z "$TOKEN" ]; then
  echo "? Login failed!"
  echo $LOGIN_RESPONSE
  exit 1
fi

echo "? Login successful!"
echo "?? Creating todo..."

curl $CURL_OPTS -s -X POST "$TODO_URL" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "title": "My First Todo",
    "description": "Created via script"
  }' | grep -o '"title":"[^"]*'

echo "\n? Todo created successfully!"
```

Run with: `bash test-workflow.sh`

---

**Happy coding!** ??

For detailed information about all features, visit the main [README.md](README.md).
