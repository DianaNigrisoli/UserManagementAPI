## Activity 1: Writing and Enhancing API Code with Copilot
Copilot helped create the user management API by defining the User model and implementing the UsersController. 
It explained how to retrieve all users with GET /api/users and a specific user with GET /api/users/{id}. It also showed how to add a POST endpoint for creating users, initialize an in-memory user list, and use CreatedAtAction to return the URL of a newly created user. 
It has also provided guidance on implementing a PUT endpoint for updating users and a DELETE endpoint for removing users. 
It helped me better understand the difference between http and https requests. 
It also helped me write a good .http file to test the APIs. 

## Activity 2: Debugging API Code with Copilot
Copilot suggested using model validation attributes to ensure data integrity and provided examples of error handling for invalid requests. 
CreateUserRequest class created with validation attributes to ensure that the name and email fields are required and that the email field is in a valid email format.
Duplicate Emails