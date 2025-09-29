namespace Shared.Messaging.Events
{
    public record BasketCheckoutIntegrationEvent : IntegrationEvent
    {
        public string UserName { get; set; } = default!;

        public Guid CustomerId { get; set; } = default!;
        public decimal TotalPrice { get; set; } = default!;
        /// <summary>
        /// Shipping Address Info
        /// </summary>
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string EmailAddress { get; set; } = default!;
        public string AddressLine { get; set; } = default!;
        public string Country { get; set; } = default!;
        public string State { get; set; } = default!;
        public string ZipCode { get; set; } = default!;
        /// <summary>
        /// Payment Info
        /// </summary>
        public string CardNumber { get; set; } = default!;
        public string CardName { get; set; } = default!;
        public string Expiration { get; set; } = default!;
        public string Cvv { get; set; } = default!;
        public int PaymentMethod { get; set; } = default!;
    }
}
