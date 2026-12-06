## Activity 1: Writing and Enhancing API Code with Copilot
Copilot helped me build the user management API by defining the `User` model and implementing the `UsersController`. It explained how to retrieve all users with `GET /api/users` and a specific user with `GET /api/users/{id}`.

It also guided me through initializing an in-memory user list, adding a `POST` endpoint to create users, and using `CreatedAtAction` to return the URL of a newly created user. Additionally, it provided guidance on implementing a `PUT` endpoint to update users and a `DELETE` endpoint to remove them.

Finally, Copilot helped me better understand the difference between HTTP and HTTPS requests and write a `.http` file to test the API endpoints.

## Activity 2: Debugging API Code with Copilot
Copilot helped improve the API’s validation, error handling, and data persistence:

- **Model validation:** Copilot helped create a `CreateUserRequest` class with validation attributes such as `[Required]`, `[StringLength]`, and `[EmailAddress]`. These enforce required name and email fields, constrain string length, and validate email format. It also explained how `[ApiController]` automatically returns **400 Bad Request** when model validation fails.
- **Duplicate email handling:** Copilot helped implement checks for duplicate email addresses and return **409 Conflict** when an email address is already in use.
- **Exception handling:** Copilot explained how unhandled exceptions can affect the API and recommended handling database failures using `try-catch` blocks or centralized exception handling. It also clarified when to return responses such as **404 Not Found** for users who do not exist.
- **Persistent storage:** Copilot suggested replacing in-memory storage with a database such as SQLite so that user data persists across application restarts. It also explained how databases support indexing, filtering, and pagination. SQLite provides a practical starting point, although applications with high concurrent write demands may require a different database.