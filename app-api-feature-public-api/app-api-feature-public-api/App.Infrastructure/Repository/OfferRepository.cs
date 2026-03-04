using App.Core.Domain.Entities;
using App.Core.RepositoryContracts;
using App.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Repository
{
    /// <summary>
    /// EF Core implementation of the offer repository.
    /// </summary>
    public class OfferRepository : IOfferRepository
    {
        private readonly ApplicationDbContext _context;

        public OfferRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<Offer>> GetApprovedOffersAsync(
            string? category,
            string? city,
            string? governorate,
            string? search,
            int page,
            int pageSize)
        {
            return await BuildApprovedQuery(category, city, governorate, search)
                .OrderByDescending(o => o.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<int> CountApprovedOffersAsync(
            string? category,
            string? city,
            string? governorate,
            string? search)
        {
            return await BuildApprovedQuery(category, city, governorate, search).CountAsync();
        }

        /// <inheritdoc/>
        public async Task<Offer?> GetOfferByIdAsync(Guid id)
        {
            return await _context.Offers
                .Include(o => o.DonorOrganization)
                    .ThenInclude(d => d.ApplicationUser)
                .FirstOrDefaultAsync(o => o.OfferId == id && o.Status == "approved");
        }

        /// <inheritdoc/>
        public async Task<int> CountActiveOffersAsync()
        {
            return await _context.Offers
                .CountAsync(o => o.Status == "approved");
        }

        /// <inheritdoc/>
        public async Task<int> CountTotalItemsDonatedAsync()
        {
            // Sum the quantity of all offers that have been closed/fulfilled
            var result = await _context.Offers
                .Where(o => o.Status == "closed")
                .SumAsync(o => (int?)o.Quantity);

            return result ?? 0;
        }

        /// <inheritdoc/>
        public async Task<int> CountTotalDonationsAsync()
        {
            // Count total fulfilled offer applications (matches)
            return await _context.OfferApplications.CountAsync();
        }

        /// <summary>
        /// Builds the base approved-offers query with optional filters.
        /// Shared between data and count queries to keep filters consistent.
        /// </summary>
        private IQueryable<Offer> BuildApprovedQuery(
            string? category,
            string? city,
            string? governorate,
            string? search)
        {
            var query = _context.Offers
                .Include(o => o.DonorOrganization)
                    .ThenInclude(d => d.ApplicationUser)
                .Where(o => o.Status == "approved");

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(o => o.Category == category.Trim().ToLower());

            if (!string.IsNullOrWhiteSpace(city))
                query = query.Where(o => o.DonorOrganization.ApplicationUser.City == city.Trim());

            if (!string.IsNullOrWhiteSpace(governorate))
                query = query.Where(o => o.DonorOrganization.ApplicationUser.Governorate == governorate.Trim());

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(o => o.ProductName.Contains(search.Trim()));

            return query;
        }
    }
}
