using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Data;
using UserManagementAPI.Models;
using Microsoft.AspNetCore.Authorization;

namespace UserManagementAPI.Controllers;


[Authorize]
[ApiController]
[Route("api/[controller]")]
public sealed class UsersController(AppDbContext db) : ControllerBase
{
    //private static readonly List<User> Users =
    //[
    //    new User
    //    {
    //        Id = 1,
    //        Name = "Mario Rossi",
    //        Email = "mario.rossi@example.com"
    //    },
    //    new User
    //    {
    //        Id = 2,
    //        Name = "Laura Bianchi",
    //        Email = "laura.bianchi@example.com"
    //    },
    //    new User
    //    {
    //        Id = 3,
    //        Name = "Giuseppe Verdi",
    //        Email = "giuseppe.verdi@example.com"
    //    }
    //];

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetUsers(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
    {
        if (page < 1)
        {
            return BadRequest(new
            {
                message = "Page must be greater than or equal to 1."
            });
        }

        if (pageSize < 1 || pageSize > 100)
        {
            return BadRequest(new
            {
                message = "Page size must be between 1 and 100."
            });
        }

        var totalCount = await db.Users.CountAsync();

        var users = await db.Users
            .AsNoTracking()
            .OrderBy(user => user.Name)
            .ThenBy(user => user.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return Ok(new
        {
            page,
            pageSize,
            totalCount,
            totalPages,
            items = users
        });
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    
    public async Task<ActionResult<User>> GetUserById(Guid id)
    {
        var user = await db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);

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
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<User>> CreateUser(CreateUserRequest request)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var emailExists = await db.Users.AnyAsync(user =>
            user.Email == normalizedEmail);

        if (emailExists)
        {
            return Conflict(new
            {
                message = $"A user with the email '{normalizedEmail}' already exists."
            });
        }

        var createdUser = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Email = normalizedEmail
        };

        db.Users.Add(createdUser);
        await db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetUserById),
            new { id = createdUser.Id },
            createdUser);
    }


    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<User>> UpdateUser(Guid id, User user)
    {
        var existingUser = await db.Users.FindAsync(id);

        if (existingUser is null)
        {
            return NotFound(new
            {
                message = $"User with ID {id} not found."
            });
        }

        var normalizedEmail = user.Email.Trim().ToLowerInvariant();

        var emailExists = await db.Users.AnyAsync(existingUser =>
            existingUser.Id != id &&
            existingUser.Email == normalizedEmail);

        if (emailExists)
        {
            return Conflict(new
            {
                message = $"The email '{normalizedEmail}' is already registered."
            });
        }

        existingUser.Name = user.Name.Trim();
        existingUser.Email = normalizedEmail;

        await db.SaveChangesAsync();

        return Ok(existingUser);

    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        var user = await db.Users.FindAsync(id);

        if (user is null)
        {
            return NotFound(new
            {
                message = $"User with ID {id} not found."
            });
        }

        db.Users.Remove(user);
        await db.SaveChangesAsync();

        return NoContent();
    }

}
