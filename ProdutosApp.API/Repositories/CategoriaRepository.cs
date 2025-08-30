using ProdutosApp.API.Contexts;
using ProdutosApp.API.Entities;

namespace ProdutosApp.API.Repositories
{
    public class CategoriaRepository
    {
        public List<Categoria> ObterTodos()
        {
            using (var context = new DataContext())
            {
                return context.Set<Categoria>()
                    .OrderBy(c=> c.Nome)
                    .ToList();
            }
        }  
    }
}
