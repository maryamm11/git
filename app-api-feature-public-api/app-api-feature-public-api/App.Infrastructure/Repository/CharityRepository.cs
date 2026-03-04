using App.Core.RepositoryContracts;
using App.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Repository
{
    /// <summary>
    /// EF Core implementation of the charity repository.
    /// </summary>
    public class CharityRepository : ICharityRepository
    {
        private readonly ApplicationDbContext _context;

        public CharityRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc/>
        public async Task<int> CountVerifiedCharitiesAsync()
        {
            return await _context.Charities
                .CountAsync(c => c.IsVerified);
        }
    }
}
