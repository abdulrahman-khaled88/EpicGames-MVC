using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GamesShopMVC.Models;

namespace GamesShopMVC.Data
{
    public partial class GamesShopContext : IdentityDbContext
    {
        public GamesShopContext(DbContextOptions<GamesShopContext> options)
            : base(options)
        {
        }

        
        public virtual DbSet<Game> Games { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            base.OnModelCreating(modelBuilder);

            

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
