namespace DvdRental.Domain.ValueObjects
{
    public class Adress
    {
        public string Cep {  get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string District { get; set; }

        public Adress(string cep, string street, string city, string district)
        {
            this.Cep = cep;
            this.Street = street;
            this.City = city;
            this.District = district;

        }

        public override string ToString()
        {
            return $"{Cep} - {Street}, {City} - {District}";
        }
    }

}
