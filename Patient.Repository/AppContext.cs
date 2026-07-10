using Microsoft.EntityFrameworkCore;
using Patient.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Patient.Repository
{
   public class AppContext: DbContext
    {
        public AppContext(DbContextOptions<AppContext> options) : base(options)
        {

        }

        public DbSet<Patien> Patients { get; set; }
    }
}
