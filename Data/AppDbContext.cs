using Microsoft.EntityFrameworkCore;
using API_aula01.Models;

namespace API_aula01.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Livro> Livros { get; set; }
        public DbSet<Categorias> Categorias { get; set; }
    }
}
