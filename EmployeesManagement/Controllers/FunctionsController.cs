using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Data;
using EmployeesManagement.Models;

namespace EmployeesManagement.Controllers
{
    public class FunctionsController : Controller
    {

        private readonly ApplicationDbContext _context;

        public FunctionsController(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<IActionResult> Index()
        {
            var listaFuncoes2 = await _context.Functions.ToListAsync();
            var listaFuncoes = await _context.Functions.OrderBy(e => e.Cargo).ToListAsync();
            return View(listaFuncoes);
        }





        // GET: /Functions/Create
        public IActionResult Create()
        {
            return View();
        }

        public async Task<IActionResult> Create(Function funcao)
        {
            if (ModelState.IsValid)
            {
                _context.Add(funcao);


                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(funcao);
        }




        // GET: /Functions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var funcao = await _context.Functions.FindAsync(id);
            if (funcao == null) return NotFound();
            return View(funcao);
        }

        // POST: /Functions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Function funcao)
        {
            if (id != funcao.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(funcao);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(funcao);
        }






        

        // GET: /Functions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var funcao = await _context.Functions.FirstOrDefaultAsync(m => m.Id == id);
            if (funcao == null) return NotFound();
            return View(funcao);
        }

        // POST: /Functions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var funcao = await _context.Functions.FindAsync(id);
            if (funcao != null)
            {
                _context.Functions.Remove(funcao);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }




    }
}