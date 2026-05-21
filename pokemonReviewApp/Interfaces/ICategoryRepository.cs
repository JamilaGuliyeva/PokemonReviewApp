using PokemonReviewApp.Models;

namespace PokemonReviewApp.Interfaces
{
    public interface ICategoryRepository
    {
        ICollection<Category> GetCategories();
        Category GetCategory(int id);
        ICollection<Pokemon> GetPokemonByCategory(int categoryId);
        bool CategoryExists(int id);
        bool CreateCategory(Category categoryMap);
        bool UpdateCategory(Category categoryMap);
        bool UpdateCategory(object category);
        bool DeleteCategory(Category categoryToDelete);
    }
}