using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project2.Models.Context
{
    public class MahoorContext  : DbContext
    {
        public MahoorContext(DbContextOptions<MahoorContext> options) : base(options)
        {

        }

        public DbSet<Slider> sliders { get; set; }

        public DbSet<Topic> topics { get; set; }
        public DbSet<Menu> menus { get; set; }

        public DbSet<Link> links { get; set; }

        public DbSet<Category> categorys { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            var cascadeFKs = modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetForeignKeys())
                .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade);

            foreach (var fk in cascadeFKs)
                fk.DeleteBehavior = DeleteBehavior.Restrict;

            base.OnModelCreating(modelBuilder);
        }
    }
}
