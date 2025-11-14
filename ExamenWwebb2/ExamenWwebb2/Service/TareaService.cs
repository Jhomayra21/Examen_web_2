
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ExamenWwebb2.Data;
using ExamenWwebb2.Models;
using ExamenWwebb2.Models.DTOs;

namespace ExamenWwebb2.Service
{
    public class TareaService
    {
        private readonly AppDbContext _appDbContext;
        public TareaService(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public async Task<List<Tarea>> GetAllUserAsync()
        {
            var user = _appDbContext.Tareas.ToListAsync();
            return await user;
        }
        public async Task<Tarea> RegisterUserAsync(RegisterTareaDto dto)
        {
            if (await _appDbContext.Tareas.AnyAsync(u => u.Titulo == dto.Titulo))
                throw new Exception("Titulo ya registrado");
            var user = new Tarea
            {
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                FechaCreacion = dto.FechaCreacion,
                Estado = dto.Estado,
                IdResponsable = dto.IdResponsable,
                IdPrioridad = dto.IdPrioridad
            };

            _appDbContext.Tareas.Add(user);
            await _appDbContext.SaveChangesAsync();
            return user;
        }

        public async Task<Tarea> UpdateUserAsync(UpdateTareaDto dto)
        {
            var user = await _appDbContext.Tareas.FindAsync(dto.Id);
            if (user == null)
                throw new Exception("Tarea no encontrado");

            user.Titulo = dto.Titulo;
            user.Descripcion = dto.Descripcion;
            user.FechaCreacion = dto.FechaCreacion;
            user.Estado = dto.Estado;
            user.IdResponsable = dto.IdResponsable;
            user.IdPrioridad = dto.IdPrioridad;

            _appDbContext.Tareas.Update(user);
            await _appDbContext.SaveChangesAsync();
            return user;
        }

        public async Task DeleteTareaAsync(DeleteTareaDto dto)
        {
            var user = await _appDbContext.Tareas.FindAsync(dto.Id);
            if (user == null)
                throw new Exception("Tarea no encontrado");

            _appDbContext.Tareas.Remove(user);
            await _appDbContext.SaveChangesAsync();
        }

    }
}
