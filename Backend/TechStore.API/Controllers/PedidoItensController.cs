
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TechStore.Application.DTOs;
using TechStore.Application.Interfaces;

namespace TechStore.API.Controllers
{
    [ApiController]
    [Route("api/pedidos/{pedidoId}/itens")]
    [Authorize]
    public class PedidoItensController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;

        public PedidoItensController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int pedidoId)
        {
            try
            {
                var itens = await _pedidoService.GetAllItemsAsync(pedidoId);
                return Ok(itens);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("{itemId}")]
        public async Task<IActionResult> GetById(int pedidoId, int itemId)
        {
            try
            {
                var item = await _pedidoService.GetItemByIdAsync(pedidoId, itemId);
                return Ok(item);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Add(int pedidoId, [FromBody] PedidoItemCreateDto itemDto)
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var novoItem = await _pedidoService.AddItemAsync(pedidoId, itemDto, usuarioId);
                return CreatedAtAction(nameof(GetById), new { pedidoId = pedidoId, itemId = novoItem.Id }, novoItem);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{itemId}")]
        public async Task<IActionResult> Update(int pedidoId, int itemId, [FromBody] PedidoItemUpdateDto itemDto)
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                await _pedidoService.UpdateItemAsync(pedidoId, itemId, itemDto, usuarioId);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{itemId}")]
        public async Task<IActionResult> Remove(int pedidoId, int itemId)
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                await _pedidoService.RemoveItemAsync(pedidoId, itemId, usuarioId);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
