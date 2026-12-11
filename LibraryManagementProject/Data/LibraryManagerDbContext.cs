using LibraryManagementProject.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;

namespace LibraryManagementProject.Data
{
    public class LibraryManagerDbContext : DbContext
    {
        //2 step
        public DbSet<Book> books { get; set; }

        public DbSet<Author> authors { get; set; }

        public DbSet<Category> categories { get; set; }

        public DbSet<Member> members { get; set; }

        public DbSet<LibraryManagementProject.Models.Publisher> publishers { get; set; }

        // 1 step
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //base.OnConfiguring(optionsBuilder);

            //configure your sql server

            //server , database 

            string details = "server=_______________________________;Database=LibraryDatabase;Trusted_Connection=True;TrustServerCertificate=True;";


            optionsBuilder.UseSqlServer(details);
        }

        //3 configure model
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LibraryManagementProject.Models.Publisher>(pEntity =>
            {
                pEntity.ToTable("Publishers");
            });

            //base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Book>(bookEntity =>
        {
            bookEntity.ToTable("Books");
            bookEntity.HasKey(b => b.BookId);    //primary key
            bookEntity.Property(x => x.Title).HasMaxLength(100);  //max
            bookEntity.Property(x => x.Title).IsRequired();   //unique key
        });

            modelBuilder.Entity<Author>(x =>
            {
                x.ToTable("Authors");
                x.HasKey(x => x.AuthorId);
            });

            modelBuilder.Entity<Category>(x =>
            {
                x.ToTable("Categories");
                x.HasKey(x => x.CategoryId);
            });

            modelBuilder.Entity<Member>(x =>
                {
                    x.ToTable("Members");
                    x.HasKey(x => x.MemberId);
                    x.Property(x => x.Name).HasDefaultValue("No Name");
                }
            );

        }




    }


}


//Generate migration


//Apply migration
