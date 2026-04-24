using API_aula01.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace API_aula01.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class  LivrosController: ControllerBase
    {
        private readonly ILivroRepository _repository;

        public LivrosController(ILivroRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _repository.ListarTodos());

    }
}
