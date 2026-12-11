using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Data;
using EmployeesManagement.Models;

namespace EmployeesManagement.Controllers
{
    public class ServicesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ServicesController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var listaServices2 = await _context.Services.ToListAsync();
            var listaServices = await _context.Services.OrderBy(e => e.Servico).ToListAsync();
            return View(listaServices);
        }

        // GET: /Services/Create
        public IActionResult Create()
        {
            return View();
        }
        // POST: /Services/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Service servicos)
        {
            if (ModelState.IsValid)
            {
                _context.Add(servicos);

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(servicos);
        }

        // GET: /Employees/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var servicos = await _context.Services.FindAsync(id);
            if (servicos == null) return NotFound();
            return View(servicos);
        }
        // POST: /Employees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Service servicos)
        {
            if (id != servicos.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(servicos);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(servicos);
        }

        // GET: /Employees/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var servico = await _context.Services.FirstOrDefaultAsync(m => m.Id == id);
            if (servico == null) return NotFound();
            return View(servico);
        }
        // POST: /Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var servico = await _context.Services.FindAsync(id);
            if (servico != null)
            {
                _context.Services.Remove(servico);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}