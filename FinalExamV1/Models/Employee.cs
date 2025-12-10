using System.ComponentModel.DataAnnotations;

namespace FinalExamV1.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } 

        [Required]
        public string Department { get; set; }

        [Phone]
        public string Phone { get; set; }
    }
}