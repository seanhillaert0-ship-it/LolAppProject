namespace LolDomainApp.Models
{
    public class Champion
    {
        public int Id { get; set; }
        public int  RiotId { get; set; }
        public required string Name { get; set; } 
        public required string Title { get; set; }
        public string? Description { get; set; }
        public required string Image { get; set; }
        public string? Role { get; set; }
        public string? Difficulty { get; set; }
        public string? UrlVideo { get; set; }
    }
}


        

