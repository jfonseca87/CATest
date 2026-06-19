using CA.Test.Domain.Projects;
using Microsoft.EntityFrameworkCore;

namespace CA.Test.Infrastructure.Projects;

public class ProjectRepository(TimesheetDbContext db) : IProjectRepository
{
    public async Task AddAsync(Project entity, CancellationToken cancellationToken = default)
    {
        db.Set<Project>().Add(entity);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var project = await GetByIdAsync(id, cancellationToken);
        if (project is null)
        {
            return;
        }

        db.Set<Project>().Remove(project);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<Project>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Set<Project>().ToListAsync(cancellationToken);
    

    public async Task<Project> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        (await db.Set<Project>().FirstOrDefaultAsync(x => x.Id == id, cancellationToken))!;
    

    public Task UpdateAsync(Project entity, CancellationToken cancellationToken = default)
    {
        db.Entry(entity).State = EntityState.Modified;
        return db.SaveChangesAsync(cancellationToken);
    }
}