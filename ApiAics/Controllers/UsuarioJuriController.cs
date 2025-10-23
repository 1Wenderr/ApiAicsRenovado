using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ApiAics.Models;
using ApiAics.Repositorios.Interfaces;

namespace ApiAics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioJuriController : Controller
    {
        private readonly IUsuarioJuriRepositorio _usuarioJuriRepositorio;
        public UsuarioJuriController(IUsuarioJuriRepositorio usuarioJuriRepositorio)
        {
            _usuarioJuriRepositorio = usuarioJuriRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<UsuarioJuriModel>>> BuscarTodosUsuariosJuri()
        {
            List<UsuarioJuriModel> usuariosjuri = await _usuarioJuriRepositorio.BuscarTodosUsuariosJuri();
            return Ok(usuariosjuri);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioJuriModel>> BuscarPorId(int id)
        {
            UsuarioJuriModel usuariosjuri = await _usuarioJuriRepositorio.BuscarPorId(id);
            return Ok(usuariosjuri);
        }

        [HttpPost]
        public async Task<ActionResult<UsuarioJuriModel>> Adicionar([FromBody] UsuarioJuriModel usuariojuriModel)
        {
            UsuarioJuriModel usuariosjuri = await _usuarioJuriRepositorio.Adicionar(usuariojuriModel);
            return Ok(usuariosjuri);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UsuarioJuriModel>> Atualizar(int id, [FromBody] UsuarioJuriModel usuariojuriModel)
        {
            usuariojuriModel.Id = id;
            UsuarioJuriModel usuariosjuri = await _usuarioJuriRepositorio.Atualizar(usuariojuriModel, id);
            return Ok(usuariosjuri);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<UsuarioJuriModel>> Apagar(int id)
        {
            bool apagado = await _usuarioJuriRepositorio.Apagar(id);
            return Ok(apagado);
        }

    }
}
