using System;

namespace Model.SearchObjects
{
    public class AdministratorSearchObject : BaseSearchObject
    {
        public DateTime? SecretSantaListCreatedAt { get; set; }
        public int? SecretSantaListId { get; set; }
        public string? FullName { get; set; }
        public bool IncludeTime { get; set; }
        public bool PairsWithoutReceiver { get; set; }
    }
}
