using Microsoft.EntityFrameworkCore;
using Sportify.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Progress> Progresses => Set<Progress>();
        public DbSet<Document> Documents => Set<Document>();
        public DbSet<Match> Matches => Set<Match>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<NutritionPlan> NutritionPlans => Set<NutritionPlan>();
        public DbSet<Announcement> Announcements => Set<Announcement>();
        public DbSet<ClassEntity> Classes => Set<ClassEntity>();
        public DbSet<Attendance> Attendances => Set<Attendance>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<EventMatchDetail> EventMatchDetails => Set<EventMatchDetail>();
        public DbSet<EventAttendance> EventAttendances => Set<EventAttendance>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

    }
}
