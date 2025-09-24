using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiFut.Context;
using ApiFut.Models;
using ApiFut.DTOS;
using AutoMapper;
using ApiFut.DTOS;

namespace ApiFut.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TimeController : ControllerBase
    {
        private readonly FutebolContext _context;
        private readonly IMapper _mapper;

        public TimeController(FutebolContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult ObterTodos()
        {
            var times = _context.Times.Include(t => t.Liga).ToList();

            // converte entidade -> DTO
            var timesDto = times.Select(t => new TimeReadDto
            {
                Id = t.Id,
                Nome = t.Nome,
                LigaId = t.LigaId,
                LigaNome = t.Liga.Nome
            });

            return Ok(timesDto);
        }

        [HttpGet("{id}")]
        public IActionResult ObterPorId(int id)
        {
            var time = _context.Times.Include(t => t.Liga).FirstOrDefault(t => t.Id == id);
            if (time == null)
                return NotFound("Time não encontrado");

            var timeDto = new TimeReadDto
            {
                Id = time.Id,
                Nome = time.Nome,
                LigaId = time.LigaId,
                LigaNome = time.Liga.Nome
            };

            return Ok(timeDto);
        }

        [HttpPost]
[HttpPost]
public IActionResult Create([FromBody] TimeCreateDto dto)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    var ligaExistente = _context.Ligas.Find(dto.LigaId);
    if (ligaExistente == null)
        return BadRequest($"Liga com ID {dto.LigaId} não encontrada.");

    var novoTime = _mapper.Map<Time>(dto);

    _context.Times.Add(novoTime);
    _context.SaveChanges();


    _context.Entry(novoTime).Reference(t => t.Liga).Load();

    Console.WriteLine($"Liga carregada: {novoTime.Liga?.Nome}"); // debug

    var timeReadDto = _mapper.Map<TimeReadDto>(novoTime);

    return CreatedAtAction(nameof(ObterPorId), new { id = novoTime.Id }, timeReadDto);
}



        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, [FromBody] TimeCreateDto dto)
        {
            var time = _context.Times.Find(id);
            if (time == null)
                return NotFound("Time não encontrado");

            var liga = _context.Ligas.Find(dto.LigaId);
            if (liga == null)
                return BadRequest($"Liga com ID {dto.LigaId} não encontrada.");

            time.Nome = dto.Nome;
            time.LigaId = dto.LigaId;

            _context.SaveChanges();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var time = _context.Times.Find(id);
            if (time == null)
                return NotFound("Time não encontrado");

            _context.Times.Remove(time);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
