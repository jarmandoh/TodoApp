# Todo App - ASP.NET Core 9 with JWT Authentication

A comprehensive Todo application built with ASP.NET Core 9 featuring JWT-based authentication, Entity Framework Core, and extensive testing capabilities.

## Features

### ?? Authentication
- **JWT (JSON Web Tokens)** based authentication
- User registration with password strength validation
- User login with email and password
- Secure password hashing using BCrypt
- Token generation and validation

### ?? Todo Management
- **View**: List all todos with filtering options
- **Create**: Add new todo items
- **Update**: Edit existing todos
- **Delete**: Remove todos
- **Status Toggle**: Mark todos as completed or pending
- **Filtering**: Filter todos by status (all, completed, pending)

### ??? Data Validation
- FluentValidation for request validation
- Email validation
- Password strength requirements (minimum 8 characters, uppercase, lowercase, digits)
- Input sanitization

### ?? Database
- Entity Framework Core for data access
- In-Memory database for development (configurable for SQL Server)
- Automatic migrations
- Relationship management between Users and TodoItems

### ?? Error Handling & Logging
- Centralized exception handling middleware
- Comprehensive logging throughout the application
- Structured error responses

### ? Testing
- Unit tests for services (AuthenticationService, TodoService)
- Unit tests for controllers (AuthController, TodosController)
- Mock objects for external dependencies
- Test coverage for success and failure scenarios

## Project Structure

```
TodoApp/
??? Controllers/
?   ??? AuthController.cs          # Authentication endpoints
?   ??? TodosController.cs       # Todo management endpoints
??? Services/
?   ??? AuthenticationService.cs   # Authentication business logic
?   ??? TodoService.cs             # Todo management business logic
?   ??? JwtService.cs        # JWT token generation
??? Models/
?   ??? User.cs          # User entity
?   ??? TodoItem.cs   # TodoItem entity
??? DTOs/
?   ??? AuthDtos.cs   # Authentication request/response DTOs
?   ??? TodoDtos.cs   # Todo request/response DTOs
??? Data/
?   ??? TodoDbContext.cs           # Entity Framework DbContext
??? Validators/
?   ??? RequestValidators.cs    # FluentValidation validators
??? Middleware/
?   ??? ExceptionHandlingMiddleware.cs  # Global exception handler
??? Program.cs             # Application startup configuration
??? appsettings.json               # Configuration file

TodoApp.Tests/
??? Services/
?   ??? AuthenticationServiceTests.cs
?   ??? TodoServiceTests.cs
??? Controllers/
?   ??? AuthControllerTests.cs
?   ??? TodosControllerTests.cs
??? TodoApp.Tests.csproj
```

## Getting Started

### Prerequisites
- .NET 9 SDK
- Visual Studio 2022 or Visual Studio Code

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd TodoApp
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the project**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

The API will be available at `https://localhost:5001` or `http://localhost:5000`.

## API Endpoints

### Authentication Endpoints

#### Register
- **Endpoint**: `POST /api/auth/register`
- **Description**: Register a new user
- **Request Body**:
  ```json
  {
    "email": "user@example.com",
    "password": "SecurePassword123!",
    "confirmPassword": "SecurePassword123!"
  }
  ```
- **Response**: 
  - `200 OK`: Registration successful
  - `400 Bad Request`: Validation errors
  - `409 Conflict`: Email already registered

#### Login
- **Endpoint**: `POST /api/auth/login`
- **Description**: Authenticate user and get JWT token
- **Request Body**:
  ```json
  {
    "email": "user@example.com",
    "password": "SecurePassword123!"
  }
  ```
- **Response**:
  ```json
  {
    "userId": 1,
    "email": "user@example.com",
    "token": "eyJhbGciOiJIUzI1NiIs..."
  }
  ```
- **Status Codes**:
- `200 OK`: Login successful
  - `400 Bad Request`: Validation errors
  - `401 Unauthorized`: Invalid credentials

### Todo Endpoints

#### Get All Todos
- **Endpoint**: `GET /api/todos`
- **Authentication**: Required (Bearer Token)
- **Query Parameters**:
  - `status` (optional): `all`, `completed`, or `pending`
- **Response**: Array of TodoItemResponse objects
- **Status Codes**:
  - `200 OK`: Success
  - `401 Unauthorized`: Missing or invalid token

#### Get Todo by ID
- **Endpoint**: `GET /api/todos/{id}`
- **Authentication**: Required (Bearer Token)
- **Response**: TodoItemResponse object
- **Status Codes**:
  - `200 OK`: Success
  - `404 Not Found`: Todo not found
  - `401 Unauthorized`: Missing or invalid token

#### Create Todo
- **Endpoint**: `POST /api/todos`
- **Authentication**: Required (Bearer Token)
- **Request Body**:
  ```json
  {
    "title": "Buy groceries",
    "description": "Milk, eggs, bread"
  }
  ```
- **Response**: Created TodoItemResponse object with `201 Created` status
- **Status Codes**:
  - `201 Created`: Todo created successfully
  - `400 Bad Request`: Validation errors
  - `401 Unauthorized`: Missing or invalid token

#### Update Todo
- **Endpoint**: `PUT /api/todos/{id}`
- **Authentication**: Required (Bearer Token)
- **Request Body**:
  ```json
  {
 "title": "Buy groceries",
    "description": "Updated description",
    "isCompleted": true
  }
  ```
- **Response**: Updated TodoItemResponse object
- **Status Codes**:
  - `200 OK`: Todo updated successfully
  - `400 Bad Request`: Validation errors
  - `404 Not Found`: Todo not found
  - `401 Unauthorized`: Missing or invalid token

#### Delete Todo
- **Endpoint**: `DELETE /api/todos/{id}`
- **Authentication**: Required (Bearer Token)
- **Response**: No content
- **Status Codes**:
  - `204 No Content`: Todo deleted successfully
  - `404 Not Found`: Todo not found
  - `401 Unauthorized`: Missing or invalid token

#### Toggle Todo Status
- **Endpoint**: `PATCH /api/todos/{id}/toggle`
- **Authentication**: Required (Bearer Token)
- **Description**: Toggle the IsCompleted status of a todo
- **Response**: No content
- **Status Codes**:
  - `204 No Content`: Status toggled successfully
  - `404 Not Found`: Todo not found
  - `401 Unauthorized`: Missing or invalid token

## Authentication

### JWT Token
The JWT token is included in the `Authorization` header with the `Bearer` scheme:

```
Authorization: Bearer <your-jwt-token>
```

### Token Configuration
Configure JWT settings in `appsettings.json`:

```json
{
  "Jwt": {
    "SecretKey": "your-super-secret-key-that-is-long-enough-for-hs256-algorithm-minimum-32-chars",
    "Issuer": "TodoApp",
    "Audience": "TodoAppUsers",
    "ExpiryMinutes": 60
  }
}
```

## Running Tests

### Run All Tests
```bash
dotnet test
```

### Run Specific Test Class
```bash
dotnet test --filter "FullyQualifiedName~AuthenticationServiceTests"
```

### Run Tests with Coverage
```bash
dotnet test /p:CollectCoverage=true
```

### Test Examples

**AuthenticationService Tests:**
- `RegisterAsync_WithValidCredentials_ShouldSucceed`
- `RegisterAsync_WithDuplicateEmail_ShouldFail`
- `LoginAsync_WithValidCredentials_ShouldSucceed`
- `LoginAsync_WithInvalidPassword_ShouldFail`
- `LoginAsync_WithNonExistentEmail_ShouldFail`

**TodoService Tests:**
- `CreateTodoAsync_WithValidRequest_ShouldSucceed`
- `GetAllTodosAsync_ShouldReturnUserTodos`
- `GetAllTodosAsync_WithCompletedFilter_ShouldReturnOnlyCompleted`
- `UpdateTodoAsync_WithValidRequest_ShouldSucceed`
- `DeleteTodoAsync_WithValidId_ShouldSucceed`
- `ToggleTodoStatusAsync_ShouldToggleIsCompleted`

**AuthController Tests:**
- `Login_WithValidCredentials_ShouldReturnOkResult`
- `Register_WithValidData_ShouldReturnOk`
- `Register_WithDuplicateEmail_ShouldReturnConflict`

**TodosController Tests:**
- `GetAllTodos_ShouldReturnOkResult`
- `CreateTodo_WithValidRequest_ShouldReturnCreatedAtAction`
- `UpdateTodo_WithValidRequest_ShouldReturnOkResult`
- `DeleteTodo_WithValidId_ShouldReturnNoContent`

## Data Models

### User Entity
```csharp
public class User
{
    public int Id { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
 public DateTime CreatedAt { get; set; }
    public ICollection<TodoItem> TodoItems { get; set; }
}
```

### TodoItem Entity
```csharp
public class TodoItem
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public User? User { get; set; }
}
```

## Validation Rules

### Registration
- **Email**: Required, must be valid email format
- **Password**: 
  - Minimum 8 characters
  - Must contain at least one uppercase letter
  - Must contain at least one lowercase letter
  - Must contain at least one digit
- **Confirm Password**: Must match password

### Login
- **Email**: Required, must be valid email format
- **Password**: Required, minimum 6 characters

### Todo Item
- **Title**: Required, maximum 500 characters
- **Description**: Optional, any length

## Configuration

### Database
The application uses an in-memory database by default. To switch to SQL Server:

1. Update `Program.cs`:
   ```csharp
   builder.Services.AddDbContext<TodoDbContext>(options =>
       options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
   ```

2. Add connection string to `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=.;Database=TodoDb;Trusted_Connection=true;"
     }
   }
   ```

3. Create and apply migrations:
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

## Security Features

1. **Password Security**: 
   - Passwords are hashed using BCrypt
   - Never stored in plaintext

2. **JWT Tokens**:
   - Time-limited tokens with configurable expiration
   - Secure signing with HS256 algorithm
   - Signature validation on every request

3. **Input Validation**:
   - All inputs validated using FluentValidation
   - Protection against invalid data

4. **Error Handling**:
   - Generic error messages to prevent information disclosure
   - Detailed logging for debugging

## Logging

Logging is configured in `appsettings.json` and provides:
- Authentication attempts and results
- CRUD operations on todos
- Errors with full stack traces
- Request/response information (in development)

## Dependencies

### Core Framework
- `Microsoft.AspNetCore.OpenApi` - OpenAPI/Swagger support
- `Microsoft.EntityFrameworkCore` - ORM
- `Microsoft.EntityFrameworkCore.InMemory` - In-memory database provider

### Authentication & Security
- `System.IdentityModel.Tokens.Jwt` - JWT support
- `Microsoft.AspNetCore.Authentication.JwtBearer` - JWT bearer authentication
- `BCrypt.Net-Next` - Password hashing

### Validation
- `FluentValidation` - Declarative validation rules

### Testing
- `xunit` - Unit testing framework
- `Moq` - Mocking library
- `Microsoft.NET.Test.Sdk` - Test SDK

## Troubleshooting

### Port Already in Use
Change the port in `launchSettings.json`:
```json
{
  "applicationUrl": "https://localhost:5002;http://localhost:5001"
}
```

### JWT Token Invalid
1. Verify the secret key in `appsettings.json` is at least 32 characters
2. Check token hasn't expired
3. Ensure `Authorization` header format is correct: `Bearer <token>`

### Database Issues
- For in-memory database: Data is lost when application restarts (expected behavior)
- To use persistent database: Update configuration to use SQL Server as described above

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Support

For issues and questions, please create an issue in the repository.

---

**Last Updated**: 2024
**Framework**: ASP.NET Core 9
**C# Version**: Latest
