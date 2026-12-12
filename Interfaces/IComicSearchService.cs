using FBZComicEncyclopedia.Models;

namespace FBZComicEncyclopedia.Interfaces
{
    public interface IComicSearchService
    {
        List<Comic> FilterByGenre(string genre);

        Dictionary<string, List<Comic>> GroupByAuthor(string genre);

        Dictionary<string, List<Comic>> GroupByPublicationYear(string genre);

        List<Comic> SortByTitle(string genre, bool ascending);
        List<Comic> SearchByTitle(string title);
        List<Comic> AdvancedSearch(
        string? author,
        string? publicationYear,
        string? genre,
        string? edition,
        string? language);
    }
}