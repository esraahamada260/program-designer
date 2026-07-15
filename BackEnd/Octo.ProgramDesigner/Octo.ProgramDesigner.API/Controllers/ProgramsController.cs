using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Octo.ProgramDesigner
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProgramsController : ControllerBase
    {
        private readonly IProgramRepository _repository;
        private readonly IProgramValidationService _validationService;

        //================================================================

        public ProgramsController(IProgramRepository repository,
                                  IProgramValidationService validationService)
        {
            _repository = repository;
            _validationService = validationService;
        }

        //================================================================

        [HttpPost]
        public IActionResult Create(CreateProgramRequest request)
        {
            var program = ProgramMapper.ToModel(request);
            _repository.Add(program);
            return CreatedAtAction(
                nameof(GetById),
                new {id = program.Id},
                program
            );
        }

        //================================================================

        [HttpGet("{id:guid}")]
        public IActionResult GetById(Guid id)
        {
            var program = _repository.GetById(id);
            if(program is null)
            {
                return NotFound();
            }
            return Ok(program);
        }

        //================================================================

        [HttpPost("{id:guid}/validate")]
        public IActionResult Validate(Guid id)
        {
            var program = _repository.GetById(id);
            if(program is null)
            {
                return NotFound();
            }
            var result = _validationService.Validate(program);
            return Ok(result);
        }

    }
}
