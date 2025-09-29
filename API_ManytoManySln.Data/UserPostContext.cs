using API_ManytoMany.Domain;
using API_ManytoManySln.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.EntityFrameworkCore.Design;

using System.Security.Cryptography.X509Certificates;

namespace API_ManytoManySln.Data
{
    public class UserPostContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public DbSet<Post> Posts { get; set; }

        public DbSet<UserPost> UserPosts { get; set; }

       /* protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=DESKTOP-VJAE5DU;database=API_ManytoMany;integrated security=true;trustservercertificate=true;");
        }*/
       public UserPostContext(DbContextOptions<UserPostContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(
                u =>
                {
                    u.HasKey(x => x.UserID);
                    u.Property(x => x.UserName).IsRequired().HasMaxLength(50);
                    u.HasIndex(x => x.email).IsUnique();
                }

                );

            modelBuilder.Entity<Post>(p =>
            {
                p.HasKey(x => x.Postid);
                p.Property(x => x.PostTitle).IsRequired().HasMaxLength(100);


            });

            modelBuilder.Entity<UserPost>(
                up =>
                {
                    up.HasKey(X => new { X.UserId, X.PostId });
                    up.HasOne(X => X.User)
                    .WithMany(X => X.UserPosts)
                    .HasForeignKey(X => X.UserId)
                    .OnDelete(DeleteBehavior.ClientCascade);

                    up.HasOne(X => X.Post)
                    .WithMany(X => X.UserPosts)
                    .HasForeignKey(X => X.PostId)
                    .OnDelete(DeleteBehavior.ClientCascade);

                });
        }
    }
}
