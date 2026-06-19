using ExamProj.Application.DTOs;
using ExamProj.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExamProj.Application.Services
{
    public class LessonService : ILessonService
    {
        private readonly DbContext _context;

        public LessonService(DbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LessonResponseDto>> GetAllAsync()
        {
            return await _context.Set<Lesson>()
                .Where(l => l.IsActive)
                .Select(l => MapToResponse(l))
                .ToListAsync();
        }

        public async Task<LessonResponseDto?> GetByIdAsync(int id)
        {
            var lesson = await _context.Set<Lesson>()
                .FirstOrDefaultAsync(l => l.Id == id && l.IsActive);
            return lesson == null ? null : MapToResponse(lesson);
        }

        public async Task CreateAsync(LessonCreateDto dto)
        {
            var lesson = new Lesson
            {
                Code = dto.Code,
                Name = dto.Name,
                Grade = dto.Grade,
                TeacherName = dto.TeacherName,
                TeacherSurname = dto.TeacherSurname
            };
            _context.Set<Lesson>().Add(lesson);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(int id, LessonEditDto dto)
        {
            var lesson = await _context.Set<Lesson>()
                .FirstOrDefaultAsync(l => l.Id == id && l.IsActive);
            if (lesson == null) return false;

            lesson.Code = dto.Code;
            lesson.Name = dto.Name;
            lesson.Grade = dto.Grade;
            lesson.TeacherName = dto.TeacherName;
            lesson.TeacherSurname = dto.TeacherSurname;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var lesson = await _context.Set<Lesson>()
                .FirstOrDefaultAsync(l => l.Id == id && l.IsActive);
            if (lesson == null) return false;

            lesson.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Set<Lesson>().AnyAsync(l => l.Id == id && l.IsActive);
        }

        private static LessonResponseDto MapToResponse(Lesson l) => new()
        {
            Id = l.Id,
            Code = l.Code,
            Name = l.Name,
            Grade = l.Grade,
            TeacherName = l.TeacherName,
            TeacherSurname = l.TeacherSurname
        };
    }
}
