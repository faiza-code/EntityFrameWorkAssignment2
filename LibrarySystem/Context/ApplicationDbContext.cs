using EntityFrameworkAssigment2.LibrarySystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFremWorkAssigment2.LibrarySystem.Context
{
    public class ApplicationDbContext :DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            string con = "server =localhost\\MSSQLSERVER05; database = librarySystemDB;" +
                "Integrated Security=True; Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;";
            optionsBuilder.UseSqlServer(con);

        }
        public DbSet<LibraryBranch> LibraryBranches { get; set; }
        public DbSet<LibraryStaff> LibraryStaff { get; set; }
        public DbSet<LibraryMember> LibraryMembers { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<BookAuthor> BookAuthors { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BookAuthor>()
                .HasKey(ba => new { ba.BookID, ba.AuthorID });

            modelBuilder.Entity<BookAuthor>()
                .HasOne(ba => ba.Book)
                .WithMany(b => b.BookAuthors)
                .HasForeignKey(ba => ba.BookID);

            modelBuilder.Entity<BookAuthor>()
                .HasOne(ba => ba.Author)
                .WithMany(a => a.BookAuthors)
                .HasForeignKey(ba => ba.AuthorID);

            modelBuilder.Entity<Transaction>()
               .Property(t => t.FineAmount)
               .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Transaction>()
               .HasOne(t => t.Staff)
               .WithMany()  
               .HasForeignKey(t => t.StaffID)
               .OnDelete(DeleteBehavior.Restrict); 

            
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Book)
                .WithMany()
                .HasForeignKey(t => t.BookID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Member)
                .WithMany()
                .HasForeignKey(t => t.MemberID)
                .OnDelete(DeleteBehavior.Cascade);




        }


    }
}
