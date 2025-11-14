using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkAssigment2.LibrarySystem.Models
{
    public class Transaction
    {
        [Key]
        public int TransactionID { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal FineAmount { get; set; }
        public string BookBorrowed { get; set; }

        [ForeignKey(nameof(BookID))]
        public int BookID { get; set; }
        public Book Book { get; set; }

        [ForeignKey(nameof(MemberID))]
        public int MemberID { get; set; }
        public LibraryMember Member { get; set; }

        [ForeignKey(nameof(StaffID))]
        public int StaffID { get; set; }
        public LibraryStaff Staff { get; set; }
       

    }
}
