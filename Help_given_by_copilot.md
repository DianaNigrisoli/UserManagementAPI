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
- **Pagination:** Copilot helped implement pagination for the `GET /api/users` endpoint, allowing clients to specify page number and size. It explained how to calculate total pages and return metadata in the response, including total users, current page, and page size.

## Activity 3: Implementing and Managing Middleware with Copilot
Copilot helped me implement middleware for logging, error handling, and authentication/authorization in the API. It explained how to create custom middleware classes, register them in the request pipeline, and ensure they are executed in the correct order: 

- **Logging Middleware:** Copilot helped me create logging middleware to log the HTTP method, the request path, and the response status code. The logs are written to the console and saved to files via Serilog, with daily log files stored in the `logs` folder.

- **Error Handling Middleware:** It also helped me implement an error-handling middleware to intercept unhandled exceptions. The middleware logs the error details without exposing them to the client and returns a consistent JSON response with an HTTP 500 status code:
{“error”: “Internal server error.”}.Copilot explained the importance of the order of the middleware, positioning the logging middleware so that it records the final response code, including 500 in the event of exceptions.

- **Authentication and Authorization Middleware:** Copilot assistance helped me generate the authentication and authorization middleware code, including an `AuthController` with a `POST /api/auth/token` endpoint that validates the configured demo credentials and returns a JWT. It also helped me configure JWT bearer authentication, protect the `/api/users` endpoints with `[Authorize]`, and allow anonymous access to the token-generation endpoint with `[AllowAnonymous]`; afterward, it helped me document how to configure the demo credentials and signing key with .NET User Secrets, request a token, and send it in the `Authorization: Bearer` header.


## General Programming and Debugging 
In general Copilot helped me understand how to implement and debug the API code, including model validation, error handling, and middleware. It provided guidance on best practices for building a secure and reliable API, as well as tips for testing and debugging the code. 
Moreover it helped me writing the README.md file, explaining how to use the API endpoints, including authentication, pagination, and CRUD operations. It also provided guidance on how to use the `.http` file for testing the API endpoints in Visual Studio.