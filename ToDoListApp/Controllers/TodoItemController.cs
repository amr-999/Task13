using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using ToDoListApp.Data;
using ToDoListApp.Models;
using X.PagedList;

namespace ToDoListApp.Controllers
{
    public class TodoItemController : Controller
    {
        private readonly ApplicationDbContext context;
        private readonly IWebHostEnvironment env;
        private const int PageSize = 5;

        public TodoItemController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            this.context = context;
            this.env = env;
        }

        // ── Index ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Index(int? page, DateTime? searchDeadline)
        {
            ViewBag.SearchDeadline = searchDeadline?.ToString("yyyy-MM-dd");

            IQueryable<TodoItem> query = context.TodoItems;

            if (searchDeadline.HasValue)
            {
                var date = searchDeadline.Value.Date;
                query = query.Where(t => t.Deadline.Date == date);
            }

            query = query.OrderBy(t => t.Deadline);

            var pageNumber = page ?? 1;
            var totalCount = await query.CountAsync(); 
            var items = await query
                .Skip((pageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            var pagedList = new StaticPagedList<TodoItem>(items, pageNumber, PageSize, totalCount);
            return View(pagedList);
        }

        // ── Create ────────────────────────────────────────────────────────────
        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TodoItem model, IFormFile? file)
        {
            if (!ModelState.IsValid)
                return View(model);

            await AttachFileAsync(model, file);

            model.CreatedAt = DateTime.Now;
            context.Add(model);
            await context.SaveChangesAsync();

            TempData["Success"] = "Task created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ── Edit ──────────────────────────────────────────────────────────────
        public async Task<IActionResult> Edit(int id)
        {
            var item = await context.TodoItems.FindAsync(id);
            return item is null ? NotFound() : View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TodoItem model, IFormFile? newFile)
        {
            if (id != model.Id) return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            var existing = await context.TodoItems.FindAsync(id);
            if (existing is null) return NotFound();

            existing.Title       = model.Title;
            existing.Description = model.Description;
            existing.Deadline    = model.Deadline;

            if (newFile is { Length: > 0 })
            {
                DeletePhysicalFile(existing.FilePath);
                await AttachFileAsync(existing, newFile);
            }

            await context.SaveChangesAsync();
            TempData["Success"] = "Task updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ── Delete ────────────────────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await context.TodoItems.FindAsync(id);
            if (item is not null)
            {
                DeletePhysicalFile(item.FilePath);
                context.TodoItems.Remove(item);
                await context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // ── Download ──────────────────────────────────────────────────────────
        public async Task<IActionResult> Download(int id)
        {
            var item = await context.TodoItems.FindAsync(id);
            if (item is null || string.IsNullOrEmpty(item.FilePath))
                return NotFound();

            var fullPath = Path.Combine(env.WebRootPath, "uploads", item.FilePath);
            if (!System.IO.File.Exists(fullPath))
                return NotFound();

            return PhysicalFile(fullPath,
                GetContentType(item.FileName ?? item.FilePath),
                item.FileName ?? item.FilePath);
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        private async Task AttachFileAsync(TodoItem target, IFormFile? file)
        {
            if (file is null || file.Length == 0) return;

            var uploadsDir = Path.Combine(env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsDir);

            var storedName = $"{Guid.NewGuid():N}_{Path.GetFileName(file.FileName)}";
            var destPath   = Path.Combine(uploadsDir, storedName);

            await using var stream = new FileStream(destPath, FileMode.Create);
            await file.CopyToAsync(stream);

            target.FilePath = storedName;
            target.FileName = file.FileName;
        }

        private void DeletePhysicalFile(string? storedName)
        {
            if (string.IsNullOrEmpty(storedName)) return;
            var path = Path.Combine(env.WebRootPath, "uploads", storedName);
            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);
        }

        private static string GetContentType(string fileName) =>
            Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".pdf"  => "application/pdf",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png"  => "image/png",
                ".gif"  => "image/gif",
                ".webp" => "image/webp",
                ".doc"  => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls"  => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".txt"  => "text/plain",
                ".zip"  => "application/zip",
                _       => "application/octet-stream"
            };
    }
}
