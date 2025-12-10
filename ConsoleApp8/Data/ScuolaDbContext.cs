using ConsoleApp8.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8.Data
{
    public class ScuolaDbContext : DbContext
    {
        public DbSet<Studente> Studenti { get; set; }
        public DbSet<Professore> Professori { get; set; }
        public DbSet<Corso> Corsi { get; set; }
        public DbSet<IscrizioneCorso> IscrizioniCorsi { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost;Database=ScuolaDB2;Trusted_Connection = True; TrustServerCertificate = True; ");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<IscrizioneCorso>()
                .HasKey(ic => new { ic.StudenteId, ic.CorsoId });

            
            modelBuilder.Entity<Corso>()
                .HasOne(c => c.Professore)
                .WithMany(p => p.CorsiInsegnati)
                .HasForeignKey(c => c.ProfessoreId)
                .OnDelete(DeleteBehavior.Restrict); 

           
        }
    }
}

