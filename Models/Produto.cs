using Microsoft.AspNetCore.Mvc;
using API.Models;

namespace API
{
    [ApiController]
    [Route("produtos")]
    public class ProdutosController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Produto>> Get()
        {
            var produtos = new List<Produto>
            {
                new Produto { Id = 1, Nome = "Notebook", Preco = (double)3500.00m },
                new Produto { Id = 2, Nome = "Mouse", Preco = (double)80.00m },
                new Produto { Id = 3, Nome = "Teclado", Preco = (double)150.00m }
            };

            return Ok(produtos);
        }
    }
}