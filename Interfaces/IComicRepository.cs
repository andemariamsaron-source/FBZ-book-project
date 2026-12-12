using FBZComicEncyclopedia.Models;

namespace FBZComicEncyclopedia.Interfaces
{
    public interface IComicRepository
    {
        List<Comic> GetAllComics();

        void LoadComics(string filePath);
    }
}