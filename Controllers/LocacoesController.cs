using Microsoft.AspNetCore.Mvc;
using LocadoraCarros.Data;
using LocadoraCarros.DTOs;
using Microsoft.EntityFrameworkCore;

namespace LocadoraCarros.Controllers
{ // <--- ESSA CHAVE ABRE O NAMESPACE
    [Route("api/[controller]")]
    [ApiController]
    public class LocacoesController : ControllerBase
    { // <--- ESSA CHAVE ABRE A CLASSE
        
        private readonly AppDbContext _context;

        public LocacoesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("calcular")] // <--- O ATRIBUTO SÓ VALE AQUI DENTRO
        public async Task<IActionResult> Calcular([FromBody] LocacaoRequest request)
        {
            // ... lógica de cálculo ...
            return Ok();
        }
    } // <--- FECHA A CLASSE
} // <--- FECHA O NAMESPACE