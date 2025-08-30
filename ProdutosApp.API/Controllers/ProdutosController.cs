using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProdutosApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        [HttpPost]
        public IActionResult Post()
        {
            return Ok("Produto cadastrado com sucesso!");
        }

        [HttpPut]
        public IActionResult Put()
        {
            return Ok("Produto alterado com sucesso!");
        }

        [HttpDelete]
        public IActionResult Delete()
        {
            return Ok("Produto deletado com sucesso!");
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok("Todos os produtos cadastrados!");
        }
    }
}
