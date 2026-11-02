namespace ContactBook.Entities
{
    public class Tag
    {
        public int Id { get; set; }
        public string TagName { get; set; }

        public List<ContactTag> ContactTags { get; set; } = new List<ContactTag>();

        public List<ContactTag> ContactTag { get; set; } = new List<ContactTag>();
    }
}
