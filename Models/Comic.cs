using System.Collections.Generic;

namespace FBZComicEncyclopedia.Models
{
    public class Comic
    {
        public string BLRecordID { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public List<string> OtherTitles { get; set; } = new();
        public List<string> ISBNs { get; set; } = new();
        public List<string> Contributors { get; set; } = new();
        public List<string> Roles { get; set; } = new();
        public List<string> Publishers { get; set; } = new();
        public List<string> PublicationYears { get; set; } = new();
        public List<string> Editions { get; set; } = new();
        public List<string> Genres { get; set; } = new();
        public List<string> Topics { get; set; } = new();
        public List<string> Languages { get; set; } = new();
        public List<string> PhysicalDescriptions { get; set; } = new();
        public List<string> MaterialTypes { get; set; } = new();
        public List<string> ContentTypes { get; set; } = new();
    }
}