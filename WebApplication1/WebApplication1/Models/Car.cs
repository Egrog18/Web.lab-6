namespace WebApi.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Firm { get; set; } = null!;
        public string Model { get; set; } = null!;
        public int Year { get; set; }
        public int Power { get; set; }
        public string Color { get; set; } = null!;
        public decimal Price { get; set; }


        public int? DealerId { get; set; }
    }
}
