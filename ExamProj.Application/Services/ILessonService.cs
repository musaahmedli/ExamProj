using ExamProj.Application.DTOs;

namespace ExamProj.Application.Services
{
    public interface ILessonService
    {
        Task<IEnumerable<LessonResponseDto>> GetAllAsync();
        Task<LessonResponseDto?> GetByIdAsync(int id);
        Task CreateAsync(LessonCreateDto dto);
        Task<bool> UpdateAsync(int id, LessonEditDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
