using App.Core.Domain.Entities;
using App.Core.Domain.IdentityEntities;
using App.Core.DTO.Request;
using App.Core.RepositoryContracts;
using App.Core.Services;
using Moq;

namespace App.Services.Tests
{
    public class PublicServiceTests
    {
        // ─── Helpers ──────────────────────────────────────────────────────────

        private static Mock<ICharityNeedRepository> MockNeedRepo() => new();
        private static Mock<IOfferRepository> MockOfferRepo() => new();
        private static Mock<ICharityRepository> MockCharityRepo() => new();
        private static Mock<IDonorOrganizationRepository> MockDonorRepo() => new();

        private static PublicService CreateService(
            Mock<ICharityNeedRepository>? needRepo = null,
            Mock<IOfferRepository>? offerRepo = null,
            Mock<ICharityRepository>? charityRepo = null,
            Mock<IDonorOrganizationRepository>? donorRepo = null)
            => new PublicService(
                (needRepo ?? MockNeedRepo()).Object,
                (offerRepo ?? MockOfferRepo()).Object,
                (charityRepo ?? MockCharityRepo()).Object,
                (donorRepo ?? MockDonorRepo()).Object);

        private static GetApprovedRequestsQueryDto ValidRequestQuery(
            int page = 1, int pageSize = 10,
            string? category = null, string? search = null)
            => new() { Page = page, PageSize = pageSize, Category = category, Search = search };

        private static GetApprovedOffersQueryDto ValidOfferQuery(
            int page = 1, int pageSize = 10,
            string? category = null, string? city = null,
            string? governorate = null, string? search = null)
            => new() { Page = page, PageSize = pageSize, Category = category, City = city, Governorate = governorate, Search = search };

        private static List<CharityNeed> FakeNeeds(int count = 3) =>
            Enumerable.Range(1, count).Select(i => new CharityNeed
            {
                CharityNeedId = Guid.NewGuid(),
                Category = "food",
                ProductName = $"Product {i}",
                Quantity = i * 10,
                Priority = "urgent",
                Status = "approved",
                CreatedAt = DateTime.UtcNow.AddDays(-i),
                Charity = new Charity
                {
                    CharityName = $"Charity {i}",
                    CharityDescription = "A charity",
                    ApplicationUser = new ApplicationUser { City = "Cairo", Governorate = "Cairo" }
                }
            }).ToList();

        private static List<Offer> FakeOffers(int count = 3) =>
            Enumerable.Range(1, count).Select(i => new Offer
            {
                OfferId = Guid.NewGuid(),
                Category = "food",
                ProductName = $"Offer Product {i}",
                Quantity = i * 5,
                ExpiryDate = DateTime.UtcNow.AddDays(30),
                Status = "approved",
                CreatedAt = DateTime.UtcNow.AddDays(-i),
                DonorOrganization = new DonorOrganization
                {
                    DonorName = $"Donor {i}",
                    ApplicationUser = new ApplicationUser { City = "Alexandria", Governorate = "Alexandria" }
                }
            }).ToList();

        // ─── GetApprovedRequestsAsync ─────────────────────────────────────────

        [Fact]
        public async Task GetApprovedRequestsAsync_ReturnsSuccess_WithCorrectPagination()
        {
            var mockRepo = MockNeedRepo();
            mockRepo.Setup(r => r.GetApprovedRequestsAsync(null, null, 2, 5)).ReturnsAsync(FakeNeeds(5));
            mockRepo.Setup(r => r.CountApprovedRequestsAsync(null, null)).ReturnsAsync(25);
            var service = CreateService(needRepo: mockRepo);

            var result = await service.GetApprovedRequestsAsync(ValidRequestQuery(page: 2, pageSize: 5));

            Assert.Equal(System.Net.HttpStatusCode.OK, result.StatusCode);
            Assert.True(result.Response.Success);
            Assert.Equal(5, result.Response.Data!.Count());
            Assert.Equal(2, result.Response.Pagination!.Page);
            Assert.Equal(25, result.Response.Pagination.TotalCount);
            Assert.Equal(5, result.Response.Pagination.TotalPages);
            Assert.True(result.Response.Pagination.HasNext);
            Assert.True(result.Response.Pagination.HasPrevious);
        }

        [Fact]
        public async Task GetApprovedRequestsAsync_ReturnsBadRequest_WhenPageInvalid()
        {
            var result = await CreateService().GetApprovedRequestsAsync(ValidRequestQuery(page: 0));
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, result.StatusCode);
        }

        [Fact]
        public async Task GetApprovedRequestsAsync_ReturnsBadRequest_WhenPageSizeInvalid()
        {
            var result = await CreateService().GetApprovedRequestsAsync(ValidRequestQuery(pageSize: 0));
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, result.StatusCode);
        }

        [Fact]
        public async Task GetApprovedRequestsAsync_ReturnsBadRequest_WhenPageSizeExceedsLimit()
        {
            var result = await CreateService().GetApprovedRequestsAsync(ValidRequestQuery(pageSize: 51));
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, result.StatusCode);
        }

        [Fact]
        public async Task GetApprovedRequestsAsync_ReturnsInternalError_WhenRepositoryThrows()
        {
            var mockRepo = MockNeedRepo();
            mockRepo.Setup(r => r.GetApprovedRequestsAsync(
                    It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<int>(), It.IsAny<int>()))
                .ThrowsAsync(new Exception("DB error"));

            var result = await CreateService(needRepo: mockRepo).GetApprovedRequestsAsync(ValidRequestQuery());

            Assert.Equal(System.Net.HttpStatusCode.InternalServerError, result.StatusCode);
        }

        // ─── GetStatisticsAsync ───────────────────────────────────────────────

        [Fact]
        public async Task GetStatisticsAsync_ReturnsSuccess_WithCorrectCounts()
        {
            var needRepo = MockNeedRepo();
            needRepo.Setup(r => r.CountActiveRequestsAsync()).ReturnsAsync(10);

            var offerRepo = MockOfferRepo();
            offerRepo.Setup(r => r.CountActiveOffersAsync()).ReturnsAsync(5);
            offerRepo.Setup(r => r.CountTotalDonationsAsync()).ReturnsAsync(50);
            offerRepo.Setup(r => r.CountTotalItemsDonatedAsync()).ReturnsAsync(200);

            var charityRepo = MockCharityRepo();
            charityRepo.Setup(r => r.CountVerifiedCharitiesAsync()).ReturnsAsync(20);

            var donorRepo = MockDonorRepo();
            donorRepo.Setup(r => r.CountVerifiedDonorsAsync()).ReturnsAsync(15);

            var service = CreateService(needRepo, offerRepo, charityRepo, donorRepo);
            var result = await service.GetStatisticsAsync();

            Assert.Equal(System.Net.HttpStatusCode.OK, result.StatusCode);
            Assert.True(result.Response.Success);
            Assert.Equal(10, result.Response.Data!.ActiveRequests);
            Assert.Equal(5, result.Response.Data.ActiveOffers);
            Assert.Equal(20, result.Response.Data.TotalCharities);
            Assert.Equal(15, result.Response.Data.TotalDonors);
            Assert.Equal(50, result.Response.Data.TotalDonations);
            Assert.Equal(200, result.Response.Data.TotalItemsDonated);
        }

        [Fact]
        public async Task GetStatisticsAsync_ReturnsInternalError_WhenRepositoryThrows()
        {
            var needRepo = MockNeedRepo();
            needRepo.Setup(r => r.CountActiveRequestsAsync()).ThrowsAsync(new Exception("DB error"));

            var result = await CreateService(needRepo: needRepo).GetStatisticsAsync();

            Assert.Equal(System.Net.HttpStatusCode.InternalServerError, result.StatusCode);
        }

        // ─── GetApprovedOffersAsync ───────────────────────────────────────────

        [Fact]
        public async Task GetApprovedOffersAsync_ReturnsSuccess_WithCorrectPagination()
        {
            var offerRepo = MockOfferRepo();
            offerRepo.Setup(r => r.GetApprovedOffersAsync(null, null, null, null, 1, 10))
                .ReturnsAsync(FakeOffers(3));
            offerRepo.Setup(r => r.CountApprovedOffersAsync(null, null, null, null))
                .ReturnsAsync(3);

            var service = CreateService(offerRepo: offerRepo);
            var result = await service.GetApprovedOffersAsync(ValidOfferQuery());

            Assert.Equal(System.Net.HttpStatusCode.OK, result.StatusCode);
            Assert.True(result.Response.Success);
            Assert.Equal(3, result.Response.Data!.Count());
            Assert.Equal(1, result.Response.Pagination!.TotalPages);
        }

        [Fact]
        public async Task GetApprovedOffersAsync_ReturnsBadRequest_WhenPageInvalid()
        {
            var result = await CreateService().GetApprovedOffersAsync(ValidOfferQuery(page: 0));
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, result.StatusCode);
        }

        [Fact]
        public async Task GetApprovedOffersAsync_ReturnsBadRequest_WhenPageSizeInvalid()
        {
            var result = await CreateService().GetApprovedOffersAsync(ValidOfferQuery(pageSize: 0));
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, result.StatusCode);
        }

        [Fact]
        public async Task GetApprovedOffersAsync_ReturnsBadRequest_WhenPageSizeExceedsLimit()
        {
            var result = await CreateService().GetApprovedOffersAsync(ValidOfferQuery(pageSize: 51));
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, result.StatusCode);
        }

        [Fact]
        public async Task GetApprovedOffersAsync_ReturnsInternalError_WhenRepositoryThrows()
        {
            var offerRepo = MockOfferRepo();
            offerRepo.Setup(r => r.GetApprovedOffersAsync(
                    It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(),
                    It.IsAny<string?>(), It.IsAny<int>(), It.IsAny<int>()))
                .ThrowsAsync(new Exception("DB error"));

            var result = await CreateService(offerRepo: offerRepo).GetApprovedOffersAsync(ValidOfferQuery());

            Assert.Equal(System.Net.HttpStatusCode.InternalServerError, result.StatusCode);
        }

        // ─── GetRequestByIdAsync ──────────────────────────────────────────────

        [Fact]
        public async Task GetRequestByIdAsync_ReturnsSuccess_WhenFoundByValidId()
        {
            var fakeNeed = FakeNeeds(1).First();
            var needRepo = MockNeedRepo();
            needRepo.Setup(r => r.GetRequestByIdAsync(fakeNeed.CharityNeedId)).ReturnsAsync(fakeNeed);

            var service = CreateService(needRepo: needRepo);
            var result = await service.GetRequestByIdAsync(fakeNeed.CharityNeedId);

            Assert.Equal(System.Net.HttpStatusCode.OK, result.StatusCode);
            Assert.True(result.Response.Success);
            Assert.Equal(fakeNeed.CharityNeedId, result.Response.Data!.CharityNeedId);
            Assert.Equal(fakeNeed.Charity.CharityName, result.Response.Data.CharityName);
        }

        [Fact]
        public async Task GetRequestByIdAsync_ReturnsNotFound_WhenIdDoesNotExist()
        {
            var needRepo = MockNeedRepo();
            needRepo.Setup(r => r.GetRequestByIdAsync(It.IsAny<Guid>())).ReturnsAsync((CharityNeed?)null);

            var result = await CreateService(needRepo: needRepo).GetRequestByIdAsync(Guid.NewGuid());

            Assert.Equal(System.Net.HttpStatusCode.NotFound, result.StatusCode);
        }

        [Fact]
        public async Task GetRequestByIdAsync_ReturnsInternalError_WhenRepositoryThrows()
        {
            var needRepo = MockNeedRepo();
            needRepo.Setup(r => r.GetRequestByIdAsync(It.IsAny<Guid>()))
                .ThrowsAsync(new Exception("DB error"));

            var result = await CreateService(needRepo: needRepo).GetRequestByIdAsync(Guid.NewGuid());

            Assert.Equal(System.Net.HttpStatusCode.InternalServerError, result.StatusCode);
        }

        // ─── GetOfferByIdAsync ────────────────────────────────────────────────

        [Fact]
        public async Task GetOfferByIdAsync_ReturnsSuccess_WhenFoundByValidId()
        {
            var fakeOffer = FakeOffers(1).First();
            var offerRepo = MockOfferRepo();
            offerRepo.Setup(r => r.GetOfferByIdAsync(fakeOffer.OfferId)).ReturnsAsync(fakeOffer);

            var service = CreateService(offerRepo: offerRepo);
            var result = await service.GetOfferByIdAsync(fakeOffer.OfferId);

            Assert.Equal(System.Net.HttpStatusCode.OK, result.StatusCode);
            Assert.True(result.Response.Success);
            Assert.Equal(fakeOffer.OfferId, result.Response.Data!.OfferId);
            Assert.Equal(fakeOffer.DonorOrganization.DonorName, result.Response.Data.DonorName);
        }

        [Fact]
        public async Task GetOfferByIdAsync_ReturnsNotFound_WhenIdDoesNotExist()
        {
            var offerRepo = MockOfferRepo();
            offerRepo.Setup(r => r.GetOfferByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Offer?)null);

            var result = await CreateService(offerRepo: offerRepo).GetOfferByIdAsync(Guid.NewGuid());

            Assert.Equal(System.Net.HttpStatusCode.NotFound, result.StatusCode);
        }

        [Fact]
        public async Task GetOfferByIdAsync_ReturnsInternalError_WhenRepositoryThrows()
        {
            var offerRepo = MockOfferRepo();
            offerRepo.Setup(r => r.GetOfferByIdAsync(It.IsAny<Guid>()))
                .ThrowsAsync(new Exception("DB error"));

            var result = await CreateService(offerRepo: offerRepo).GetOfferByIdAsync(Guid.NewGuid());

            Assert.Equal(System.Net.HttpStatusCode.InternalServerError, result.StatusCode);
        }
    }
}