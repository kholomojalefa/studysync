using Microsoft.EntityFrameworkCore;
using StudySync.Models;

namespace StudySync.Data
{
    public class StudySyncDbContext : DbContext
    {
        public StudySyncDbContext(DbContextOptions<StudySyncDbContext> options) : base(options){}
        public DbSet<Group> Groups { get; set; }
        public DbSet<GroupMember> GroupMembers { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            //configure composite primary keys for junction table
            modelBuilder.Entity<GroupMember>()
                .HasKey(gm => new { gm.UserId, gm.GroupId });

            //User - GroupMmeber relationship
            modelBuilder.Entity<GroupMember>()
                .HasOne(gm => gm.User)
                .WithMany(g => g.GroupMembers)
                .HasForeignKey(gm => gm.UserId);
            
            //Group - GroupMmeber relationship
            modelBuilder.Entity<GroupMember>()
                .HasOne(gm => gm.Group)
                .WithMany(g => g.GroupMembers)
                .HasForeignKey(gm => gm.GroupId);
        }
    }
}
