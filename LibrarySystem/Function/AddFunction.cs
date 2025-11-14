using EntityFrameworkAssigment2.LibrarySystem.Models;
using EntityFremWorkAssigment2.LibrarySystem.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkAssigment2.LibrarySystem.Function
{
    public class AddFunction
    {
        private ApplicationDbContext context;
        public AddFunction(ApplicationDbContext _context)
        {
            this.context = _context;
        }

        public void AddBranch()
        {
            var branch = new LibraryBranch();
            Console.Write("Branch name: ");
            branch.Name = Console.ReadLine();
            Console.Write("Branch address: ");
            branch.Address = Console.ReadLine();
            Console.Write("Contact info: ");

            context.LibraryBranches.Add(branch);
            context.SaveChanges();
            Console.WriteLine("Branch added!");
        }

        public void AddMember()
        {
            var member = new LibraryMember();
            Console.Write("Member name: ");
            member.Name = Console.ReadLine();
            Console.Write("Address: ");
            member.Address = Console.ReadLine();
            Console.Write("Contact: ");
            member.ContactDetails = Console.ReadLine();
            Console.Write("Membership status: ");
            member.MembershipStatus = Console.ReadLine();

            context.LibraryMembers.Add(member);
            context.SaveChanges();
            Console.WriteLine("Member added!");
        }


        public void AddBook()
        {
            var book = new Book();
            Console.Write("Book title: ");
            book.Title = Console.ReadLine();
            Console.Write("Publication Year: ");
            book.PublicationYear = int.Parse(Console.ReadLine());
            Console.Write("ISBN: ");
            book.ISBN = Console.ReadLine();
            Console.Write("Availability (yes/no): ");
            book.AvailabilityStatus = Console.ReadLine();
            Console.Write("GenreID: ");
            book.GenreID = int.Parse(Console.ReadLine());
            Console.Write("PublisherID: ");
            book.PublisherID = int.Parse(Console.ReadLine());
            Console.Write("BranchID: ");
            book.BranchID = int.Parse(Console.ReadLine());

            context.Books.Add(book);
            context.SaveChanges();
            Console.WriteLine("Book added!");
        }

        public void AddAuthor()
        {
            var author = new Author();
            Console.Write("Author name: ");
            author.Name = Console.ReadLine();
            Console.Write("Nationality: ");
            author.Nationality = Console.ReadLine();
            Console.Write("Notable works: ");
            author.NotableWorks = Console.ReadLine();

            context.Authors.Add(author);
            context.SaveChanges();
            Console.WriteLine("Author added!");
        }

        public void AddTransaction()
        {
            var tr = new Transaction();
            Console.Write("BookID: ");
            tr.BookID = int.Parse(Console.ReadLine());
            Console.Write("MemberID: ");
            tr.MemberID = int.Parse(Console.ReadLine());
            Console.Write("StaffID: ");
            tr.StaffID = int.Parse(Console.ReadLine());
            Console.Write("DueDate (yyyy-mm-dd): ");
            tr.DueDate = DateTime.Parse(Console.ReadLine());
            tr.ReturnDate = null;
            tr.FineAmount = 0;
            tr.BookBorrowed = "Yes";

            context.Transactions.Add(tr);
            context.SaveChanges();
            Console.WriteLine("Transaction added!");
        }
    }
}
