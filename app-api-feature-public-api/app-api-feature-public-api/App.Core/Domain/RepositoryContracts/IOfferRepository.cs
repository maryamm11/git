using App.Core.Domain.Entities;

namespace App.Core.RepositoryContracts
{
    /// <summary>
    /// Repository contract for donation offer data access.
    /// </summary>
    public interface IOfferRepository
    {
        /// <summary>
        /// Returns a paginated list of approved offers with optional filters.
        /// </summary>
        Task<IEnumerable<Offer>> GetApprovedOffersAsync(
            string? category,
            string? city,
            string? governorate,
            string? search,
            int page,
            int pageSize);

        /// <summary>
        /// Returns the total count of approved offers matching the given filters.
        /// Used by the service layer to build pagination metadata.
        /// </summary>
        Task<int> CountApprovedOffersAsync(
            string? category,
            string? city,
            string? governorate,
            string? search);

        /// <summary>
        /// Returns a single approved offer by its ID, including donor and user info.
        /// Returns null if not found or not approved.
        /// </summary>
        Task<Offer?> GetOfferByIdAsync(Guid id);

        /// <summary>
        /// Returns the total count of active (approved) offers on the platform.
        /// Used for platform statistics.
        /// </summary>
        Task<int> CountActiveOffersAsync();

        /// <summary>
        /// Returns the total quantity of items donated across all fulfilled (closed) offers.
        /// Used for platform statistics.
        /// </summary>
        Task<int> CountTotalItemsDonatedAsync();

        /// <summary>
        /// Returns the total number of fulfilled donation applications (matches).
        /// Used for platform statistics.
        /// </summary>
        Task<int> CountTotalDonationsAsync();
    }
}
