
namespace CarTrack.Api.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Model { get; set; } = string.Empty;
        public string Make { get; set; } = string.Empty;
        public string Plate { get; set; } = string.Empty;
        public string Year { get; set; } = string.Empty;

        public Car()
        {

        }
    }
}