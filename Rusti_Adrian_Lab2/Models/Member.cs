using System.ComponentModel.DataAnnotations;

namespace Rusti_Adrian_Lab2.Models
{
    public class Member
    {
        public int ID { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        public string Address { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public ICollection<Borrowing>? Borrowings { get; set; }

        public string FullName => $"{FirstName} {LastName}";
    }
}