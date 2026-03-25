using EstiMateDB.Models;
using EstiMateDB.Services;
using Microsoft.AspNetCore.Mvc;
using EstiMateDB.DTOs;
using EstiMateDB.Mappers;
using System.Collections.Generic;
using System.Linq; 
using System.Threading.Tasks;

namespace EstiMateDB.Controllers
{
    [ApiController]
    // base controller route api/Projects
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly ProjectService _projectService;

        // Constructor ProjectService using DI
        public ProjectsController(ProjectService projectService)
        {
            _projectService = projectService;
        }

        // CREATE PROJECT
        // HTTP POST request: /api/Projects
        [HttpPost]
        public async Task<IActionResult> CreateProject([FromBody] ProjectCreateDto projectDto)
        {
            // check model validation 
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return 400 Bad Request if model is invalid
            }


            //async call to add project

            var createdProjectDto = await _projectService.AddProjectAsync(projectDto);

            // return 201 Created with the location of the new resource
            return CreatedAtAction(nameof(GetProjectById), new { id = createdProjectDto.Id }, createdProjectDto);
        }

        // READ All - get all projects 
        // HTTP GET request: /api/Projects
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectReadDto>>> GetAllProjects()
        {
            var projects = await _projectService.GetAllProjectsAsync();
            return Ok(projects); // return 200 OK with the list of projects
        }

        // READ By ID - get project by ID 
        // HTTP GET request: /api/Projects/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectReadDto>> GetProjectById(int id)
        {
            var project = (await _projectService.GetAllProjectsAsync())
                          .FirstOrDefault(p => p.Id == id);

            if (project == null)
            {
                return NotFound(); // return 404 Not Found if project does not exist
            }
            return Ok(project);
        }
        //UPDATE - update full project data

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProject(int id, [FromBody] ProjectCreateDto projectDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedProject = await _projectService.UpdateProjectAsync(id, projectDto);

            if (updatedProject == null)
            {
                // Повертаємо 400, якщо проєкт не знайдено або статус не дозволяє редагування
                return BadRequest("Project not found or its status does not allow editing.");
            }

            return Ok(updatedProject);
        }

        // UPDATE - update project status
        // HTTP PUT request: /api/Projects/5/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateProjectStatus(int id, [FromBody] string newStatus)
        {
            // status validation
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                return BadRequest("Status can't be empty");
            }

            // use UpdateProjectStatusAsync method from ProjectService to update status
            bool updated = await _projectService.UpdateProjectStatusAsync(id, newStatus);

            if (updated)
            {
                return NoContent(); // return 204 No Content on success 
            }

            return NotFound(); // if project not found
        }

        // DELETE PROJECT
        // HTTP DELETE request: /api/Projects/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            bool deleted = await _projectService.DeleteProjectAsync(id);

            if (deleted)
            {
                return NoContent(); // return 204 No Content on success
            }

            return NotFound(); // if project not found
        }
    }
}