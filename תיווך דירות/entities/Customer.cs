namespace תיווך_דירות.entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }
        public Customer(int id,string name,string phoneNumber,string email)
        {
            this.Id = id;
            this.Name = name;
            this.PhoneNumber = phoneNumber;
            this.Email = email;
        }
    }
}
