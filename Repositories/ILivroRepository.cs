using API_aula01.Models;
namespace API_aula01.Repositories
{
    public interface ILivroRepository
    {
        Task<IEnumerable<Livro>> ListarTodos();
        Task Adicionar(Livro livro);
    }
}
