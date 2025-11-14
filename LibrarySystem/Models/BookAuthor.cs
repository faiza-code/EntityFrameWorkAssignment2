using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkAssigment2.LibrarySystem.Models
{
   public class BookAuthor
    {
        [ForeignKey(nameof(BookID))]
        public int BookID { get; set; }
        public Book Book { get; set; }
        [ForeignKey(nameof(AuthorID))]
        public int AuthorID { get; set; }
        public Author Author { get; set; }
    }
}
