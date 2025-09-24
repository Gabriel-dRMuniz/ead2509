using Microsoft.AspNetCore.Mvc;
using ApiFut.Context;
using ApiFut.Models;
using ApiFut.DTOS;
using AutoMapper;

namespace ApiFut.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LigaController : ControllerBase
    {
        private readonly FutebolContext _context;
        private readonly IMapper _mapper;

        public LigaController(FutebolContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult ObterTodas()
        {
            var ligas = _context.Ligas.ToList();
            var ligasDto = _mapper.Map<List<LigaReadDto>>(ligas);

            return Ok(ligasDto);
        }

        [HttpGet("{id}")]
        public IActionResult ObterPorId(int id)
        {
            var liga = _context.Ligas.Find(id);
            if (liga == null)
                return NotFound("Liga não encontrada");

            var ligaDto = _mapper.Map<LigaReadDto>(liga);
            return Ok(ligaDto);
        }

        [HttpPost]
        public IActionResult Create([FromBody] LigaCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var novaLiga = _mapper.Map<Liga>(dto);
            _context.Ligas.Add(novaLiga);
            _context.SaveChanges();

            var ligaReadDto = _mapper.Map<LigaReadDto>(novaLiga);
            return CreatedAtAction(nameof(ObterPorId), new { id = novaLiga.Id }, ligaReadDto);
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, [FromBody] LigaCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var liga = _context.Ligas.Find(id);
            if (liga == null)
                return NotFound("Liga não encontrada");

            _mapper.Map(dto, liga); // aplica mudanças
            _context.SaveChanges();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var liga = _context.Ligas.Find(id);
            if (liga == null)
                return NotFound("Liga não encontrada");

            _context.Ligas.Remove(liga);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
