using ApVendas.Data;
using ApVendas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ApVendas.Controllers
{
    public class VendasController : Controller
    {
        private readonly AppDbContext _context;

        public VendasController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var vendas = _context.Vendas.Include(v => v.Cliente).ToList();

            return View(vendas);    
        }

        // GET: Vendas/Create
        public IActionResult Create()
        {
            ViewBag.Clientes = new SelectList(_context.Clientes.ToList(), "Id", "Nome");
            return View();
        }

        // POST: Vendas/Create
        [HttpPost]
        public IActionResult Create(Venda venda)
        {
            if (ModelState.IsValid)
            {
                _context.Vendas.Add(venda);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Clientes = new SelectList(_context.Clientes.ToList(), "Id", "Nome");
            return View(venda);
        }

        // GET: Vendas/Edit/5
        public IActionResult Edit(Guid id)
        {
            var venda = _context.Vendas.Find(id);

            if (venda == null)
            {
                return NotFound();
            }

            ViewBag.Clientes = new SelectList(_context.Clientes.ToList(), "Id", "Nome", venda.ClienteId);

            return View(venda);
        }

        // POST: Vendas/Edit
        [HttpPost]
        public IActionResult Edit(Venda venda)
        {
            if (ModelState.IsValid)
            {
                _context.Vendas.Update(venda);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Clientes = new SelectList(_context.Clientes.ToList(), "Id", "Nome", venda.ClienteId);

            return View(venda);
        }

        // GET: Vendas/Delete/{id}
        public IActionResult Delete(Guid id)
        {
            var venda = _context.Vendas
                .Include(v => v.Cliente)
                .FirstOrDefault(v => v.Id == id);

            if (venda == null)
                return NotFound();

            return View(venda);
        }

        // POST: Vendas/Delete/{id}
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(Guid id)
        {
            var venda = _context.Vendas.Find(id);

            if (venda == null)
                return NotFound();

            _context.Vendas.Remove(venda);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }



    }
}
