using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Database.Entities
{
    public class SecretSantaPair
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey(nameof(SecretSantaList))]
        public int SecretSantaListId { get; set; }
        public virtual SecretSantaList SecretSantaList { get; set; } 
        [ForeignKey(nameof(Giver))]
        public int GiverId { get; set; }
        public virtual Employee Giver { get; set; } 
        [ForeignKey(nameof(Receiver))]
        public int? ReceiverId { get; set; }
        public virtual Employee Receiver { get; set; } 
    }
}
