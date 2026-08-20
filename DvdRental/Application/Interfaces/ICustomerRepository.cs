using DvdRental.Domain.Entities;

namespace DvdRental.Application.Interfaces
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByIdAsync(Guid id);
    }
}
