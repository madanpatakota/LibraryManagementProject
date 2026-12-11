using LibraryManagementProject.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementProject.Data
{
    public class LibraryManagerDbContext : DbContext
    {
        //2 step
        DbSet<Book> books { get; set; }

        DbSet<Author> authors { get; set; }

        DbSet<Category> categories { get; set; }

        DbSet<Member> members { get; set; }



        // 1 step
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //base.OnConfiguring(optionsBuilder);

            //configure your sql server

            //server , database 

            string details = "server=.;Database=LibraryDatabase;Trusted_Connection=True;TrustServerCertificate=True;";


            optionsBuilder.UseSqlServer(details);
        }

        //3 configure model
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Book>(bookEntity =>
            {
                bookEntity.ToTable("Books");
                bookEntity.HasKey(b => b.BookId);   //Primarykey
            });

            modelBuilder.Entity<Author>(x => x.ToTable("Authors"));

            modelBuilder.Entity<Category>(x => x.ToTable("Categories"));

            modelBuilder.Entity<Member>(x => x.ToTable("Members"));

        }




    }


}


//Generate migration


//Apply migration
