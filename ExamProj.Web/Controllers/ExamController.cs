using ExamProj.Application.DTOs;
using ExamProj.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ExamProj.Web.Controllers
{
    public class ExamController : Controller
    {
        private readonly IExamService _examService;

        public ExamController(IExamService examService)
        {
            _examService = examService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _examService.GetAllAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var exam = await _examService.GetByIdAsync(id.Value);
            if (exam == null) return NotFound();
            return View(exam);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExamCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(dto.LessonId, dto.StudentId);
                return View(dto);
            }

            await _examService.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var dto = await _examService.GetEditDtoByIdAsync(id.Value);
            if (dto == null) return NotFound();

            await PopulateDropdowns(dto.LessonId, dto.StudentId);
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ExamEditDto dto)
        {
            if (id != dto.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(dto.LessonId, dto.StudentId);
                return View(dto);
            }

            try
            {
                var updated = await _examService.UpdateAsync(id, dto);
                if (!updated) return NotFound();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _examService.ExistsAsync(id)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var exam = await _examService.GetByIdAsync(id.Value);
            if (exam == null) return NotFound();
            return View(exam);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _examService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdowns(int? selectedLessonId = null, int? selectedStudentId = null)
        {
            var dropdowns = await _examService.GetDropdownsAsync();
            ViewData["LessonId"] = new SelectList(dropdowns.Lessons, "Id", "DisplayText", selectedLessonId);
            ViewData["StudentId"] = new SelectList(dropdowns.Students, "Id", "DisplayText", selectedStudentId);
        }
    }
}
