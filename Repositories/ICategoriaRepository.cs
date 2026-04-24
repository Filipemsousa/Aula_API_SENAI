using API_aula01.Models;

namespace API_aula01.Repositories
{
    public interface ICategoriaRepository
    {
        Task<IEnumerable<Categorias>> ListarTodos();
        Task Adicionar(Categorias categoria);
    }

}
