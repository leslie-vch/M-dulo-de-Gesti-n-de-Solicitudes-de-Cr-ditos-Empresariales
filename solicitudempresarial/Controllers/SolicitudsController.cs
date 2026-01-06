using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using solicitudempresarial.DAO;
using solicitudempresarial.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace solicitudempresarial.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SolicitudsController : ControllerBase
    {
        private readonly BibliotecaContext _context;

        public SolicitudsController(BibliotecaContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Admin")]
        // GET: api/Solicituds
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SoliDAO>>> GetSolicituds()
        {
            var solicitudes = await _context.Solicituds
                .Select(s => new SoliDAO
                {
                    Fecha = s.Fecha,
                    TipoCredito = s.TipoCredito,
                    Monto = s.Monto,
                    Estado = s.Estado,
                    Prioridad = s.Prioridad,
                    Usuarios = s.IdusuarioNavigation == null ? null : new UserDAO
                    {
                        Id = s.IdusuarioNavigation.Id,
                        Nombre = s.IdusuarioNavigation.Nombre, 
                        Cedula = s.IdusuarioNavigation.Cedula,
                        Roles = s.IdusuarioNavigation.IdRols.Select(ur => new RolDAOGet
                        {
                            Id = ur.Id,
                            Nombre = ur.Nombre
                        }).ToList()
                    }
                }).ToListAsync();
            return Ok(solicitudes);
        }

        // GET: api/Solicituds/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Solicitud>> GetSolicitud(int id)
        {
            var solicitud = await _context.Solicituds.FindAsync(id);

            if (solicitud == null)
            {
                return NotFound();
            }

            return solicitud;
        }

        // PUT: api/Solicituds/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSolicitud(int id, SolicitudDAO solicitud)
        {
            if (id <= 0)
            {
                return BadRequest("El codigo no puede ser menor a 0");
            }
            var solBusqueda = await _context.Solicituds.FindAsync(id);
            if (solBusqueda == null)
            {
                return BadRequest();
            }
            solBusqueda.Fecha = solicitud.Fecha;
            solBusqueda.TipoCredito = solicitud.TipoCredito;
            solBusqueda.Monto = solicitud.Monto;
            solBusqueda.Estado = solicitud.Estado;
            solBusqueda.Prioridad = solicitud.Prioridad;
            solBusqueda.Idusuario = solicitud.Idusuario;
            await _context.SaveChangesAsync();
            return Ok(solBusqueda);
        }

        // POST: api/Solicituds
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<SolicitudDAO>> PostSolicitud(SolicitudDAO solicitud)
        {
            if((string.IsNullOrWhiteSpace(solicitud.Estado))||
                (string.IsNullOrWhiteSpace(solicitud.Prioridad) )|| 
                (solicitud.Fecha == null) ||
                    (solicitud.Monto==null) ||
                    (string.IsNullOrWhiteSpace(solicitud.TipoCredito)))
                {
                return BadRequest("Debe completar los campos");
            }
            var respuestaCinco = await _context.Solicituds.Where(s =>
            s.Idusuario == solicitud.Idusuario).CountAsync();
            if (respuestaCinco >= 5)
            {
                return BadRequest("El usuario ha superado la cantidad de solicitudes");
            }
            var nuevo = new Solicitud
            {
                Fecha = solicitud.Fecha,    
                TipoCredito= solicitud.TipoCredito,
                Monto= solicitud.Monto,
                Estado= solicitud.Estado,
                Prioridad= solicitud.Prioridad,
                Idusuario= solicitud.Idusuario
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

        // DELETE: api/Solicituds/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSolicitud(int id)
        {
            var solicitud = await _context.Solicituds.FindAsync(id);
            if (solicitud == null)
            {
                return NotFound();
            }

            _context.Solicituds.Remove(solicitud);
            await _context.SaveChangesAsync();

            return NoContent();
        }


        //Asociar un usuario con una solicitud
        //Cada usuario puede tener 5 solicitudes asignadas como maximo
        [HttpPost("susuario")]
        public async Task<ActionResult<SolicitudDAO>> AsignarUsuarioASolicitud(int solicitudId, int usuarioId)
        {
            var solicitud = await _context.Solicituds.FindAsync(solicitudId);
            if (solicitud == null)
            {
                return NotFound("Solicitud no encontrada");
            }
            var usuario = await _context.Usuarios.FindAsync(usuarioId);
            if (usuario == null)
            {
                return NotFound("Usuario no encontrado");
            }
            var solicitudesAsignadas = await _context.Solicituds
                .Where(s => s.Idusuario == usuarioId)
                .CountAsync();
            if (solicitudesAsignadas >= 5)
            {
                return BadRequest("El usuario ya tiene el maximo de solicitudes asignadas");
            }
            solicitud.Idusuario = usuarioId;
            await _context.SaveChangesAsync();
            return Ok(new
            {
                Mensaje="éxito al crear",
                SolicitudId = solicitud.Id,
                UsuarioId = solicitud.Idusuario
            });
        }

        //solicitudes de alta prioridad 
        [HttpGet("tcoun")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetSolicitudesAltaPrioridad()
        {
            var solicitudesAltaPrioridad = await _context.Solicituds
                .Where(s => s.Prioridad == "Alta")
                .ToListAsync();
            return Ok(solicitudesAltaPrioridad);
        }

        //solicitudes de prioridad media 
        [HttpGet("total")]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetSolicitudesMediaPrioridad()
        {
            var solicitudMedia = await _context.Solicituds.Where(s => s.Estado == "Media").ToListAsync();
            return Ok(solicitudMedia);
        }

        [HttpGet("conteo")]
        public async Task<ActionResult<int>> GetTotalSolicitudesPorEstado(string Estado, string TipoCredito)
        {
            var total = await _context.Solicituds.Where(s=>s.Estado==Estado && s.TipoCredito==TipoCredito).CountAsync();
            return Ok(total);
        }

        [HttpGet("top")]
        public async Task<ActionResult<decimal>> GetTopCinco()
        {
            var top = await _context.Solicituds.OrderByDescending(m=> m.Monto).Select(
                m=> m.Monto).Take(5).ToListAsync();
            return Ok(top);

        }
     
    }
}
