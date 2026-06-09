using EXAM_EF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EXAM_EF
{
        public partial class BookShopDbContext : DbContext
        {
            public virtual DbSet<Book> Books { get; set; }
            public virtual DbSet<User> Users { get; set; }
            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseSqlServer("Server=DESKTOP-J9RHBMO;Database=BookShopDB;Integrated Security=True;TrustServerCertificate=True;");
            }
        }
}
