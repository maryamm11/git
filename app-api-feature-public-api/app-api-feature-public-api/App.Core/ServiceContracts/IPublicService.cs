using App.Core.DTO.Request;
using App.Core.DTO.Response;
using App.Core.DTO.ResultPattern;

namespace App.Core.ServiceContracts
{
    /// <summary>
    /// Service contract for public-facing endpoints accessible without authentication.
    /// </summary>
    public interface IPublicService
    {
        /// <summary>
        /// Returns a paginated list of approved charity needs visible to the public.
        /// </summary>
        /// <param name="query">Filtering and pagination parameters.</param>
        Task<ServiceResult<IEnumerable<CharityNeedResponseDto>>> GetApprovedRequestsAsync(
            GetApprovedRequestsQueryDto query);

        /// <summary>
        /// Returns platform-wide statistics for the public landing page.
        /// </summary>
        Task<ServiceResult<StatisticsResponseDto>> GetStatisticsAsync();

        /// <summary>
        /// Returns a paginated list of approved donation offers visible to the public.
        /// </summary>
        /// <param name="query">Filtering and pagination parameters.</param>
        Task<ServiceResult<IEnumerable<OfferResponseDto>>> GetApprovedOffersAsync(
            GetApprovedOffersQueryDto query);

        /// <summary>
        /// Returns the full detail of a single approved charity need by ID.
        /// </summary>
        /// <param name="id">Unique identifier of the charity need.</param>
        Task<ServiceResult<CharityNeedDetailResponseDto>> GetRequestByIdAsync(Guid id);

        /// <summary>
        /// Returns the full detail of a single approved donation offer by ID.
        /// </summary>
        /// <param name="id">Unique identifier of the offer.</param>
        Task<ServiceResult<OfferResponseDto>> GetOfferByIdAsync(Guid id);
    }
}