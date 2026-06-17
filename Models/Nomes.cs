using Microsoft.AspNetCore.Mvc;
using API.Models;
using System.Collections.Generic;
using System.Linq;

namespace APImodels
{
    [ApiController]
    [Route("produtos")]
    public class ProdutosController : ControllerBase
    {
        private static List<Produto> produtos = new()
        {
            new Produto { Id = 1, Nome = "Chaveiro Flamengo", Preco = 10.99, Quantidade = 2 },
            new Produto { Id = 2, Nome = "Caneca Flamengo", Preco = 20.99, Quantidade = 4 },
            new Produto { Id = 3, Nome = "Camiseta Flamengo", Preco = 150.99, Quantidade = 8 },
            new Produto { Id = 4, Nome = "Almofada Decorativa", Preco = 120.99, Quantidade = 2 }
        };
        [HttpGet("nome/{nome}")]
        public IActionResult GetByNome(string nome)
        {
            var resultado = produtos
                .Where(p => p.Nome.ToLower().Contains(nome.ToLower()))
                .ToList();

            if (!resultado.Any())
                return NotFound("Nenhum produto encontrado com esse nome.");

            return Ok(resultado);
        }
    }
}