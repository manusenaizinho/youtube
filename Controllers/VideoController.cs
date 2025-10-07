using Microsoft.AspNetCore.Mvc;
using yout.Context;
using yout.DTOs;
using yout.Models;

namespace yout.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VideoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Enviar([FromForm] VideoUploadDto dto)
        {
            if (dto.Arquivo == null || dto.Arquivo.Length == 0)
                return BadRequest("Arquivo inválido.");

            using var ms = new MemoryStream();
            await dto.Arquivo.CopyToAsync(ms);

            var video = new Video
            {
                Titulo = dto.Titulo,
                Descricao = dto.Descricao,
                Conteudo = ms.ToArray()
            };

            _context.Videos.Add(video);
            _context.SaveChanges();

            return CreatedAtAction(nameof(ObterPorId), new { id = video.Id }, video);
        }
        [HttpGet("{id}")]
        public IActionResult ObterPorId(int id)
        {
            var video = _context.Videos.Find(id);
            if (video == null)
                return NotFound("Vídeo não encontrado.");

            return Ok(video);
        }

        [HttpGet("listarTodos")]
        public IActionResult ObterTodos()
        {
            var videos = _context.Videos
                .Select(v => new
                {
                    v.Id,
                    v.Titulo,
                    v.Descricao
                })
                .ToList();

            if (videos.Count == 0)
                return NotFound("Nenhum vídeo encontrado.");

            return Ok(videos);
        }
        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, [FromForm] VideoUploadDto dto)
        {
            var video = _context.Videos.Find(id);
            if (video == null)
                return NotFound("Vídeo não encontrado.");

            video.Titulo = dto.Titulo;
            video.Descricao = dto.Descricao;

            if (dto.Arquivo != null && dto.Arquivo.Length > 0)
            {
                using var ms = new MemoryStream();
                dto.Arquivo.CopyTo(ms);
                video.Conteudo = ms.ToArray();
            }

            _context.Videos.Update(video);
            _context.SaveChanges();

            return Ok(video);
        }

        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var video = _context.Videos.Find(id);
            if (video == null)
                return NotFound("Vídeo não encontrado.");

            _context.Videos.Remove(video);
            _context.SaveChanges();

            return NoContent();
        }
    }
}