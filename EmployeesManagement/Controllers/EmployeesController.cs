using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Data;
using EmployeesManagement.Models;

namespace EmployeesManagement.Controllers
{
    public class EmployeesController : Controller
    {
        /*public IActionResult Index()
        {
            return View();
        }*/
        private readonly ApplicationDbContext _context;
        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var listaEmpregados2 = await _context.Employees.ToListAsync();
            var listaEmpregados = await _context.Employees.OrderBy(e => e.Nome).ToListAsync();
            return View(listaEmpregados);
        }

        // GET: /Employees/Create
        public IActionResult Create()
        {
            return View();
        }
        // POST: /Employees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee empregado)
        {
            if (ModelState.IsValid)
            {
                _context.Add(empregado);

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(empregado);
        }

        // GET: /Employees/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var empregado = await _context.Employees.FindAsync(id);
            if (empregado == null) return NotFound();
            return View(empregado);
        }
        // POST: /Employees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee empregado)
        {
            if (id != empregado.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(empregado);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(empregado);
        }

        // GET: /Employees/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var empregado = await _context.Employees.FirstOrDefaultAsync(m => m.Id == id);
            if (empregado == null) return NotFound();
            return View(empregado);
        }
        // POST: /Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var empregado = await _context.Employees.FindAsync(id);
            if (empregado != null)
            {
                _context.Employees.Remove(empregado);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Sobre()
        {
            return View();
        }
    }
}