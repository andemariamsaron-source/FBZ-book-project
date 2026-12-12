using FBZComicEncyclopedia.Interfaces;
using FBZComicEncyclopedia.Models;

namespace FBZComicEncyclopedia.Services
{
    public class ComicSearchService : IComicSearchService
    {
        private readonly IComicRepository _repository;

        public ComicSearchService(IComicRepository repository)
        {
            _repository = repository;
        }

        public List<Comic> FilterByGenre(string genre)
        {
            return _repository.GetAllComics()
                .Where(comic => comic.Genres.Any(
                    g => g.Contains(
                        genre,
                        StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }
        public Dictionary<string, List<Comic>> GroupByAuthor(string genre)
{
    return FilterByGenre(genre)
        .SelectMany(comic => comic.Contributors
            .DefaultIfEmpty("Unknown author")
            .Select(author => new { Author = author, Comic = comic }))
        .GroupBy(item => item.Author)
        .ToDictionary(
            group => group.Key,
            group => group.Select(item => item.Comic).ToList()
        );
}

public Dictionary<string, List<Comic>> GroupByPublicationYear(string genre)
{
    return FilterByGenre(genre)
        .SelectMany(comic => comic.PublicationYears
            .DefaultIfEmpty("Unknown year")
            .Select(year => new { Year = year, Comic = comic }))
        .GroupBy(item => item.Year)
        .ToDictionary(
            group => group.Key,
            group => group.Select(item => item.Comic).ToList()
        );
}
        public List<Comic> SortByTitle(string genre, bool ascending)
        {
            var comics = FilterByGenre(genre);

            if (ascending)
            {
                return comics.OrderBy(comic => comic.Title).ToList();
            }
            else
            {
                return comics.OrderByDescending(comic => comic.Title).ToList();
            }
        }
public List<Comic> SearchByTitle(string title)
{
    if (string.IsNullOrWhiteSpace(title))
    {
        return new List<Comic>();
    }

    return _repository.GetAllComics()
        .Where(comic => comic.Title.Contains(
            title,
            StringComparison.OrdinalIgnoreCase))
        .ToList();
}
        public List<Comic> AdvancedSearch(
    string? author,
    string? publicationYear,
    string? genre,
    string? edition,
    string? language)
        {
            var results = _repository.GetAllComics().AsEnumerable();

            if (!string.IsNullOrWhiteSpace(author))
            {
                results = results.Where(comic =>
                    comic.Contributors.Any(name =>
                        name.Contains(author, StringComparison.OrdinalIgnoreCase)));
            }

            if (!string.IsNullOrWhiteSpace(publicationYear))
            {
                results = results.Where(comic =>
                    comic.PublicationYears.Any(year =>
                        year.Contains(publicationYear, StringComparison.OrdinalIgnoreCase)));
            }

            if (!string.IsNullOrWhiteSpace(genre))
            {
                results = results.Where(comic =>
                    comic.Genres.Any(g =>
                        g.Contains(genre, StringComparison.OrdinalIgnoreCase)));
            }

            if (!string.IsNullOrWhiteSpace(edition))
            {
                results = results.Where(comic =>
                    comic.Editions.Any(e =>
                        e.Contains(edition, StringComparison.OrdinalIgnoreCase)));
            }

            if (!string.IsNullOrWhiteSpace(language))
            {
                results = results.Where(comic =>
                    comic.Languages.Any(l =>
                        l.Contains(language, StringComparison.OrdinalIgnoreCase)));
            }

            return results.ToList();
        }
    }
}