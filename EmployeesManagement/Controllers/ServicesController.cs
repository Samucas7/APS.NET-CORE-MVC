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
            var listaServicos2 = await _context.Services.ToListAsync();
            var listaServicos = await _context.Services.OrderBy(e => e.Serviço).ToListAsync();
            return View(listaServicos);
        }





        // GET: /Services/Create
        public IActionResult Create()
        {
            return View();
        }

        public async Task<IActionResult> Create(Service servico)
        {
            if (ModelState.IsValid)
            {
                _context.Add(servico);


                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(servico);
        }




        // GET: /Services/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var servico = await _context.Services.FindAsync(id);
            if (servico == null) return NotFound();
            return View(servico);
        }

        // POST: /Services/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Service servico)
        {
            if (id != servico.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(servico);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(servico);
        }






        

        // GET: /Services/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var servico = await _context.Services.FirstOrDefaultAsync(m => m.Id == id);
            if (servico == null) return NotFound();
            return View(servico);
        }

        // POST: /Services/Delete/5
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