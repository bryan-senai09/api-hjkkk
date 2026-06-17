using Microsoft.AspNetCore.Mvc;
using API.Models;
using System.Collections.Generic;
using System.Linq;

namespace API.Models
{
    [ApiController]
    [Route("produtos")]
    public class ProdutosController : ControllerBase
    {
        private static List<Produto> produtos = new()
        {
            new Produto { Id = 1, Nome = "Chaveiro", Preco = 10.99, Quantidade = 2 },
            new Produto { Id = 2, Nome = "Prato de Cerâmica", Preco = 20.99, Quantidade = 4 },
            new Produto { Id = 3, Nome = "Caneca Personalizada", Preco = 150.99, Quantidade = 8 },
            new Produto { Id = 4, Nome = "Camiseta Estampada", Preco = 699.99, Quantidade = 10 },
            new Produto { Id = 5, Nome = "Almofada Decorativa", Preco = 120.99, Quantidade = 2 }
        };

        [HttpGet("acima-de-100")]
        public IActionResult GetAcimaDe100()
        {
            var produtosFiltrados = produtos
                .Where(p => p.Preco > 100)
                .ToList();

            return Ok(produtosFiltrados);
        }
    }
}