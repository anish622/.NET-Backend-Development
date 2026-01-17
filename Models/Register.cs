using System.ComponentModel.DataAnnotations;

namespace MvcDemoApp.Models
{
    public class Register
    {
        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Range(18, 60)]
        public int Age { get; set; }
    }
}
