namespace App.Core.RepositoryContracts
{
    /// <summary>
    /// Repository contract for donor organization data access.
    /// </summary>
    public interface IDonorOrganizationRepository
    {
        /// <summary>
        /// Returns the total count of verified donor organizations on the platform.
        /// Used for platform statistics.
        /// </summary>
        Task<int> CountVerifiedDonorsAsync();
    }
}
