using DevSecOpsTaskManagementAPI.DTOs;
using DevSecOpsTaskManagementAPI.Models;
using DevSecOpsTaskManagementAPI.Repositories;

namespace DevSecOpsTaskManagementAPI.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;
        private readonly ILogger<TaskService> _logger;

        public TaskService(ITaskRepository repository, ILogger<TaskService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync()
        {
            var tasks = await _repository.GetAllAsync();

            return tasks.Select(task => new TaskResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                UserId = task.UserId,
                CreatedAt = task.CreatedAt
            });
        }

        public async Task<TaskResponseDto?> GetTaskByIdAsync(int id)
        {
            var task = await _repository.GetByIdAsync(id);

            if (task == null)
            {
                return null;
            }

            return new TaskResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                UserId = task.UserId,
                CreatedAt = task.CreatedAt
            };
        }

        public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto)
        {
            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                Priority = dto.Priority,
                UserId = dto.UserId
            };

            var createdTask = await _repository.CreateAsync(task);

            _logger.LogInformation("Task created with ID {TaskId}", createdTask.Id);

            return new TaskResponseDto
            {
                Id = createdTask.Id,
                Title = createdTask.Title,
                Description = createdTask.Description,
                Status = createdTask.Status,
                Priority = createdTask.Priority,
                UserId = createdTask.UserId,
                CreatedAt = createdTask.CreatedAt
            };
        }

        public async Task<bool> UpdateTaskAsync(int id, CreateTaskDto dto)
        {
            var task = await _repository.GetByIdAsync(id);

            if (task == null)
            {
                return false;
            }

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Status = dto.Status;
            task.Priority = dto.Priority;
            task.UserId = dto.UserId;

            await _repository.UpdateAsync(task);

            return true;
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await _repository.GetByIdAsync(id);

            if (task == null)
            {
                return false;
            }

            await _repository.DeleteAsync(id);

            return true;
        }
    }
}