using System.Runtime.ConstrainedExecution;

namespace DvdRental.Domain.Entities
{
    public class Dvd
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public bool IsAvaiable { get; private set; }

        public Dvd (string title)
        {
            if(string.IsNullOrEmpty(title))
                throw new ArgumentNullException("title shouldnt be null");

            Id = Guid.NewGuid();
            Title = title;
            IsAvaiable = true;
        }

        public void Rent()
        {
            if (!IsAvaiable)
            {
                throw new InvalidOperationException("Dvd is already rent");
            } 
            this.IsAvaiable = false;
        }

        public void Return()
        {
            if (IsAvaiable)
            {
                throw new InvalidOperationException("Dvd isnt labeled as rented, check its avaiability and try again.");
            }
            this.IsAvaiable = true;
        }

        public override string ToString()
        {
            return $"{Id} - {Title}, {IsAvaiable}";
        }

    }
}
