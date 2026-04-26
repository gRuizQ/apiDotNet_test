using ApiDotNet.Data;
using ApiDotNet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiDotNet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonagensController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public PersonagensController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpPost]
        public async Task<ActionResult<Personagem>> AddPersonagem(Personagem personagem)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(personagem);
            }
            _appDbContext.Personagens.Add(personagem);
            await _appDbContext.SaveChangesAsync();
            
            return Created($"Personagem criada com sucesso! ID: {personagem.Id}", personagem);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Personagem>>> GetPersonagens()
        {
            var personagens = await _appDbContext.Personagens.ToListAsync();

            return Ok(personagens);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Personagem>> GetPersonagem(int id)
        {
            var personagem = await _appDbContext.Personagens.FindAsync(id);
            if (personagem == null)
            {
                return NotFound($"Personagem com ID {id} não encontrado");
            }

            return Ok(personagem);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePersonagem(int id, [FromBody] Personagem personagem)
        {
            var existingPersonagem = await _appDbContext.Personagens.FindAsync(id);

            if (existingPersonagem == null)
            {
                return NotFound($"Personagem com ID {id} não encontrado...");
            }

            _appDbContext.Entry(existingPersonagem).CurrentValues.SetValues(personagem);
            await _appDbContext.SaveChangesAsync();

            return StatusCode(201, existingPersonagem);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePersonagem(int id)
        {
            var personagem = await _appDbContext.Personagens.FindAsync(id);

            if (personagem == null)
            {
                return NotFound($"Personagem com ID {id} não encontrado...");
            }

            _appDbContext.Personagens.Remove(personagem);
            await _appDbContext.SaveChangesAsync();

            return Ok($"Personagem com ID {id} excluído com sucesso!");
        }
    }
}