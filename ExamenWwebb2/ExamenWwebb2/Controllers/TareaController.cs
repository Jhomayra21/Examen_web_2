using ExamenWwebb2.Models.DTOs;
using ExamenWwebb2.Service;
using Microsoft.AspNetCore.Mvc;

namespace ExamenWwebb2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TareaController : Controller
    {
        

        private readonly TareaService _tareaService;
        public TareaController(TareaService tareaService)
        {
            _tareaService = tareaService;
        }

        [HttpGet("obtener")]
        public async Task<IActionResult> Obtener()
        {
            try
            {
                var user = await _tareaService.GetAllUserAsync();
                return Ok(user);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterTareaDto dto)
        {
            try
            {
                var user = await _tareaService.RegisterUserAsync(dto);
                return Ok(new { message = "Tarea creado", user.Id, user.Titulo, user.Descripcion, user.FechaCreacion, user.Estado, user.IdResponsable, user.IdPrioridad });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update(UpdateTareaDto dto)
        {
            try
            {
                var user = await _tareaService.UpdateUserAsync(dto);
                return Ok(new { message = "Tarea actualizado", user.Id, user.Titulo, user.Descripcion, user.FechaCreacion, user.Estado, user.IdResponsable, user.IdPrioridad });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete(DeleteTareaDto dto)
        {
            try
            {
                await _tareaService.DeleteTareaAsync(dto);
                return Ok(new { message = "Tarea eliminado" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
