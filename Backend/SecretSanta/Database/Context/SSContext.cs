using Database.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Database.Context
{
    public partial class SSContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        public SSContext() { }
        public SSContext(DbContextOptions<SSContext> options) : base(options) { }
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<SecretSantaList> SecretSantaLists { get; set; }
        public virtual DbSet<SecretSantaPair> SecretSantaPairs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            OnModelCreatingPartial(modelBuilder);
        }
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
