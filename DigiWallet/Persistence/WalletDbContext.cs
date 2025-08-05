using DigiWallet.Models;
using Microsoft.EntityFrameworkCore;

namespace DigiWallet.Persistence
{
    public class WalletDbContext : DbContext 
    {
        public WalletDbContext(DbContextOptions<WalletDbContext> options) : base(options) { }

        public DbSet<Wallet> Wallets { get; set; }    
        public DbSet<VirtualCard> VirtualCard { get; set; } 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


        }
    }
}
