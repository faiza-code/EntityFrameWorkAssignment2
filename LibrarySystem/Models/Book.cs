using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkAssigment2.LibrarySystem.Models
{
    public class Book
    {
        [Key]
        public int BookID { get; set; }
        public string Title { get; set; }
        public int PublicationYear { get; set; }
        public string ISBN { get; set; }
        public string AvailabilityStatus { get; set; }


        [ForeignKey(nameof(GenreID))]
        public int GenreID { get; set; }
        public Genre Genre { get; set; }

        [ForeignKey(nameof(PublisherID))]
        public int PublisherID { get; set; }
        public Publisher Publisher { get; set; }

        [ForeignKey(nameof(BranchID))]
        public int BranchID { get; set; }
        public LibraryBranch Branch { get; set; }

        public ICollection<BookAuthor> BookAuthors { get; set; }

    }
}
