namespace Model.Entities
{
    public class SecretSantaPair
    {
        public int Id { get; set; }
        public int SecretSantaListId { get; set; }
        public virtual SecretSantaList SecretSantaList { get; set; }
        public int GiverId { get; set; }
        public virtual Employee Giver { get; set; }
        public int? ReceiverId { get; set; }
        public virtual Employee Receiver { get; set; }
    }
}
