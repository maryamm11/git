using App.Core.RepositoryContracts;
using App.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Repository
{
    /// <summary>
    /// EF Core implementation of the donor organization repository.
    /// </summary>
    public class DonorOrganizationRepository : IDonorOrganizationRepository
    {
        private readonly ApplicationDbContext _context;

        public DonorOrganizationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc/>
        public async Task<int> CountVerifiedDonorsAsync()
        {
            return await _context.DonorOrganizations
                .CountAsync(d => d.IsVerified);
        }
    }
}
