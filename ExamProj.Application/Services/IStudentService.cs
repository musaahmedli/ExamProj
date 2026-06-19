using ExamProj.Application.DTOs;

namespace ExamProj.Application.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentResponseDto>> GetAllAsync();
        Task<StudentResponseDto?> GetByIdAsync(int id);
        Task CreateAsync(StudentCreateDto dto);
        Task<bool> UpdateAsync(int id, StudentEditDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
