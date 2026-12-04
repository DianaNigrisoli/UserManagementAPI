using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UsersController : ControllerBase
{
    private static readonly List<User> Users =
    [
        new User
        {
            Id = 1,
            Name = "Mario Rossi",
            Email = "mario.rossi@example.com"
        },
        new User
        {
            Id = 2,
            Name = "Laura Bianchi",
            Email = "laura.bianchi@example.com"
        },
        new User
        {
            Id = 3,
            Name = "Giuseppe Verdi",
            Email = "giuseppe.verdi@example.com"
        }
    ];

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<User>> GetUsers()
    {
        return Ok(Users);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<User> GetUserById(int id)
    {
        var user = Users.FirstOrDefault(user => user.Id == id);

        if (user is null)
        {
            return NotFound(new
            {
                message = $"User with ID {id} not found."
            });
        }

        return Ok(user);
    }


    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public ActionResult<User> CreateUser(User user)
    {
        var newId = Users.Count == 0
            ? 1
            : Users.Max(existingUser => existingUser.Id) + 1;

        var createdUser = new User
        {
            Id = newId,
            Name = user.Name,
            Email = user.Email
        };

        Users.Add(createdUser);

        return CreatedAtAction(
            nameof(GetUserById), // to create the endpoint URL for the newly created user
            new { id = createdUser.Id },
            createdUser);
    }


    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<User> UpdateUser(int id, User user)
    {
        var userIndex = Users.FindIndex(u => u.Id == id);

        if (userIndex == -1)
        {
            return NotFound(new
            {
                message = $"User with ID {id} not found."
            });
        }

        var updatedUser = new User
        {
            Id = id,
            Name = user.Name,
            Email = user.Email
        };
        
        Users[userIndex] = updatedUser;

        return Ok(updatedUser);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<User> DeleteUser(int id)
    {
        var userIndex = Users.FindIndex(user => user.Id == id);

        if (userIndex == -1)
        {
            return NotFound(new
            {
                message = $"User with ID {id} not found."
            });
        }

        Users.RemoveAt(userIndex);
        return NoContent();
    }
}
