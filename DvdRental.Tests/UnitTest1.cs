using DvdRental.Domain.Entities;
using DvdRental.Domain.ValueObjects;
using Xunit;
using Xunit.Abstractions;

namespace DvdRental.Tests;

public class UnitTest1
{
    private readonly ITestOutputHelper _output;

    public UnitTest1(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void Test1()
    {
        var adress = new Adress(
            "2555670",
            "indiana",
            "sao joao de meriti",
            "vilar dos teles"
        );

        var customer = new Customer("marcelle", adress);
        var dvd = new Dvd("tangled");
        var rental = new Rental(dvd.Id, customer.Id);

        _output.WriteLine($"Endereço: {adress}");
        _output.WriteLine($"Cliente: {customer}");
        _output.WriteLine($"DVD: {dvd}");
        _output.WriteLine($"Aluguel: {rental}");
    }
}
