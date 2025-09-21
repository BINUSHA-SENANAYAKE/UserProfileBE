using Microsoft.AspNetCore.Mvc;
using userDetailsBe.Infrastructure;
using userDetailsBe.WebApi.Models;

namespace userDetailsBe.WebApi.Controllers;

[ApiController]
[Route("api/user-profiles")]
public class UserProfilesController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public UserProfilesController(ApplicationDbContext db) => _db = db;

    // POST /api/user-profiles
    [HttpPost]
    public async Task<ActionResult<UserProfileResponse>> Create([FromBody] CreateUserProfileRequest request)
    {
        // Model validation is automatic: if FirstName/LastName/Email are missing, you'll get 400.

        var entity = new PersonProfile
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim(),
            Title = request.Title,
            Phone = request.Phone,
            DateOfBirth = request.DateOfBirth,
            Department = request.Department,
            Notes = request.Notes
        };

        _db.PersonProfiles.Add(entity);
        await _db.SaveChangesAsync();

        var response = new UserProfileResponse
        {
            Id = entity.Id,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            Email = entity.Email
        };

        // return 201 Created with a location header
        return Created($"/api/user-profiles/{entity.Id}", response);
    }
}
