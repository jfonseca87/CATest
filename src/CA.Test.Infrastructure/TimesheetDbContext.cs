using CA.Test.Domain.Projects;
using CA.Test.Domain.Timesheets;
using CA.Test.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace CA.Test.Infrastructure;

public class TimesheetDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Project> Projects { get; set; }
    public DbSet<Domain.Tasks.Task> Tasks { get; set; }
    public DbSet<Timesheet> Timesheets { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TimesheetDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}