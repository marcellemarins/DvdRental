using DvdRental.Application.Interfaces;
using DvdRental.Application.UseCases.RentDvd;
using DvdRental.Domain.Entities;
using DvdRental.Domain.ValueObjects;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace DvdRental.Tests
{
    public class RentDvdUseCaseTest
    {
        private readonly Mock<ICustomerRepository> _customerRepository;
        private readonly Mock<IDvdRepository> _dvdRepository;
        private readonly Mock<IRentalRepository> _rentalRepository;

        private readonly RentDvdUseCase _sut;
        //sut significa System Under Test, ou seja, a classe que estamos testando.

        public RentDvdUseCaseTest()
        {
            _customerRepository = new Mock<ICustomerRepository>();
            _dvdRepository = new Mock<IDvdRepository>();
            _rentalRepository = new Mock<IRentalRepository>();

            _sut = new RentDvdUseCase(
                _customerRepository.Object,
                _dvdRepository.Object,
                _rentalRepository.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrow_WhenCustomerDoesNotExist()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            var dvdId = Guid.NewGuid();

            _customerRepository
                .Setup(x => x.GetByIdAsync(customerId))
                .ReturnsAsync((Customer?)null);

            // Act
            var act = () => _sut.ExecuteAsync(dvdId, customerId);

            // Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(act);

            Assert.Equal("Cant find a valid customer", exception.Message);

            _dvdRepository.Verify(
                x => x.GetByIdAsync(It.IsAny<Guid>()),
                Times.Never);

            _rentalRepository.Verify(
                x => x.AddAsync(It.IsAny<Rental>()),
                Times.Never);
        }
        [Fact]
        public async Task ExecuteAsync_ShouldThrow_WhenDvdDoesNotExist()
        {
            // Arrange
            var adress = new Adress("xxx", "xxx", "xxx", "xxx");
            var customer = new Customer("xxx", adress);
            var dvd = new Dvd("tangled");

            _customerRepository
                .Setup(x => x.GetByIdAsync(customer.Id))
                .ReturnsAsync(customer);

            _dvdRepository
                .Setup(x => x.GetByIdAsync(dvd.Id))
                .ReturnsAsync((Dvd?)null);

            // Act
            var act = () => _sut.ExecuteAsync(customer.Id, dvd.Id);

            // Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(act);

            Assert.Equal("Cant find a valid Dvd", exception.Message);

            _rentalRepository.Verify(
                x => x.AddAsync(It.IsAny<Rental>()),
                Times.Never);
        }
        [Fact]
        public async Task ExecuteAsync_ShouldRentDvd_WhenCustomerAndDvdAreValid()
        {
            // Arrange
            var adress = new Adress("xxx", "xxx", "xxx", "xxx");

            var customer = new Customer("xxx", adress);
            var dvd = new Dvd("tangled");

            _customerRepository
                .Setup(x => x.GetByIdAsync(customer.Id))
                .ReturnsAsync(customer);

            _dvdRepository
                .Setup(x => x.GetByIdAsync(dvd.Id))
                .ReturnsAsync(dvd);

            // Act
            await _sut.ExecuteAsync(customer.Id, dvd.Id);

            // Assert
            _dvdRepository.Verify(
                x => x.UpdateAsync(dvd),
                Times.Once);

            _rentalRepository.Verify(
                x => x.AddAsync(It.Is<Rental>(r =>
                    r.CustomerId == customer.Id &&
                    r.DvdId == dvd.Id)),
                Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrow_WhenCustomerRentalLimitIsExceeded()
        {
            // Arrange
            var adress = new Adress(
                "xxx",
                "xxx",
                "xxx",
                "xxx");

            var customer = new Customer("xxx", adress);

            var dvd1 = new Dvd("tangled");
            var dvd2 = new Dvd("shrek");
            var dvd3 = new Dvd("matrix");
            var dvd4 = new Dvd("batman");

            _customerRepository
                .Setup(x => x.GetByIdAsync(customer.Id))
                .ReturnsAsync(customer);

            _dvdRepository
                .Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Guid id) =>
                {
                    if (id == dvd1.Id) return dvd1;
                    if (id == dvd2.Id) return dvd2;
                    if (id == dvd3.Id) return dvd3;
                    if (id == dvd4.Id) return dvd4;

                    return null;
                });

            // Act - primeiros 3 aluguéis devem funcionar
            await _sut.ExecuteAsync(customer.Id, dvd1.Id);
            await _sut.ExecuteAsync(customer.Id, dvd2.Id);
            await _sut.ExecuteAsync(customer.Id, dvd3.Id);

            // Assert - 4º aluguel deve falhar
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _sut.ExecuteAsync(customer.Id, dvd4.Id));

            _dvdRepository.Verify(
                x => x.UpdateAsync(It.IsAny<Dvd>()),
                Times.Exactly(3));

            _rentalRepository.Verify(
                x => x.AddAsync(It.IsAny<Rental>()),
                Times.Exactly(3));
        }




    }
}
