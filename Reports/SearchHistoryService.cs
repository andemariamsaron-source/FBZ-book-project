using FBZComicEncyclopedia.Models;
namespace FBZComicEncyclopedia.Reports
{
    public class SearchHistoryService
    {
        private readonly List<string> _searchQueries = new();
        private readonly Dictionary<string, (string Title, int Count)> _resultCounts = new();

        public void RecordSearch(string query)
        {
            if (!string.IsNullOrWhiteSpace(query))
            {
                _searchQueries.Add(query.Trim());
            }
        }
        public void RecordResults(IEnumerable<Comic> comics)
        {
            foreach (var comic in comics)
            {
                string key = string.IsNullOrWhiteSpace(comic.BLRecordID)
                    ? comic.Title
                    : comic.BLRecordID;

                if (_resultCounts.ContainsKey(key))
                {
                    var existing = _resultCounts[key];

                    _resultCounts[key] = (existing.Title, existing.Count + 1);
                }
                else
                {
                    _resultCounts[key] = (comic.Title, 1);
                }
            }
        }
        public List<(string Title, int Count)> GetTop10Results()
        {
            return _resultCounts.Values
                .OrderByDescending(result => result.Count)
                .Take(10)
                .ToList();
        }

        public List<(string Title, int Count)> GetComicsOver100Searches()
        {
            return _resultCounts.Values
                .Where(result => result.Count > 100)
                .OrderByDescending(result => result.Count)
                .ToList();
        }
        public List<string> GetTop10Queries()
        {
            return _searchQueries
                .GroupBy(query => query,
                    StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(group => group.Count())
                .Take(10)
                .Select(group => group.Key)
                .ToList();
        }

        public List<string> GetAllSearches()
        {
            return _searchQueries.ToList();
        }

        public void ClearHistory()
        {
            _searchQueries.Clear();
        }
    }
}