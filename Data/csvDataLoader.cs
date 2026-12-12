using CsvHelper;
using FBZComicEncyclopedia.Models;
using System.Text;

namespace FBZComicEncyclopedia.Data
{
    public class CsvDataLoader
    {
        public List<Comic> LoadComics(string filePath)
        {
            var comics = new Dictionary<string, Comic>();

            using var reader = new StreamReader(
                filePath,
                Encoding.UTF8,
                detectEncodingFromByteOrderMarks: true);

            using var csv = CsvReader.Create(reader);

            var headers = csv.Headers;

            var columnIndexes = headers
                .Select((header, index) => new { header, index })
                .ToDictionary(
                    x => x.header.Trim(),
                    x => x.index,
                    StringComparer.OrdinalIgnoreCase);

            string GetValue(string column)
            {
                if (!columnIndexes.TryGetValue(column, out int index))
                    return string.Empty;

                return csv.GetString(index).Trim();
            }

            while (csv.Read())
            {
                string recordId = GetValue("BL record ID");
                string title = GetValue("Title");

                if (string.IsNullOrWhiteSpace(recordId))
                    continue;

                if (!comics.TryGetValue(recordId, out Comic? comic))
                {
                    comic = new Comic
                    {
                        BLRecordID = recordId,
                        Title = title
                    };

                    comics.Add(recordId, comic);
                }

                if (string.IsNullOrWhiteSpace(comic.Title))
                    comic.Title = title;

                AddValues(comic.OtherTitles, GetValue("Other titles"));

                if (!string.IsNullOrWhiteSpace(title) &&
                    title != comic.Title)
                {
                    AddValues(comic.OtherTitles, title);
                }

                string isbn = GetValue("ISBN");

                if (string.IsNullOrWhiteSpace(isbn))
                {
                    AddValues(comic.ISBNs, "missing");
                }
                else
                {
                    AddValues(comic.ISBNs, isbn);
                }
                AddValues(comic.Contributors, GetValue("Name"));
                AddValues(comic.Roles, GetValue("Role"));
                AddValues(comic.Publishers, GetValue("Publisher"));

                AddValues(
                    comic.PublicationYears,
                    GetValue("Date of publication"));

                AddValues(comic.Editions, GetValue("Edition"));
                AddValues(comic.Genres, GetValue("Genre"));
                AddValues(comic.Topics, GetValue("Topics"));
                AddValues(comic.Languages, GetValue("Languages"));

                AddValues(
                    comic.PhysicalDescriptions,
                    GetValue("Physical description"));

                AddValues(comic.MaterialTypes, GetValue("Material type"));
                AddValues(comic.ContentTypes, GetValue("Content type"));
            }

            return comics.Values.ToList();
        }

        private static void AddValues(
            List<string> list,
            string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            foreach (string item in value.Split(';'))
            {
                string cleaned = item.Trim();

                if (!string.IsNullOrWhiteSpace(cleaned) &&
                    !list.Contains(
                        cleaned,
                        StringComparer.OrdinalIgnoreCase))
                {
                    list.Add(cleaned);
                }
            }
        }
    }
}