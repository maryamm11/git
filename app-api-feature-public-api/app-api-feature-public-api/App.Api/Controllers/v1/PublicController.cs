using App.Core.DTO.Request;
using App.Core.DTO.Response;
using App.Core.DTO.ResultPattern;
using App.Core.ServiceContracts;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace App.Api.Controllers.V1
{
    /// <summary>
    /// Public endpoints accessible without authentication.
    /// </summary>
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/public")]
    public class PublicController : CustomControllerBase
    {
        private readonly IPublicService _publicService;

        public PublicController(IPublicService publicService)
        {
            _publicService = publicService;
        }

        /// <summary>
        /// Returns platform-wide statistics (total charities, donors, requests, offers, donations).
        /// </summary>
        /// <response code="200">Statistics retrieved successfully.</response>
        /// <response code="500">Unexpected server error.</response>
        [HttpGet("statistics")]
        [ProducesResponseType(typeof(ApiResponse<StatisticsResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetStatistics()
        {
            var result = await _publicService.GetStatisticsAsync();
            return StatusCode((int)result.StatusCode, result.Response);
        }

        /// <summary>
        /// Browse all approved charity requests with optional filters and pagination.
        /// </summary>
        /// <param name="query">Filtering and pagination parameters.</param>
        /// <response code="200">Requests retrieved successfully.</response>
        /// <response code="400">Invalid pagination parameters.</response>
        /// <response code="500">Unexpected server error.</response>
        [HttpGet("requests")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CharityNeedResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetApprovedRequests([FromQuery] GetApprovedRequestsQueryDto query)
        {
            var result = await _publicService.GetApprovedRequestsAsync(query);
            return StatusCode((int)result.StatusCode, result.Response);
        }

        /// <summary>
        /// Returns the full details of a single approved charity request by ID.
        /// </summary>
        /// <param name="id">Unique identifier of the charity need.</param>
        /// <response code="200">Request retrieved successfully.</response>
        /// <response code="404">Request not found.</response>
        /// <response code="500">Unexpected server error.</response>
        [HttpGet("requests/{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<CharityNeedDetailResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetRequestById(Guid id)
        {
            var result = await _publicService.GetRequestByIdAsync(id);
            return StatusCode((int)result.StatusCode, result.Response);
        }

        /// <summary>
        /// Browse all approved donation offers with optional filters and pagination.
        /// </summary>
        /// <param name="query">Filtering and pagination parameters.</param>
        /// <response code="200">Offers retrieved successfully.</response>
        /// <response code="400">Invalid pagination parameters.</response>
        /// <response code="500">Unexpected server error.</response>
        [HttpGet("offers")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<OfferResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetApprovedOffers([FromQuery] GetApprovedOffersQueryDto query)
        {
            var result = await _publicService.GetApprovedOffersAsync(query);
            return StatusCode((int)result.StatusCode, result.Response);
        }

        /// <summary>
        /// Returns the full details of a single approved donation offer by ID.
        /// </summary>
        /// <param name="id">Unique identifier of the offer.</param>
        /// <response code="200">Offer retrieved successfully.</response>
        /// <response code="404">Offer not found.</response>
        /// <response code="500">Unexpected server error.</response>
        [HttpGet("offers/{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<OfferResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetOfferById(Guid id)
        {
            var result = await _publicService.GetOfferByIdAsync(id);
            return StatusCode((int)result.StatusCode, result.Response);
        }
    }
}