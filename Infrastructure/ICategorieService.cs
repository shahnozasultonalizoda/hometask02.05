using Domain;

namespace Infrastructure;

public interface ICategorieService
{
    public Task AddCategorieAsync(Categorie categorie);
    public Task<List<Categorie>> GetCategoriesAsync();
    public Task DeleteCategorieAsync(int id);
    public Task UpdateCategorieAsync(Categorie categorie);


}
