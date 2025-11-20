namespace תיווך_דירות.entities
{
    public class Nurse
    {
        public int id { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public int Status { get; set; }
        public Nurse(int id, string name, string phoneNumber, string email,int status)
        {
            this.id = id;
            this.name = name;
            this.email = email;
            Status = status;
        }
    }
}
