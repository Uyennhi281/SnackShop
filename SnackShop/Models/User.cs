using System.ComponentModel.DataAnnotations;

namespace SnackShop.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string FullName { get; set; }

        public ICollection<Cart> Carts { get; set; }
        public ICollection<Order> Orders { get; set; }
    }
}
