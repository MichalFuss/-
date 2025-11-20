namespace תיווך_דירות.entities
{
    public class Appointment
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Location { get; set; }
        public Nurse nurse { get; set; }
        public Customer Customer { get; set; }
        public Appointment(int id, DateTime date, string location, Nurse nurse, Customer customer)
        {
            this.Id = id;
            this.Date = date;
            this.Location = location;
            this.nurse = nurse;
            this.Customer = customer;
        }
    }
}
