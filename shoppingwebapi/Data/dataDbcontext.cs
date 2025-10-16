using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace shoppingwebapi.Data
{
    public class dataDbcontext : DbContext
    {
        public dataDbcontext(DbContextOptions<dataDbcontext> Options) : base(Options) { }


        public DbSet<product> products { get; set; }
        public DbSet<order> orders { get; set; }

    }
}
