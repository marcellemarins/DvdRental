namespace DvdRental.Domain.Entities
{
    public class Rental
    {
        public Guid Id { get; private set; }
        public Guid CustomerId { get; private set; }
        public Guid DvdId { get; private set; }
        public DateTime RentedAt { get; private set; }
        public DateTime? ReturnedAt { get; private set; }

        public Rental(Guid customerId, Guid dvdId)
        {
            Id = Guid.NewGuid();
            DvdId = dvdId;
            CustomerId = customerId;
            RentedAt = DateTime.Now;
        }
        public void Return()
        {
            if (ReturnedAt.HasValue)
            {
                throw new InvalidOperationException("The rent has already been returned.");
            }
            ReturnedAt = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Id} - {CustomerId}, {DvdId} - {RentedAt} - {ReturnedAt}";
        }
    }

}
