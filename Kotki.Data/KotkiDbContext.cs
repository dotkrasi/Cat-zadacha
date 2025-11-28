using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kotki.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kotki.Data
{
    public class KotkiDbContext : DbContext
    {
        public KotkiDbContext(DbContextOptions<KotkiDbContext> options) : base(options)
        {

        }

        public DbSet<Breed> Breeds { get; set; }
        public DbSet<Cat> Cats { get; set; }
    }
}
