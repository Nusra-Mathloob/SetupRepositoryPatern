using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastrucrure.Common
{
    public class SchoolDbContext : DbContext
    {
        public DbSet<School> Schools {  get; set; }
        public DbSet<Student> Students {  get; set; }
        public DbSet<IDCard> IDCards {  get; set; }
        public DbSet<Subject> Subjects {  get; set; }
        public SchoolDbContext()
        {
            
        }

        protected override void OnConfiguring(DbContextOptionsBuilder builder)
        {
           builder.UseSqlServer(@"Server=DESKTOP-7IL3LF0\SQLEXPRESS;Database=School;Trusted_Connection=True;Encrypt=False;");
        }
    }

}
