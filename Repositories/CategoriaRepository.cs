using API_aula01.Data;
using API_aula01.Models;
using Microsoft.EntityFrameworkCore;

namespace API_aula01.Repositories
{
    public class CategoriaRepository: ICategoriaRepository
    {
        private readonly AppDbContext _context;

        public CategoriaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Categorias>> ListarTodos()
        {
            return await _context.Categorias.ToListAsync();
        }

        public async Task Adicionar(Categorias categoria)
        {
            await _context.Categorias.AddAsync(categoria);
            await _context.SaveChangesAsync();
        } public async Task Delete(int id) {    
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria != null)
            {
                _context.Categorias.Remove(categoria);
                await _context.SaveChangesAsync();
            }
        }
    }           

}
