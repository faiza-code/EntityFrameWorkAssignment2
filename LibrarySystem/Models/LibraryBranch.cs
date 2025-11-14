using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkAssigment2.LibrarySystem.Models
{
    public class LibraryBranch
    {
        [Key]
        public int MemberID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public ICollection<Book> Books { get; set; }
        public ICollection<LibraryStaff> LibraryStaff { get; set; }
    }
}
