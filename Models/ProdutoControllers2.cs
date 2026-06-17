using Microsoft.AspNetCore.Mvc;
using API.Models;
using System.Collections.Generic;
using System.Linq;

namespace API.Controllers

{
    [ApiController]
    [Route("produtos")]
    public class ProdutosController2 : ControllerBase
    {
        private static List<Produto> produtos = new()
        {
            new Produto { Id = 1, Nome = "Chaveiro", Preco = 10.99, Quantidade = 2 },
            new Produto { Id = 2, Nome = "Caneca", Preco = 20.99, Quantidade = 4 }
        };


        [HttpPost]
        public IActionResult Create([FromBody] Produto novoProduto)
        {
            if (novoProduto == null)
                return BadRequest("Produto inválido.");

            novoProduto.Id = produtos.Any() ? produtos.Max(p => p.Id) + 1 : 1;

            produtos.Add(novoProduto);

            return CreatedAtAction(nameof(Create), novoProduto);
        }
    }
}
