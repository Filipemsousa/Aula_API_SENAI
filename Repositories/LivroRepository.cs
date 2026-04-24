using API_aula01.Data;
using API_aula01.Models;
using Microsoft.EntityFrameworkCore;


namespace API_aula01.Repositories
{
    //conexao
    public class LivroRepository : ILivroRepository
    {
        private readonly AppDbContext _context;

        public LivroRepository(AppDbContext context)
        {
            _context = context;
        }

        //busca o dado
        public async Task<IEnumerable<Livro>> ListarTodos()
        {
            return await _context.Livros.ToListAsync();
        }

        //salvar no banco
        public async Task Adicionar(Livro livro)
        {
            await _context.Livros.AddAsync(livro);
            await _context.SaveChangesAsync();
        }

    }
}
