using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace geek_D2.Models
{
    public class D2DBContext:DbContext

    {
        public D2DBContext() : base("geekD2")
        {
        }
        public DbSet<Package> package { get; set; }
        public DbSet<Subscriber>Subscribers { get; set; }

     

    }
}