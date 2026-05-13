using Microsoft.EntityFrameworkCore;
using Pustok.Models;
using System.Collections.Generic;
using System.Drawing;

namespace Pustok.DAL
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }
        DbSet<Slide> Slides { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}