using GestaoChamadosAPI.Data;
using GestaoChamadosAPI.Models; // ajuste para o namespace correto dos seus modelos
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace GestaoChamadosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Senha))
                return BadRequest(new { mensagem = "E-mail e senha são obrigatórios" });

            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.Email == request.Email && u.Senha == request.Senha);

            if (usuario == null)
                return Unauthorized(new { mensagem = "Credenciais inválidas" });

            // 🔒 (aqui futuramente você pode implementar JWT de verdade)
            return Ok(new
            {
                id = usuario.Id,
                nome = usuario.Nome,
                email = usuario.Email,
                perfil = usuario.Perfil, // "gestor", "tecnico" ou "usuario"
                token = "token-fake-jwt-123"
            });
        }
    }
}
