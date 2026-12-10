using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class UsersController(
    IUserService userService,
    ILogger<UsersController> logger) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<UserResponse>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyCollection<UserResponse>> GetAll(CancellationToken cancellationToken)
    {
        try
        {
            return Ok(userService.GetAll(cancellationToken));
        }
        catch (InvalidOperationException exception)
        {
            return HandleServiceFailure(exception, "retrieve users");
        }
    }

    [HttpGet("{id:int}", Name = nameof(GetById))]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<UserResponse> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var user = userService.GetById(id, cancellationToken);
            return user is null ? NotFound() : Ok(user);
        }
        catch (InvalidOperationException exception)
        {
            return HandleServiceFailure(exception, "retrieve a user");
        }
    }

    [HttpPost]
    [ProducesResponseType<UserResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<UserResponse> Create(
        CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var user = userService.Create(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        catch (ArgumentException exception)
        {
            logger.LogWarning(exception, "Invalid user data supplied for creation.");
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid user data",
                Detail = "The supplied user data is invalid."
            });
        }
        catch (ValidationException exception)
        {
            return HandleValidationFailure(exception, "create a user");
        }
        catch (InvalidOperationException exception)
        {
            return HandleServiceFailure(exception, "create a user");
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<UserResponse> Update(
        int id,
        UpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var user = userService.Update(id, request, cancellationToken);
            return user is null ? NotFound() : Ok(user);
        }
        catch (ArgumentException exception)
        {
            logger.LogWarning(exception, "Invalid user data supplied for update.");
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid user data",
                Detail = "The supplied user data is invalid."
            });
        }
        catch (ValidationException exception)
        {
            return HandleValidationFailure(exception, "update a user");
        }
        catch (InvalidOperationException exception)
        {
            return HandleServiceFailure(exception, "update a user");
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            return userService.Delete(id, cancellationToken) ? NoContent() : NotFound();
        }
        catch (InvalidOperationException exception)
        {
            return HandleServiceFailure(exception, "delete a user");
        }
    }

    private ObjectResult HandleServiceFailure(InvalidOperationException exception, string operation)
    {
        logger.LogError(exception, "Failed to {Operation}.", operation);
        return StatusCode(
            StatusCodes.Status500InternalServerError,
            new { error = "Internal server error." });
    }

    private BadRequestObjectResult HandleValidationFailure(
        ValidationException exception,
        string operation)
    {
        logger.LogWarning(exception, "Invalid user data supplied to {Operation}.", operation);

        var field = exception.ValidationResult?.MemberNames.FirstOrDefault() ?? "user";
        var errors = new Dictionary<string, string[]> { [field] = new[] { exception.Message } };
        var problemDetails = new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "User validation failed."
        };

        return BadRequest(problemDetails);
    }
}
