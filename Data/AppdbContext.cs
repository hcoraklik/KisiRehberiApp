using KisiRehberiApp.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KisiRehberiApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=KisiRehberiConn") { }

        public DbSet<Kisi> Kisiler { get; set; }
    }
}