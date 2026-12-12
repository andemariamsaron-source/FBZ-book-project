using FBZComicEncyclopedia.Interfaces;
using FBZComicEncyclopedia.Models;

namespace FBZComicEncyclopedia.Data
{
    public class ComicRepository : IComicRepository
    {
        private readonly List<Comic> _comics = new();

        private readonly CsvDataLoader _dataLoader;

        public ComicRepository(CsvDataLoader dataLoader)
        {
            _dataLoader = dataLoader;
        }

        public void LoadComics(string filePath)
        {
            _comics.Clear();

            _comics.AddRange(
                _dataLoader.LoadComics(filePath));
        }

        public List<Comic> GetAllComics()
        {
            return _comics.ToList();
        }
    }
}