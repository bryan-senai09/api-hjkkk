using Microsoft.AspNetCore.Mvc;
using API.Models;
using System.Collections.Generic;
using System.Linq;

namespace API.Controllers
{
    [ApiController]
    [Route("produtos")]
    public class ProdutosController : ControllerBase
    {
        private static List<Produto> produtos = new()
        {
            new Produto { Id = 1, Nome = "Chaveiro", Preco = 10.99, Quantidade = 2 },
            new Produto { Id = 2, Nome = "Prato de Cerâmica", Preco = 20.99, Quantidade = 4 },
            new Produto { Id = 3, Nome = "Caneca Personalizada Flamengo", Preco = 150.99, Quantidade = 8 },
            new Produto { Id = 4, Nome = "Camiseta Estampada Flamengo", Preco = 699.99, Quantidade = 10 },
            new Produto { Id = 5, Nome = "Almofada Decorativa", Preco = 120.99, Quantidade = 2 },
        };

        [HttpGet("lista-produtos")]
        public IActionResult Get()
        {
            return Ok(produtos);
        }

        [HttpGet("produtos-acima-de-100")]
        public IActionResult ProdutosAcimaDe100()
        {
            var filtrados = produtos.Where(p => p.Preco > 100).ToList();

            if (!filtrados.Any())
                return NotFound("Nenhum produto encontrado com preço acima de 100.");

            return Ok(filtrados);
        }

        [HttpGet("nome/{nome}")]
        public IActionResult BuscarProdutoPorNome(string nome)
        {
            var produto = produtos.FirstOrDefault(p =>
                p.Nome.Equals(nome, System.StringComparison.OrdinalIgnoreCase));

            if (produto == null)
                return NotFound("Produto não encontrado");

            return Ok(produto);
        }

        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var produto = produtos.FirstOrDefault(x => x.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            return Ok(produto);
        }

        [HttpPut("{id}/nome")]
        public IActionResult MudarNome(int id, [FromBody] string novoNome)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado");

            produto.Nome = novoNome;

            return Ok(produto);
        }

        [HttpPut("{id}/preco")]
        public IActionResult MudarPreco(int id, [FromBody] double novoPreco)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            produto.Preco = (double)(decimal)novoPreco;

            return Ok(produto);
        }

        [HttpPut("{id}/quantidade")]
        public IActionResult MudarQuantidade(int id, [FromBody] int novaQuantidade)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado");

            produto.Quantidade = novaQuantidade;

            return Ok(produto);
        }

        [HttpDelete("deletar-todos")]
        public IActionResult DeletarTudo()
        {
            produtos.Clear();
            return Ok("Produtos apagados com sucesso");
        }
    }
}