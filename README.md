# User Management API - ASP.NET Core

This project is a RESTful User Management API developed as part of a peer-graded assignment. It demonstrates CRUD operations, input validation, middleware usage, and debugging support with Microsoft Copilot.

## Technologies Used
- Language: C#
- Framework: ASP.NET Core / .NET
- AI Tool: Microsoft Copilot
- Environment: VS Code on Windows

## Project Features

### CRUD Endpoints
The API includes the following endpoints:

- `GET /api/Users` - Retrieve all users
- `GET /api/Users/{id}` - Retrieve a user by ID
- `POST /api/Users` - Create a new user
- `PUT /api/Users/{id}` - Update an existing user
- `DELETE /api/Users/{id}` - Delete a user

### Validation
Validation is implemented using DataAnnotations in the `User` model:

- `Name` is required
- `Email` is required
- `Email` must be in a valid email format

If invalid data is sent, the API returns:

- `400 Bad Request`

### Middleware
The project includes custom middleware for:

- Logging request method and request path
- Authentication using a simple token check
- Error handling for unexpected exceptions

### Debugging and Copilot Support
Microsoft Copilot was used to help with:

- scaffolding the API structure
- improving CRUD logic
- refining validation and error handling
- supporting debugging and middleware improvements

## Testing
The API was tested using Swagger UI.

## Repository
GitHub Repository: https://github.com/mcan-dev/courseraproject
