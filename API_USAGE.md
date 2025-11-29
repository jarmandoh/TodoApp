# API Usage Examples

## Overview
This document provides practical examples of how to use the Todo App API.

## Quick Start

### 1. Register a New User

```bash
curl -X POST https://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john@example.com",
    "password": "MySecurePassword123!",
    "confirmPassword": "MySecurePassword123!"
  }'
```

**Response (200 OK):**
```json
{
  "message": "Registration successful"
}
```

### 2. Login and Get JWT Token

```bash
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john@example.com",
    "password": "MySecurePassword123!"
  }'
```

**Response (200 OK):**
```json
{
  "userId": 1,
  "email": "john@example.com",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJuYW1laWQiOiIxIiwiZW1haWwiOiJqb2huQGV4YW1wbGUuY29tIiwic3ViIjoiMSIsIm5iZiI6MTcwMDAwMDAwMCwiZXhwIjoxNzAwMDM2MDAwLCJpYXQiOjE3MDAwMDAwMDAsImlzcyI6IlRvZG9BcHAiLCJhdWQiOiJUb2RvQXBwVXNlcnMifQ.abc123..."
}
```

**Save this token** - you'll use it for all authenticated requests.

### 3. Create a Todo

```bash
curl -X POST https://localhost:5001/api/todos \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." \
  -d '{
    "title": "Buy groceries",
    "description": "Milk, eggs, bread, cheese"
  }'
```

**Response (201 Created):**
```json
{
  "id": 1,
  "title": "Buy groceries",
  "description": "Milk, eggs, bread, cheese",
  "isCompleted": false,
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": null
}
```

### 4. Get All Todos

```bash
curl -X GET https://localhost:5001/api/todos \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "title": "Buy groceries",
    "description": "Milk, eggs, bread, cheese",
    "isCompleted": false,
    "createdAt": "2024-01-15T10:30:00Z",
    "updatedAt": null
  },
  {
    "id": 2,
    "title": "Complete project",
    "description": "Finish the API implementation",
    "isCompleted": true,
    "createdAt": "2024-01-14T09:15:00Z",
    "updatedAt": "2024-01-15T11:00:00Z"
  }
]
```

### 5. Filter Todos by Status

#### Get only completed todos:
```bash
curl -X GET "https://localhost:5001/api/todos?status=completed" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

#### Get only pending todos:
```bash
curl -X GET "https://localhost:5001/api/todos?status=pending" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

### 6. Get a Specific Todo

```bash
curl -X GET https://localhost:5001/api/todos/1 \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Response (200 OK):**
```json
{
  "id": 1,
  "title": "Buy groceries",
  "description": "Milk, eggs, bread, cheese",
  "isCompleted": false,
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": null
}
```

### 7. Update a Todo

```bash
curl -X PUT https://localhost:5001/api/todos/1 \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." \
  -d '{
    "title": "Buy groceries and cook dinner",
    "description": "Milk, eggs, bread, cheese, chicken",
    "isCompleted": false
  }'
```

**Response (200 OK):**
```json
{
  "id": 1,
  "title": "Buy groceries and cook dinner",
  "description": "Milk, eggs, bread, cheese, chicken",
  "isCompleted": false,
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T14:20:00Z"
}
```

### 8. Toggle Todo Completion Status

```bash
curl -X PATCH https://localhost:5001/api/todos/1/toggle \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Response (204 No Content):**
- Todo with ID 1 is now marked as completed

### 9. Delete a Todo

```bash
curl -X DELETE https://localhost:5001/api/todos/1 \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Response (204 No Content):**
- Todo with ID 1 has been deleted

---

## Complete Workflow Example

Here's a complete workflow from registration to managing todos:

```bash
#!/bin/bash

BASE_URL="https://localhost:5001"
EMAIL="user@example.com"
PASSWORD="SecurePassword123!"

# 1. Register
echo "Registering user..."
curl -X POST "$BASE_URL/api/auth/register" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"$EMAIL\",
    \"password\": \"$PASSWORD\",
    \"confirmPassword\": \"$PASSWORD\"
  }"

# 2. Login
echo "\nLogging in..."
TOKEN=$(curl -s -X POST "$BASE_URL/api/auth/login" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"$EMAIL\",
    \"password\": \"$PASSWORD\"
  }" | jq -r '.token')

echo "Token: $TOKEN"

# 3. Create todos
echo "\nCreating todos..."
TODO1=$(curl -s -X POST "$BASE_URL/api/todos" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "title": "Learn ASP.NET Core",
    "description": "Complete the Todo App tutorial"
  }' | jq -r '.id')

TODO2=$(curl -s -X POST "$BASE_URL/api/todos" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "title": "Review code",
    "description": "Review pull requests"
  }' | jq -r '.id')

echo "Created Todo 1 (ID: $TODO1)"
echo "Created Todo 2 (ID: $TODO2)"

# 4. Get all todos
echo "\nGetting all todos..."
curl -s -X GET "$BASE_URL/api/todos" \
  -H "Authorization: Bearer $TOKEN" | jq

# 5. Toggle first todo as complete
echo "\nMarking first todo as complete..."
curl -s -X PATCH "$BASE_URL/api/todos/$TODO1/toggle" \
  -H "Authorization: Bearer $TOKEN"

# 6. Get filtered todos (only pending)
echo "\nGetting pending todos..."
curl -s -X GET "$BASE_URL/api/todos?status=pending" \
  -H "Authorization: Bearer $TOKEN" | jq

# 7. Update a todo
echo "\nUpdating second todo..."
curl -s -X PUT "$BASE_URL/api/todos/$TODO2" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "title": "Review code and provide feedback",
    "isCompleted": true
  }' | jq

# 8. Delete first todo
echo "\nDeleting first todo..."
curl -s -X DELETE "$BASE_URL/api/todos/$TODO1" \
  -H "Authorization: Bearer $TOKEN"

# 9. Get remaining todos
echo "\nRemaining todos:"
curl -s -X GET "$BASE_URL/api/todos" \
  -H "Authorization: Bearer $TOKEN" | jq
```

---

## Error Examples

### Invalid Email Format
```bash
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "invalid-email",
    "password": "Password123!"
  }'
```

**Response (400 Bad Request):**
```json
{
  "errors": [
    "Email must be valid"
  ]
}
```

### Weak Password
```bash
curl -X POST https://localhost:5001/api/auth/register \
-H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "weak",
    "confirmPassword": "weak"
  }'
```

**Response (400 Bad Request):**
```json
{
"errors": [
    "Password must be at least 8 characters",
    "Password must contain at least one uppercase letter",
    "Password must contain at least one lowercase letter",
    "Password must contain at least one digit"
  ]
}
```

### Duplicate Email Registration
```bash
curl -X POST https://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "existing@example.com",
    "password": "SecurePassword123!",
    "confirmPassword": "SecurePassword123!"
  }'
```

**Response (409 Conflict):**
```json
{
  "message": "Email already registered"
}
```

### Invalid Credentials
```bash
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "WrongPassword123!"
  }'
```

**Response (401 Unauthorized):**
```json
{
  "message": "Invalid email or password"
}
```

### Missing Authorization Header
```bash
curl -X GET https://localhost:5001/api/todos
```

**Response (401 Unauthorized):**
```
WWW-Authenticate: Bearer
```

### Todo Not Found
```bash
curl -X GET https://localhost:5001/api/todos/999 \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Response (404 Not Found):**
```json
{
  "message": "Todo not found"
}
```

---

## Testing with Postman

### 1. Set up Environment Variable
- Create a new environment variable named `token`
- Create a new environment variable named `baseUrl` with value `https://localhost:5001` (or `http://localhost:5000`)

### 2. Register Request
- **Method**: POST
- **URL**: `{{baseUrl}}/api/auth/register`
- **Body** (JSON):
  ```json
  {
    "email": "test@example.com",
    "password": "SecurePassword123!",
    "confirmPassword": "SecurePassword123!"
  }
  ```

### 3. Login Request
- **Method**: POST
- **URL**: `{{baseUrl}}/api/auth/login`
- **Body** (JSON):
  ```json
  {
    "email": "test@example.com",
    "password": "SecurePassword123!"
  }
  ```
- **Tests** (add this to automatically save token):
  ```javascript
  if (pm.response.code === 200) {
    pm.environment.set("token", pm.response.json().token);
  }
  ```

### 4. Create Todo Request
- **Method**: POST
- **URL**: `{{baseUrl}}/api/todos`
- **Headers**:
  - `Authorization`: `Bearer {{token}}`
- **Body** (JSON):
  ```json
  {
    "title": "Test Todo",
  "description": "This is a test"
  }
  ```

---

## Best Practices

1. **Always include the Authorization header** with a valid JWT token for authenticated endpoints
2. **Validate input** before sending requests
3. **Handle errors appropriately** in your client application
4. **Refresh tokens** when they expire (implement token refresh logic)
5. **Secure your token** - never expose it in logs or public repositories
6. **Use HTTPS** in production for secure communication

---

## Rate Limiting (Future Enhancement)

Currently not implemented, but recommended for production:
- Limit login attempts to prevent brute force attacks
- Limit API calls per user to prevent abuse

## Next Steps

- Implement token refresh endpoint
- Add email verification for new registrations
- Implement two-factor authentication (2FA)
- Add todo categories/tags
- Add sharing/collaboration features
