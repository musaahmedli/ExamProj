using ExamProj.Application.DTOs;
using ExamProj.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExamProj.Application.Services
{
    public class ExamService : IExamService
    {
        private readonly DbContext _context;

        public ExamService(DbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ExamResponseDto>> GetAllAsync()
        {
            return await _context.Set<Exam>()
                .Include(e => e.Lesson)
                .Include(e => e.Student)
                .Select(e => new ExamResponseDto
                {
                    Id = e.Id,
                    ExamDate = e.ExamDate,
                    Grade = e.Grade,
                    LessonId = e.LessonId,
                    LessonName = e.Lesson != null ? e.Lesson.Name : string.Empty,
                    StudentId = e.StudentId,
                    StudentFullName = e.Student != null ? e.Student.Name + " " + e.Student.Surname : string.Empty
                })
                .ToListAsync();
        }

        public async Task<ExamResponseDto?> GetByIdAsync(int id)
        {
            var e = await _context.Set<Exam>()
                .Include(e => e.Lesson)
                .Include(e => e.Student)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (e == null) return null;

            return new ExamResponseDto
            {
                Id = e.Id,
                ExamDate = e.ExamDate,
                Grade = e.Grade,
                LessonId = e.LessonId,
                LessonName = e.Lesson?.Name ?? string.Empty,
                StudentId = e.StudentId,
                StudentFullName = e.Student != null ? $"{e.Student.Name} {e.Student.Surname}" : string.Empty
            };
        }

        public async Task<ExamEditDto?> GetEditDtoByIdAsync(int id)
        {
            var exam = await _context.Set<Exam>().FindAsync(id);
            if (exam == null) return null;

            return new ExamEditDto
            {
                Id = exam.Id,
                LessonId = exam.LessonId,
                StudentId = exam.StudentId,
                ExamDate = exam.ExamDate,
                Grade = exam.Grade
            };
        }

        public async Task CreateAsync(ExamCreateDto dto)
        {
            var exam = new Exam
            {
                LessonId = dto.LessonId,
                StudentId = dto.StudentId,
                ExamDate = dto.ExamDate,
                Grade = dto.Grade
            };
            _context.Set<Exam>().Add(exam);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(int id, ExamEditDto dto)
        {
            var exam = await _context.Set<Exam>().FindAsync(id);
            if (exam == null) return false;

            exam.LessonId = dto.LessonId;
            exam.StudentId = dto.StudentId;
            exam.ExamDate = dto.ExamDate;
            exam.Grade = dto.Grade;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var exam = await _context.Set<Exam>().FindAsync(id);
            if (exam == null) return false;

            _context.Set<Exam>().Remove(exam);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Set<Exam>().AnyAsync(e => e.Id == id);
        }

        public async Task<ExamDropdownsDto> GetDropdownsAsync()
        {
            var lessons = await _context.Set<Lesson>()
                .Where(l => l.IsActive)
                .Select(l => new ExamDropdownItemDto { Id = l.Id, DisplayText = l.Name })
                .ToListAsync();

            var students = await _context.Set<Student>()
                .Where(s => s.IsActive)
                .Select(s => new ExamDropdownItemDto { Id = s.Id, DisplayText = s.Name + " " + s.Surname })
                .ToListAsync();

            return new ExamDropdownsDto { Lessons = lessons, Students = students };
        }
    }
}
