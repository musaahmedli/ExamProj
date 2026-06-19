using ExamProj.Application.DTOs;
using ExamProj.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExamProj.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly DbContext _context;

        public StudentService(DbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StudentResponseDto>> GetAllAsync()
        {
            return await _context.Set<Student>()
                .Where(s => s.IsActive)
                .Select(s => MapToResponse(s))
                .ToListAsync();
        }

        public async Task<StudentResponseDto?> GetByIdAsync(int id)
        {
            var student = await _context.Set<Student>()
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);
            return student == null ? null : MapToResponse(student);
        }

        public async Task CreateAsync(StudentCreateDto dto)
        {
            var student = new Student
            {
                Name = dto.Name,
                Surname = dto.Surname,
                Grade = dto.Grade
            };
            _context.Set<Student>().Add(student);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(int id, StudentEditDto dto)
        {
            var student = await _context.Set<Student>()
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);
            if (student == null) return false;

            student.Name = dto.Name;
            student.Surname = dto.Surname;
            student.Grade = dto.Grade;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _context.Set<Student>()
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);
            if (student == null) return false;

            student.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Set<Student>().AnyAsync(s => s.Id == id && s.IsActive);
        }

        private static StudentResponseDto MapToResponse(Student s) => new()
        {
            Id = s.Id,
            Name = s.Name,
            Surname = s.Surname,
            Grade = s.Grade
        };
    }
}
