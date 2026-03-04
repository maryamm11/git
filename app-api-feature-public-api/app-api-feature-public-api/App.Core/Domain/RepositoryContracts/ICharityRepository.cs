namespace App.Core.RepositoryContracts
{
    /// <summary>
    /// Repository contract for charity data access.
    /// </summary>
    public interface ICharityRepository
    {
        /// <summary>
        /// Returns the total count of verified charities on the platform.
        /// Used for platform statistics.
        /// </summary>
        Task<int> CountVerifiedCharitiesAsync();
    }
}
