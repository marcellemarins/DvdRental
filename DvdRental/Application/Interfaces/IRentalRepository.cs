using DvdRental.Domain.Entities;

namespace DvdRental.Application.Interfaces
{
    public interface IRentalRepository
    {
        Task AddAsync(Rental rental);
    }
}
