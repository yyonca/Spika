using Microsoft.EntityFrameworkCore;
using Spika.Domain.Entities;

namespace Spika.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
