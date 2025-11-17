using Microsoft.AspNetCore.Mvc;
using TaskBoard.DTOs;
using TaskBoard.Services;

namespace TaskBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly ProjectService _projectService;

        public ProjectsController(ProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            var skip = (page - 1) * pageSize;
            var dtos = await _projectService.ListDtosAsync(skip, pageSize, cancellationToken);
            return Ok(dtos);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken = default)
        {
            var dto = await _projectService.GetDtoAsync(id, cancellationToken);
            if (dto == null) return NotFound();
            return Ok(dto);
        }

        public class CreateProjectRequest
        {
            public string Name { get; set; } = string.Empty;
            public string? Description { get; set; }
            public string OwnerId { get; set; } = string.Empty;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProjectRequest req, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(req.Name))
                return BadRequest(new { error = "name is required" });
            if (string.IsNullOrWhiteSpace(req.OwnerId))
                return BadRequest(new { error = "ownerId is required" });

            var project = await _projectService.CreateAsync(req.Name.Trim(), req.Description?.Trim(), req.OwnerId.Trim(), cancellationToken);
            var dto = await _projectService.GetDtoAsync(project.Id, cancellationToken);
            return CreatedAtAction(nameof(Get), new { id = project.Id }, dto);
        }
    }
}
