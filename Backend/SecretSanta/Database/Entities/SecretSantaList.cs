using System.ComponentModel.DataAnnotations;

namespace Database.Entities
{
    public class SecretSantaList
    {
        [Key]
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public virtual ICollection<SecretSantaPair> Pairs { get; set; }
    }
}
