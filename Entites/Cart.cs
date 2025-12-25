using System.ComponentModel.DataAnnotations;

namespace SignalRTraining.Entites
{
    public class Cart
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
