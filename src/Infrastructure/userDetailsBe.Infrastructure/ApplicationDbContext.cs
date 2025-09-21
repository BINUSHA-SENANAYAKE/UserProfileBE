using Microsoft.EntityFrameworkCore;

namespace userDetailsBe.Infrastructure;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<PersonProfile> PersonProfiles => Set<PersonProfile>();
}

public class PersonProfile
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // required
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // optional
    public string? Title { get; set; }
    public string? Phone { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Department { get; set; }
    public string? Notes { get; set; }

    // audit
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
