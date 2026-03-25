using EstiMateDB.Data;
using EstiMateDB.DTOs;
using EstiMateDB.Mappers;
using EstiMateDB.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EstiMateDB.Services
{
    public class ProjectService
    {
        private readonly EstiMateDbContext _context;
        private readonly ProjectMapper _mapper;

        // Constructor (Dependency Injection)
        public ProjectService(EstiMateDbContext context, ProjectMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // CREATE A PROJECT
        public async Task<ProjectReadDto> AddProjectAsync(ProjectCreateDto projectDto)
        {
            // Map DTO to Domain Model
            var projectModel = _mapper.MapToProject(projectDto);

            // Define default values
            projectModel.PostDate = System.DateTime.UtcNow;
            projectModel.Status = "Open";

            _context.Projects.Add(projectModel);
            await _context.SaveChangesAsync(); // INSERT SQL

            // IMPORTANT: Reload the project with its related data
            var savedProject = await _context.Projects
                .Include(p => p.Buyer)
                    .ThenInclude(u => u.Role)
                .Include(p => p.Bids)
                    .ThenInclude(b => b.Contractor)
                        .ThenInclude(u => u.Role)
                .FirstOrDefaultAsync(p => p.Id == projectModel.Id);

            // Map back: Domain Model to Read DTO
            return _mapper.MapToProjectReadDto(savedProject);
        }

        // READ - get all projects with buyer info
        public async Task<List<ProjectReadDto>> GetAllProjectsAsync()
        {
            // Eager loading Buyer data with Include
            var projectModels = await _context.Projects
                  .Include(p => p.Buyer)
                      .ThenInclude(u => u.Role)
                  .Include(p => p.Bids)
                      .ThenInclude(b => b.Contractor)
                          .ThenInclude(u => u.Role)
                  .OrderByDescending(p => p.PostDate)
                  .ToListAsync();

            // Map Domain Models to Read DTOs
            return _mapper.MapToProjectReadDtoList(projectModels);
        }

        // UPDATE - Повне редагування проєкту
        // UPDATE - Повне редагування проєкту згідно з ProjectCreateDto
        public async Task<ProjectReadDto> UpdateProjectAsync(int id, ProjectCreateDto projectDto)
        {
            // 1. Шукаємо проєкт разом із вкладеними даними для маппінгу
            var existingProject = await _context.Projects
                .Include(p => p.Buyer)
                    .ThenInclude(u => u.Role)
                .Include(p => p.Bids)
                    .ThenInclude(b => b.Contractor)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (existingProject == null) return null;

            // 2. 🔥 ПЕРЕВІРКА: Редагування дозволено лише для статусів "Open" або "Draft"
            // Якщо контракт уже в процесі, змінювати початкові умови (бюджет/дедлайн) не можна
            if (existingProject.Status != "Open" && existingProject.Status != "Draft")
            {
                return null;
            }

            // 3. Оновлюємо поля моделі безпосередньо з DTO
            existingProject.Title = projectDto.Title;
            existingProject.Description = projectDto.Description;
            existingProject.EstimatedDeadline = projectDto.EstimatedDeadline;
            existingProject.InitialBudget = projectDto.InitialBudget;

            // 4. Зберігаємо зміни в БД
            await _context.SaveChangesAsync();

            // 5. Повертаємо оновлений DTO для фронтенду
            return _mapper.MapToProjectReadDto(existingProject);
        }

        // UPDATE - update project status
        public async Task<bool> UpdateProjectStatusAsync(int projectId, string newStatus)
        {
            var projectToUpdate = await _context.Projects.FindAsync(projectId);
            if (projectToUpdate == null)
            {
                return false;
            }

            projectToUpdate.Status = newStatus;
            await _context.SaveChangesAsync(); // UPDATE SQL
            return true;
        }

        // DELETE - delete a project
        public async Task<bool> DeleteProjectAsync(int projectId)
        {
            var projectToDelete = await _context.Projects.FindAsync(projectId);
            if (projectToDelete == null)
            {
                return false;
            }

            _context.Projects.Remove(projectToDelete);
            await _context.SaveChangesAsync(); // DELETE SQL
            return true;
        }
    }
}