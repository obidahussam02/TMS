using Microsoft.EntityFrameworkCore;
namespace TMS
{
    public class TMSDbcontext : DbContext 
    {
        public TMSDbcontext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Deparment> Deparments { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<UserProfile> UserProfile { get; set; }
        public DbSet<TaskApp> Tasks { get; set; }
        public DbSet<TaskStatus> TaskStatus { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectType> ProjectTypes { get; set; }
        public DbSet<Activitylog> Activitylogs { get; set; }
    }
}
