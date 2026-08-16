using CosmeticServer.API.Data.Context;
using CosmeticServer.API.Data.Entities;
using CosmeticServer.API.Dtos.TestimonialDtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CosmeticServer.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestimonialController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TestimonialController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Testimonials
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResultTestimonialDto>>> GetTestimonials()
        {
            var values = await _context.Testimonials
                .Select(x => new ResultTestimonialDto
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    ImageUrl = x.ImageUrl,
                    Comment = x.Comment,
                    Rating = x.Rating
                })
                .ToListAsync();

            return Ok(values);
        }

        // GET: api/Testimonials/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ResultTestimonialDto>> GetTestimonial(int id)
        {
            var value = await _context.Testimonials.FindAsync(id);

            if (value == null)
            {
                return NotFound(new { message = $"{id} ID'li referans yorumu bulunamadı." });
            }

            var resultDto = new ResultTestimonialDto
            {
                Id = value.Id,
                FullName = value.FullName,
                ImageUrl = value.ImageUrl,
                Comment = value.Comment,
                Rating = value.Rating
            };

            return Ok(resultDto);
        }

        // POST: api/Testimonials
        [HttpPost]
        public async Task<IActionResult> CreateTestimonial([FromBody] CreateTestimonialDto createDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (createDto.Rating < 1 || createDto.Rating > 5)
            {
                return BadRequest(new { message = "Puan (Rating) 1 ile 5 arasında olmalıdır." });
            }

            var testimonial = new Testimonial
            {
                FullName = createDto.FullName,
                ImageUrl = createDto.ImageUrl,
                Comment = createDto.Comment,
                Rating = createDto.Rating
            };

            _context.Testimonials.Add(testimonial);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTestimonial), new { id = testimonial.Id }, createDto);
        }

        // PUT: api/Testimonials/5
        [HttpPut]
        public async Task<IActionResult> UpdateTestimonial([FromBody] UpdateTestimonialDto updateDto)
        {
            var existingTestimonial = await _context.Testimonials.FindAsync(updateDto.Id);

            if (existingTestimonial == null)
            {
                return NotFound(new { message = $"{updateDto.Id} ID'li yorum bulunamadı." });
            }

            existingTestimonial.FullName = updateDto.FullName;
            existingTestimonial.ImageUrl = updateDto.ImageUrl;
            existingTestimonial.Comment = updateDto.Comment;
            existingTestimonial.Rating = updateDto.Rating;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Yorum başarıyla güncellendi." });
        }

        // DELETE: api/Testimonials/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTestimonial(int id)
        {
            var value = await _context.Testimonials.FindAsync(id);

            if (value == null)
            {
                return NotFound(new { message = $"{id} ID'li yorum bulunamadı." });
            }

            _context.Testimonials.Remove(value);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"{id} ID'li yorum başarıyla silindi." });
        }
    }
}