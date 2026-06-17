using Microsoft.AspNetCore.Mvc;
using API.Models;
using System.Collections.Generic;

namespace API.Models
{
    [ApiController]
    [Route("clientes")]
    public class ClientesController : ControllerBase
    {
        private static List<Cliente> clientes = new()
        {
            new Cliente { Id = 1, Nome = "João Silva", Email = "joao@email.com" },
            new Cliente { Id = 2, Nome = "Maria Souza", Email = "maria@email.com" },
            new Cliente { Id = 3, Nome = "Pedro Lima", Email = "pedro@email.com" }
        };

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(clientes);
        }
    }
}