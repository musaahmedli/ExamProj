using ExamProj.Application.DTOs;

namespace ExamProj.Application.Services
{
    public interface IExamService
    {
        Task<IEnumerable<ExamResponseDto>> GetAllAsync();
        Task<ExamResponseDto?> GetByIdAsync(int id);
        Task<ExamEditDto?> GetEditDtoByIdAsync(int id);
        Task CreateAsync(ExamCreateDto dto);
        Task<bool> UpdateAsync(int id, ExamEditDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<ExamDropdownsDto> GetDropdownsAsync();
    }
}
