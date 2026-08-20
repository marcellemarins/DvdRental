using DvdRental.Domain.ValueObjects;
using System.Runtime.ConstrainedExecution;

namespace DvdRental.Domain.Entities
{
    public class Customer
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        private Adress Adress { get; set; }
        private List<Rental?> Rentals { get; set; }

        public Customer(string name, Adress adress)
        {
            if(string.IsNullOrEmpty(name)) 
                throw new ArgumentNullException("Should provide a name to create an customer.");

            this.Id = Guid.NewGuid();
            this.Name = name;
            this.Adress = adress;
            this.Rentals = new List<Rental?>();
        }


        public bool rentLimitExceeded()
        {
            return Rentals.Count >= 3;

        }

        public void AddRental(Rental rental)
        {
            if (rentLimitExceeded())
            {
                throw new InvalidOperationException("Customer rent limit has exceeded.");
            }
            Rentals.Add(rental);
        }

        public override string ToString()
        {
            return $"{Id} - {Name}, {Adress} - {Rentals}";
        }
    }
}
