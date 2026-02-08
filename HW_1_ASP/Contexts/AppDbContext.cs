using Microsoft.EntityFrameworkCore;
using HW_1_ASP.Models;

namespace HW_1_ASP.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
    }
}