using App.Core.DTO.Request;
using App.Core.DTO.Response;
using App.Core.DTO.ResultPattern;
using App.Core.RepositoryContracts;
using App.Core.ServiceContracts;

namespace App.Core.Services
{
    /// <summary>
    /// Handles public-facing business logic accessible without authentication.
    /// </summary>
    public class PublicService : IPublicService
    {
        private readonly ICharityNeedRepository _charityNeedRepository;
        private readonly IOfferRepository _offerRepository;
        private readonly ICharityRepository _charityRepository;
        private readonly IDonorOrganizationRepository _donorOrganizationRepository;

        private const int MaxPageSize = 50;

        public PublicService(
            ICharityNeedRepository charityNeedRepository,
            IOfferRepository offerRepository,
            ICharityRepository charityRepository,
            IDonorOrganizationRepository donorOrganizationRepository)
        {
            _charityNeedRepository = charityNeedRepository;
            _offerRepository = offerRepository;
            _charityRepository = charityRepository;
            _donorOrganizationRepository = donorOrganizationRepository;
        }

        /// <inheritdoc/>
        public async Task<ServiceResult<IEnumerable<CharityNeedResponseDto>>> GetApprovedRequestsAsync(
            GetApprovedRequestsQueryDto query)
        {
            try
            {
                if (query.Page <= 0)
                    return ServiceResult<IEnumerable<CharityNeedResponseDto>>.InvalidPage();

                if (query.PageSize <= 0)
                    return ServiceResult<IEnumerable<CharityNeedResponseDto>>.InvalidPageSize();

                if (query.PageSize > MaxPageSize)
                    return ServiceResult<IEnumerable<CharityNeedResponseDto>>.PageSizeTooLarge();

                var items = await _charityNeedRepository.GetApprovedRequestsAsync(
                    query.Category,
                    query.Search,
                    query.Page,
                    query.PageSize);

                var totalCount = await _charityNeedRepository.CountApprovedRequestsAsync(
                    query.Category,
                    query.Search);

                var data = items.Select(cn => new CharityNeedResponseDto
                {
                    CharityNeedId = cn.CharityNeedId,
                    CharityName = cn.Charity.CharityName,
                    ProductName = cn.ProductName,
                    Category = cn.Category,
                    City = cn.Charity.ApplicationUser.City,
                    Governorate = cn.Charity.ApplicationUser.Governorate,
                    Quantity = cn.Quantity,
                    Priority = cn.Priority,
                    Status = cn.Status,
                    CreatedAt = cn.CreatedAt
                });

                var pagination = PaginationInfo.Create(query.Page, query.PageSize, totalCount);

                return ServiceResult<IEnumerable<CharityNeedResponseDto>>
                    .SuccessPaginated("Requests retrieved successfully", data, pagination);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<CharityNeedResponseDto>>
                    .Internal("An unexpected error occurred", new { message = ex.Message });
            }
        }

        /// <inheritdoc/>
        public async Task<ServiceResult<StatisticsResponseDto>> GetStatisticsAsync()
        {
            try
            {
                var activeRequests = await _charityNeedRepository.CountActiveRequestsAsync();
                var activeOffers = await _offerRepository.CountActiveOffersAsync();
                var totalCharities = await _charityRepository.CountVerifiedCharitiesAsync();
                var totalDonors = await _donorOrganizationRepository.CountVerifiedDonorsAsync();
                var totalDonations = await _offerRepository.CountTotalDonationsAsync();
                var totalItemsDonated = await _offerRepository.CountTotalItemsDonatedAsync();

                var data = new StatisticsResponseDto
                {
                    ActiveRequests = activeRequests,
                    ActiveOffers = activeOffers,
                    TotalCharities = totalCharities,
                    TotalDonors = totalDonors,
                    TotalDonations = totalDonations,
                    TotalItemsDonated = totalItemsDonated
                };

                return ServiceResult<StatisticsResponseDto>
                    .Success("Statistics retrieved successfully", data);
            }
            catch (Exception ex)
            {
                return ServiceResult<StatisticsResponseDto>
                    .Internal("An unexpected error occurred", new { message = ex.Message });
            }
        }

        /// <inheritdoc/>
        public async Task<ServiceResult<IEnumerable<OfferResponseDto>>> GetApprovedOffersAsync(
            GetApprovedOffersQueryDto query)
        {
            try
            {
                if (query.Page <= 0)
                    return ServiceResult<IEnumerable<OfferResponseDto>>.InvalidPage();

                if (query.PageSize <= 0)
                    return ServiceResult<IEnumerable<OfferResponseDto>>.InvalidPageSize();

                if (query.PageSize > MaxPageSize)
                    return ServiceResult<IEnumerable<OfferResponseDto>>.PageSizeTooLarge();

                var items = await _offerRepository.GetApprovedOffersAsync(
                    query.Category,
                    query.City,
                    query.Governorate,
                    query.Search,
                    query.Page,
                    query.PageSize);

                var totalCount = await _offerRepository.CountApprovedOffersAsync(
                    query.Category,
                    query.City,
                    query.Governorate,
                    query.Search);

                var data = items.Select(o => new OfferResponseDto
                {
                    OfferId = o.OfferId,
                    DonorName = o.DonorOrganization.DonorName,
                    ProductName = o.ProductName,
                    Category = o.Category,
                    City = o.DonorOrganization.ApplicationUser.City,
                    Governorate = o.DonorOrganization.ApplicationUser.Governorate,
                    Quantity = o.Quantity,
                    ProductImage = o.ProductImage,
                    ExpiryDate = o.ExpiryDate,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt
                });

                var pagination = PaginationInfo.Create(query.Page, query.PageSize, totalCount);

                return ServiceResult<IEnumerable<OfferResponseDto>>
                    .SuccessPaginated("Offers retrieved successfully", data, pagination);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<OfferResponseDto>>
                    .Internal("An unexpected error occurred", new { message = ex.Message });
            }
        }

        /// <inheritdoc/>
        public async Task<ServiceResult<CharityNeedDetailResponseDto>> GetRequestByIdAsync(Guid id)
        {
            try
            {
                var cn = await _charityNeedRepository.GetRequestByIdAsync(id);

                if (cn is null)
                    return ServiceResult<CharityNeedDetailResponseDto>
                        .NotFound("Request not found.");

                var data = new CharityNeedDetailResponseDto
                {
                    CharityNeedId = cn.CharityNeedId,
                    CharityName = cn.Charity.CharityName,
                    CharityDescription = cn.Charity.CharityDescription,
                    ProductName = cn.ProductName,
                    Category = cn.Category,
                    City = cn.Charity.ApplicationUser.City,
                    Governorate = cn.Charity.ApplicationUser.Governorate,
                    Quantity = cn.Quantity,
                    Priority = cn.Priority,
                    Status = cn.Status,
                    CreatedAt = cn.CreatedAt
                };

                return ServiceResult<CharityNeedDetailResponseDto>
                    .Success("Request retrieved successfully", data);
            }
            catch (Exception ex)
            {
                return ServiceResult<CharityNeedDetailResponseDto>
                    .Internal("An unexpected error occurred", new { message = ex.Message });
            }
        }

        /// <inheritdoc/>
        public async Task<ServiceResult<OfferResponseDto>> GetOfferByIdAsync(Guid id)
        {
            try
            {
                var offer = await _offerRepository.GetOfferByIdAsync(id);

                if (offer is null)
                    return ServiceResult<OfferResponseDto>
                        .NotFound("Offer not found.");

                var data = new OfferResponseDto
                {
                    OfferId = offer.OfferId,
                    DonorName = offer.DonorOrganization.DonorName,
                    ProductName = offer.ProductName,
                    Category = offer.Category,
                    City = offer.DonorOrganization.ApplicationUser.City,
                    Governorate = offer.DonorOrganization.ApplicationUser.Governorate,
                    Quantity = offer.Quantity,
                    ProductImage = offer.ProductImage,
                    ExpiryDate = offer.ExpiryDate,
                    Status = offer.Status,
                    CreatedAt = offer.CreatedAt
                };

                return ServiceResult<OfferResponseDto>
                    .Success("Offer retrieved successfully", data);
            }
            catch (Exception ex)
            {
                return ServiceResult<OfferResponseDto>
                    .Internal("An unexpected error occurred", new { message = ex.Message });
            }
        }
    }
}