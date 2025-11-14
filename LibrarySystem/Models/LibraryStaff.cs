using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkAssigment2.LibrarySystem.Models
{
    public class LibraryStaff
    {
        [Key]
        public int StaffID { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string ContactDetails { get; set; }

        [ForeignKey(nameof(BranchID))]
        public int BranchID { get; set; }
        public LibraryBranch Branch { get; set; }
    }
}
