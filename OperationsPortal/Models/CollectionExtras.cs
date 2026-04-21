namespace OperationsPortal.Models
{  
    public class CollectionEmail
    {
        public int Id { get; set; }
        public int CollectionId { get; set; }
        public string Email { get; set; }
        public string Type { get; set; } // "Collection" or "Delivery"
    }

    public class CollectionDocument
    {
        public int Id { get; set; }
        public int CollectionId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
    }
}