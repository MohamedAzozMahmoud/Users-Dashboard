using System.ComponentModel.DataAnnotations;

namespace Users_Dashboard.DTOs
{
    public class UserData
    {
        [Required]
        [MaxLength(25)]
        [MinLength(3)]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public int Age { get; set; }
    }
}
