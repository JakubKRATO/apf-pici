namespace ContactBook.Entities
{
    public class Note
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public int ContactId { get; set; }
        public Contact Contact { get; set; } = null!;
    }
}