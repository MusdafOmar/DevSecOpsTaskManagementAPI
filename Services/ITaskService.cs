using DevSecOpsTaskManagementAPI.DTOs;

namespace DevSecOpsTaskManagementAPI.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync();
        Task<TaskResponseDto?> GetTaskByIdAsync(int id);
        Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto);
        Task<bool> UpdateTaskAsync(int id, CreateTaskDto dto);
        Task<bool> DeleteTaskAsync(int id);
    }
}