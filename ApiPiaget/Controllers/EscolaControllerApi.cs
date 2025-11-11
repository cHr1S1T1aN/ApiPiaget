using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service;

namespace ApiPiaget.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EscolaControllerApi : ControllerBase
    {
        private readonly EscolaService _service;
        public EscolaControllerApi(EscolaService service) => _service = service;

        [HttpGet] public async Task<ActionResult<IEnumerable<EscolaDto>>> GetAll() => Ok(await _service.GetAllAsync());
        [HttpGet("{id}")] public async Task<ActionResult<EscolaDto>> GetById(Guid id) => await _service.GetByIdAsync(id) is var e ? Ok(e) : NotFound();
        [HttpPost] public async Task<ActionResult<EscolaDto>> Create([FromBody] EscolaInputDto dto) => !ModelState.IsValid ? BadRequest(ModelState) : CreatedAtAction(nameof(GetById), new { id = (await _service.CreateAsync(dto)).Id }, await _service.CreateAsync(dto));
        [HttpPut("{id}")] public async Task<ActionResult<EscolaDto>> Update(Guid id, [FromBody] EscolaInputDto dto) => !ModelState.IsValid ? BadRequest(ModelState) : await _service.UpdateAsync(id, dto) is var u ? Ok(u) : NotFound();
        [HttpDelete("{id}")] public async Task<IActionResult> Delete(Guid id) => await _service.DeleteAsync(id) ? NoContent() : NotFound();
    }
}
}
