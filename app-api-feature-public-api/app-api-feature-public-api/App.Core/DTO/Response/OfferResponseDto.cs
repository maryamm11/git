namespace App.Core.DTO.Response
{
    /// <summary>
    /// Represents a single offer item in the public offers list,
    /// and also serves as the full detail response for a single offer.
    /// </summary>
    public class OfferResponseDto
    {
        /// <summary>Unique identifier of the offer.</summary>
        public Guid OfferId { get; set; }

        /// <summary>Name of the donor organization that posted the offer.</summary>
        public string DonorName { get; set; } = string.Empty;

        /// <summary>Name of the donated product.</summary>
        public string ProductName { get; set; } = string.Empty;

        /// <summary>Category of the offer (food, clothing, medical, education).</summary>
        public string Category { get; set; } = string.Empty;

        /// <summary>City where the donor organization is located.</summary>
        public string? City { get; set; }

        /// <summary>Governorate where the donor organization is located.</summary>
        public string? Governorate { get; set; }

        /// <summary>Quantity of the offered product.</summary>
        public int Quantity { get; set; }

        /// <summary>Optional image URL for the product.</summary>
        public string? ProductImage { get; set; }

        /// <summary>Expiry date of the offer.</summary>
        public DateTime ExpiryDate { get; set; }

        /// <summary>Current status of the offer (e.g., approved, pending, closed).</summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>UTC date and time when the offer was created.</summary>
        public DateTime CreatedAt { get; set; }
    }
}
