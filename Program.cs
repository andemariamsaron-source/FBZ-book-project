using FBZComicEncyclopedia.Data;
using FBZComicEncyclopedia.Models;
using FBZComicEncyclopedia.Reports;
using FBZComicEncyclopedia.Services;

Console.WriteLine("==================================");
Console.WriteLine("  FBZ COMIC BOOK ENCYCLOPEDIA");
Console.WriteLine("==================================");

try
{
    string filePath = Path.Combine(
        AppContext.BaseDirectory,
        "Data",
        "Dataset",
        "titles.csv");

    var loader = new CsvDataLoader();
    var repository = new ComicRepository(loader);

    Console.WriteLine("\nLoading comic dataset...");
    repository.LoadComics(filePath);

    Console.WriteLine(
        $"Records loaded: {repository.GetAllComics().Count}");

    var searchService = new ComicSearchService(repository);
    var historyService = new SearchHistoryService();
    do
    {

        Console.WriteLine("\nChoose a genre:");
        Console.WriteLine("1. Fantasy");
        Console.WriteLine("2. Horror");
        Console.WriteLine("3. Science Fiction");

        Console.Write("\nEnter your choice: ");

        string choice = Console.ReadLine() ?? "";

        string genre = choice switch
        {
            "1" => "Fantasy",
            "2" => "Horror",
            "3" => "Science Fiction",
            _ => ""
        };

        if (string.IsNullOrEmpty(genre))
        {
            Console.WriteLine("Invalid selection.");
        }
        else
        {
            Console.WriteLine("\nHow would you like to organise the results?");
            Console.WriteLine("1. View comics without grouping");
            Console.WriteLine("2. Group by author");
            Console.WriteLine("3. Group by publication year");
            Console.WriteLine("4. Sort titles A-Z");
            Console.WriteLine("5. Sort titles Z-A");
            Console.WriteLine("6. Search by comic title");
            Console.WriteLine("7. Advanced search");
            Console.WriteLine("8. Exit");
            Console.WriteLine("9. View Search Reports");

            Console.Write("\nEnter your choice: ");
            string groupChoice = Console.ReadLine() ?? "";
            if (groupChoice == "8")
            {
                break;
            }

            if (groupChoice == "1")
            {
                var results = searchService.FilterByGenre(genre);

                Console.WriteLine($"\nMatching records: {results.Count}");

                foreach (var comic in results.Take(10))
                {
                    Console.WriteLine($"Title: {comic.Title}");

                    Console.WriteLine($"ISBN: {string.Join(", ", comic.ISBNs)}");
                }
            }
            else if (groupChoice == "2")
            {
                var groups = searchService.GroupByAuthor(genre);

                foreach (var group in groups.OrderBy(g => g.Key))
                {
                    Console.WriteLine($"\nAuthor: {group.Key}");

                    foreach (var comic in group.Value.Take(5))
                        Console.WriteLine($"- {comic.Title}");
                }
            }
            else if (groupChoice == "3")
            {
                var groups = searchService.GroupByPublicationYear(genre);

                foreach (var group in groups.OrderBy(g => g.Key))
                {
                    Console.WriteLine($"\nPublication year: {group.Key}");

                    foreach (var comic in group.Value.Take(5))
                        Console.WriteLine($"- {comic.Title}");
                }
            }
            else if (groupChoice == "4")
            {
                var results = searchService.SortByTitle(genre, true);

                Console.WriteLine("\nTitles sorted A-Z:");

                foreach (var comic in results.Take(10))
                    Console.WriteLine(comic.Title);
            }
            else if (groupChoice == "5")
            {
                var results = searchService.SortByTitle(genre, false);

                Console.WriteLine("\nTitles sorted Z-A:");

                foreach (var comic in results.Take(10))
                    Console.WriteLine(comic.Title);

            }
            else if (groupChoice == "6")
            {
                Console.Write("\nEnter comic title to search: ");
                string title = Console.ReadLine() ?? "";
                historyService.RecordSearch(title);

                var results = searchService.SearchByTitle(title);

                Console.WriteLine($"\nSearch results: {results.Count}");

                foreach (var comic in results.Take(20))
                {
                    Console.WriteLine($"- {comic.Title}");
                }

                if (results.Count == 0)
                {
                    Console.WriteLine("No matching comics found.");
                }
            }
            else if (groupChoice == "6")
            {
                Console.Write("\nEnter comic title to search: ");
                string title = Console.ReadLine() ?? "";

                var results = searchService.SearchByTitle(title);
                historyService.RecordResults(results);

                Console.WriteLine($"\nSearch results: {results.Count}");

                foreach (var comic in results.Take(20))
                {
                    Console.WriteLine($"- {comic.Title}");
                }

                if (results.Count == 0)
                {
                    Console.WriteLine("No matching comics found.");
                }
            }
            else if (groupChoice == "7")
            {
                Console.WriteLine("\n===== ADVANCED COMIC SEARCH =====");

                Console.Write("Enter author (or press Enter to skip): ");
                string author = Console.ReadLine() ?? "";

                Console.Write("Enter publication year (or press Enter to skip): ");
                string year = Console.ReadLine() ?? "";

                Console.Write("Enter genre (or press Enter to skip): ");
                string searchGenre = Console.ReadLine() ?? "";

                Console.Write("Enter edition (or press Enter to skip): ");
                string edition = Console.ReadLine() ?? "";

                Console.Write("Enter language (or press Enter to skip): ");
                string language = Console.ReadLine() ?? "";

                if (!string.IsNullOrWhiteSpace(author) ||
    !string.IsNullOrWhiteSpace(year) ||
    !string.IsNullOrWhiteSpace(searchGenre) ||
    !string.IsNullOrWhiteSpace(edition) ||
    !string.IsNullOrWhiteSpace(language))
                {
                    string query = $"Author: {author}; Year: {year}; Genre: {searchGenre}; Edition: {edition}; Language: {language}";

                    historyService.RecordSearch(query);
                }
                var results = searchService.AdvancedSearch(
                    author, year, searchGenre, edition, language);
                historyService.RecordResults(results);

                Console.WriteLine($"\nAdvanced search results: {results.Count}");

                foreach (var comic in results.Take(20))
                {
                    Console.WriteLine($"- {comic.Title}");
                }

                if (results.Count == 0)
                {
                    Console.WriteLine("No matching comics found.");
                }
            }
            else if (groupChoice == "9")
            {
                Console.WriteLine("\n===== SEARCH REPORTS =====");

                Console.WriteLine("\nTop 10 Search Queries:");
                var topQueries = historyService.GetTop10Queries();

                if (topQueries.Count == 0)
                    Console.WriteLine("No search history available.");
                else
                    foreach (var query in topQueries)
                        Console.WriteLine(query);

                Console.WriteLine("\nTop 10 Search Results:");
                var topResults = historyService.GetTop10Results();

                if (topResults.Count == 0)
                    Console.WriteLine("No search results recorded.");
                else
                    foreach (var result in topResults)
                        Console.WriteLine($"{result.Title} - {result.Count} appearances");

                Console.WriteLine("\nComics appearing in more than 100 search results:");
                var popularComics = historyService.GetComicsOver100Searches();

                if (popularComics.Count == 0)
                    Console.WriteLine("No comics have appeared in more than 100 search results yet.");
                else
                    foreach (var comic in popularComics)
                        Console.WriteLine($"{comic.Title} - {comic.Count} appearances");
            }
            else
            {
                Console.WriteLine("Invalid selection.");
            }

        }
    } while (true);
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();