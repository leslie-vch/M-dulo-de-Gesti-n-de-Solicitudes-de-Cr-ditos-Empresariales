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
    public class RolesController : ControllerBase
    {
        private readonly BibliotecaContext _context;

        public RolesController(BibliotecaContext context)
        {
            _context = context;
        }

        // GET: api/Roles
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RolDAOGet>>> GetRoles()
        {
            var roles = await _context.Roles.Select(
                u => new RolDAOGet
                {
                    Id = u.Id,
                    Nombre = u.Nombre
                }).ToListAsync();
            return Ok(roles);
        }

        // GET: api/Roles/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Role>> GetRole(int id)
        {
            var role = await _context.Roles.FindAsync(id);

            if (role == null)
            {
                return NotFound();
            }

            return role;
        }

        // PUT: api/Roles/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRole(int id, RolDAO role)
        {
            if (id <= 0)
            {
                return BadRequest("El codigo no puede ser menor a 0");
            }
            var rolBusqueda = await _context.Roles.FindAsync(id);
            if (rolBusqueda == null)
            {
                return BadRequest();
            }
            rolBusqueda.Nombre = role.Nombre;
            await _context.SaveChangesAsync();
            return Ok(rolBusqueda);
        }

        // POST: api/Roles
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Role>> PostRole(RolDAO role)
        {
            var existe = await _context.Roles.AnyAsync(u => u.Nombre == role.Nombre);
            if (existe)
            {
                return BadRequest("Ya existe el rol");
            }
            var nuevo = new Role
            {
                Nombre = role.Nombre,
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

        // DELETE: api/Roles/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
            {
                return NotFound();
            }

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
