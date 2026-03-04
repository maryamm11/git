namespace App.Core.DTO.Response
{
    /// <summary>
    /// Represents the platform-wide statistics returned by the public statistics endpoint.
    /// </summary>
    public class StatisticsResponseDto
    {
        /// <summary>
        /// Total number of active (approved) donation requests on the platform.
        /// </summary>
        public int ActiveRequests { get; set; }

        /// <summary>
        /// Total number of active (approved) donation offers on the platform.
        /// </summary>
        public int ActiveOffers { get; set; }

        /// <summary>
        /// Total number of verified charities registered on the platform.
        /// </summary>
        public int TotalCharities { get; set; }

        /// <summary>
        /// Total number of verified donor organizations registered on the platform.
        /// </summary>
        public int TotalDonors { get; set; }

        /// <summary>
        /// Total number of fulfilled (matched) donation applications across all requests.
        /// </summary>
        public int TotalDonations { get; set; }

        /// <summary>
        /// Total quantity of items that have been donated and fulfilled across all offers.
        /// </summary>
        public int TotalItemsDonated { get; set; }
    }
}
