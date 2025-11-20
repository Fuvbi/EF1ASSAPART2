using EF1ASS.DatebaseContext.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1ASS.DatebaseContext
{
    internal class AirlineDbcontext : DbContext
    {

        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=ITI;Integrated Security=True;TrustServerCertificate");//قديم
            optionsBuilder.UseSqlServer("Server=.;Database=Airline;Trusted_Connection=true;TrustServerCertificate=true");

        }


        public DbSet<Airline> Airlines { get; set; }

        public DbSet<AircraftRoute> AircraftRoutes { get; set; }
        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<EmpQualification> EmpQualifications { get; set; }


        public DbSet<Transaction> Transactions { get; set; }

        public DbSet<Airline_Phones> Airline_Phones { get; set; }


        }
}
