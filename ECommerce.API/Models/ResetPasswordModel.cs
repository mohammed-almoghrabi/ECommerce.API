using System.ComponentModel.DataAnnotations;

namespace ECommerce.API.Models
{
    public class ResetPasswordModel
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string NewPassword { get; set; }
    }
}
