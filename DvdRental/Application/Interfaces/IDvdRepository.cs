using DvdRental.Domain.Entities;

namespace DvdRental.Application.Interfaces
{
    public interface IDvdRepository
    {
        Task<Dvd?> GetByIdAsync(Guid id);
        Task UpdateAsync (Dvd dvd);
    }
}
