using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CrudNet7MVC.Datos;
using CrudNet7MVC.Models;

namespace CrudNet7MVC.Controllers
{
    public class ContactoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Contacto
        public async Task<IActionResult> Index()
        {
            return View(await _context.Contactos.ToListAsync());
        }

        // GET: Contacto/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contacto = await _context.Contactos
                .FirstOrDefaultAsync(m => m.IdContacto == id);
            if (contacto == null)
            {
                return NotFound();
            }

            return View(contacto);
        }

        // GET: Contacto/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Contacto/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdContacto,Nombre,TelefonoFijo,TelefonoMovil,Correo")] Contacto contacto)  // ← QUITAR FechaCreacion
        {
            if (ModelState.IsValid)
            {
                contacto.FechaCreacion = DateTime.Now;  // ← ASIGNAR AUTOMÁTICAMENTE
                _context.Add(contacto);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "✨ ¡Contacto agregado exitosamente! ✨";
                return RedirectToAction(nameof(Index));
            }
            return View(contacto);
        }

        // GET: Contacto/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contacto = await _context.Contactos.FindAsync(id);
            if (contacto == null)
            {
                return NotFound();
            }
            return View(contacto);
        }

        // POST: Contacto/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdContacto,Nombre,TelefonoFijo,TelefonoMovil,Correo")] Contacto contacto)  // ← QUITAR FechaCreacion
        {
            if (id != contacto.IdContacto)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Conservar la fecha original (no permitir modificarla)
                    var contactoOriginal = await _context.Contactos.AsNoTracking().FirstOrDefaultAsync(c => c.IdContacto == id);
                    contacto.FechaCreacion = contactoOriginal.FechaCreacion;

                    _context.Update(contacto);
                    await _context.SaveChangesAsync();
                    TempData["Mensaje"] = "🔧 ¡Contacto actualizado correctamente! 🔧";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContactoExists(contacto.IdContacto))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(contacto);
        }

        // GET: Contacto/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contacto = await _context.Contactos
                .FirstOrDefaultAsync(m => m.IdContacto == id);
            if (contacto == null)
            {
                return NotFound();
            }

            return View(contacto);
        }

        // POST: Contacto/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contacto = await _context.Contactos.FindAsync(id);
            if (contacto != null)
            {
                _context.Contactos.Remove(contacto);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ContactoExists(int id)
        {
            return _context.Contactos.Any(e => e.IdContacto == id);
        }
    }
}
