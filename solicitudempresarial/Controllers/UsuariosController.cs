using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using solicitudempresarial.DAO;
using solicitudempresarial.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace solicitudempresarial.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly BibliotecaContext _context;

        public UsuariosController(BibliotecaContext context)
        {
            _context = context;
        }

        // GET: api/Usuarios
        [Authorize(Roles = "Cliente")]
        [HttpGet]
        //mostrar el usuario junto con su rol
        public async Task<ActionResult<IEnumerable<UserDAO>>> GetUsuarios()
        {

            var usuarios = await _context.Usuarios
                .Select(u => new UserDAO
                {
                    Nombre = u.Nombre,
                    Cedula = u.Cedula,
                    Roles = u.IdRols.Select(ru => new RolDAOGet
                    {
                        Id = ru.Id,
                        Nombre = ru.Nombre
                    }).ToList()
                })
                .ToListAsync();
            return Ok(usuarios);
        }

        // GET: api/Usuarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
            {
                return NotFound();
            }

            return usuario;
        }

        // PUT: api/Usuarios/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsuario(int id, UsuarioDAO usuario)
        {
            if (id <= 0)
            {
                return BadRequest("El codigo no puede ser menor a 0");
            }
            var usuarioBusqueda = await _context.Usuarios.FindAsync(id);
            if (usuarioBusqueda == null){
                return BadRequest();
            }
            usuarioBusqueda.Nombre= usuario.Nombre;
            usuarioBusqueda.Cedula=usuario.Cedula;
            await _context.SaveChangesAsync();
            return Ok(usuario);
        }

        // POST: api/Usuarios
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<UsuarioDAO>> PostUsuario(UsuarioDAO usuario)
        {
            var existe = await _context.Usuarios.AnyAsync(u=> u.Nombre ==usuario.Nombre);
            if (existe)
            {
                return BadRequest("Ya existe el usuario");
            }
            var nuevo = new Usuario
            {
                Nombre = usuario.Nombre,
                Cedula = usuario.Cedula,
            };
            try
            {
                _context.Add(nuevo);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return BadRequest("Error" + ex);
            }
            return Ok(nuevo);
        }

        // DELETE: api/Usuarios/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        
    }
}
