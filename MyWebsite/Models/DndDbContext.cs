using Microsoft.EntityFrameworkCore;
using MyWebsite.Models;

namespace mywebsite.Models
{
    public class DndDbContext : DbContext
    {  
        public DndDbContext(DbContextOptions<DndDbContext> options) : base(options)
        {
        }
       public DbSet<Character> Characters { get; set; }
       public DbSet<User> Users { get; set; }
    }
}