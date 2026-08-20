using DvdRental.Application.Interfaces;
using DvdRental.Domain.Entities;

namespace DvdRental.Application.UseCases.RentDvd
{
    public class RentDvdUseCase
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IDvdRepository _dvdRepository;
        private readonly IRentalRepository _rentalRepository;

        public RentDvdUseCase(ICustomerRepository customerRepository, IDvdRepository dvdRepository, IRentalRepository rentalRepository)
        {
            _customerRepository = customerRepository;
            _dvdRepository = dvdRepository;
            _rentalRepository = rentalRepository;
        }

        public async Task ExecuteAsync(Guid customerId, Guid dvdId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if(customer is null)
            {
                throw new InvalidOperationException("Cant find a valid customer");
            }

            var dvd = await _dvdRepository.GetByIdAsync(dvdId);
            if(dvd is null)
            {
                throw new InvalidOperationException("Cant find a valid Dvd");
            }
            

            dvd.Rent();

            var rental = new Rental(customer.Id, dvd.Id);

            customer.AddRental(rental);



            await _dvdRepository.UpdateAsync(dvd);
            await _rentalRepository.AddAsync(rental);



        }
    }
}
