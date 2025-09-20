using backend.Models;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace backend.Data
{
    public class EfApiContext : DbContext
    {
        public EfApiContext(DbContextOptions<EfApiContext> options) : base(options) { }

        public DbSet<Band> Bands { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<BandMember> BandMembers { get; set; }
        public DbSet<BandVacancy> BandVacancies { get; set; }
        // Adiciona outros DbSet conforme necessário



        //definição de chaves, etc

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BandMember>()
                .HasKey(bm => new { bm.BandId, bm.UserId }); // chave composta correta

            base.OnModelCreating(modelBuilder);
        }
    }
}
