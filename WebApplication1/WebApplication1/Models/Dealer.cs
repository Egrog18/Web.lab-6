namespace WebApi.Models
{
    public class Dealer
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string Area { get; set; }

        public decimal Rating { get; set; } // decimal(2,1) в БД
    }
}
