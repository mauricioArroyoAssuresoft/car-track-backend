using CarTrack.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarTrack.Api.Data
{
    public class CarTrackDbContext : DbContext
    {
        public CarTrackDbContext(DbContextOptions<CarTrackDbContext> options) : base(options)
        {

        }

        public DbSet<Car> Cars { get; set; }
    }
}