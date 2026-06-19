using ExamProj.Application.DTOs;
using ExamProj.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamProj.Web.Controllers
{
    public class LessonController : Controller
    {
        private readonly ILessonService _lessonService;

        public LessonController(ILessonService lessonService)
        {
            _lessonService = lessonService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _lessonService.GetAllAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var lesson = await _lessonService.GetByIdAsync(id.Value);
            if (lesson == null) return NotFound();
            return View(lesson);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LessonCreateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            await _lessonService.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var lesson = await _lessonService.GetByIdAsync(id.Value);
            if (lesson == null) return NotFound();

            var dto = new LessonEditDto
            {
                Id = lesson.Id,
                Code = lesson.Code,
                Name = lesson.Name,
                Grade = lesson.Grade,
                TeacherName = lesson.TeacherName,
                TeacherSurname = lesson.TeacherSurname
            };
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LessonEditDto dto)
        {
            if (id != dto.Id) return NotFound();

            if (!ModelState.IsValid) return View(dto);

            try
            {
                var updated = await _lessonService.UpdateAsync(id, dto);
                if (!updated) return NotFound();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _lessonService.ExistsAsync(id)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var lesson = await _lessonService.GetByIdAsync(id.Value);
            if (lesson == null) return NotFound();
            return View(lesson);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _lessonService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
