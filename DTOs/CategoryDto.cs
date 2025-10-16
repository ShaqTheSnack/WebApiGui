namespace WebApiGui.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public List<string> ProductTitles { get; set; }
    }
}
