using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q_3_Inheritance_Mapping.PAyment
{
    internal class PAYDbcontExt :DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=SESSION04_BY_MH_PAyment;Trusted_Connection=true;TrustServerCertificate=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<CashPayment>().ToTable("CASH_PAyment");
            modelBuilder.Entity<CreditCardPayment>().ToTable("CreditCardPayment");
           

        }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<CashPayment> CashPayments { get; set; }
        public DbSet<CreditCardPayment> CreditCardPayments { get;set; }


    }
}
