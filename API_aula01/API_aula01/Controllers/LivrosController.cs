using Microsoft.AspNetCore.Mvc;

namespace API_aula01.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class  LivrosController: ControllerBase
    {
        //rota GET simples para teste
        [HttpGet]
        public IActionResult GetLivros()
        {
            //Criando uma lista
            var livros = new List<string>
           {
               "Biblioteca da Meia Noite",
               "Senhor dos Anéis",
               "Harry Potter",
           };
            //Retornando a lista de livros
            return Ok(livros);
        }

        [HttpGet]
        public void Get()
        {
            Console.WriteLine("Boas vindas");
        }

    }
}
