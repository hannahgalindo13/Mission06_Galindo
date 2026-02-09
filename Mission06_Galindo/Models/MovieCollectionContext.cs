using Microsoft.EntityFrameworkCore;

namespace Mission06_Galindo.Models
{
    //Manages database connection
    
    public class MovieCollectionContext : DbContext
    {
        public MovieCollectionContext(DbContextOptions<MovieCollectionContext> options) :
            base(options)
        {
        }

        public DbSet<AddMovie> Movies { get; set; }
    }
}
