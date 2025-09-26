using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using parkingsito.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using parkingsito.Models;

namespace parkingsito.Controllers
{
    public class parqueoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public parqueoController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Parqueos.Include(p => p.Usuario).Include(p => p.Vehiculo);
            return View(await applicationDbContext.ToListAsync());
        }

        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var parqueos = await _context.Parqueos
                .Include(p => p.Usuario)
                .Include(p => p.Vehiculo)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (parqueos == null)
            {
                return NotFound();
            }

            return View(parqueos);
        }

       
        public IActionResult Create()
        {
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Id");
            ViewData["VehiculoId"] = new SelectList(_context.Vehiculos, "Id", "Id");
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,VehiculoId,UsuarioId,FechaEntrada,FechaSalida,Estado,TotalPagar")] Parqueo parqueos)
        {
            if (ModelState.IsValid)
            {
                _context.Add(parqueos);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Id", parqueos.UsuarioId);
            ViewData["VehiculoId"] = new SelectList(_context.Vehiculos, "Id", "Id", parqueos.VehiculoId);
            return View(parqueos);
        }

      
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var parqueos = await _context.Parqueos.FindAsync(id);
            if (parqueos == null)
            {
                return NotFound();
            }
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Id", parqueos.UsuarioId);
            ViewData["VehiculoId"] = new SelectList(_context.Vehiculos, "Id", "Id", parqueos.VehiculoId);
            return View(parqueos);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,VehiculoId,UsuarioId,FechaEntrada,FechaSalida,Estado,TotalPagar")] Parqueo parqueos)
        {
            if (id != parqueos.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(parqueos);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ParqueosExists(parqueos.Id))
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
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Id", parqueos.UsuarioId);
            ViewData["VehiculoId"] = new SelectList(_context.Vehiculos, "Id", "Id", parqueos.VehiculoId);
            return View(parqueos);
        }

        
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var parqueos = await _context.Parqueos
                .Include(p => p.Usuario)
                .Include(p => p.Vehiculo)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (parqueos == null)
            {
                return NotFound();
            }

            return View(parqueos);
        }

       
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var parqueos = await _context.Parqueos.FindAsync(id);
            if (parqueos != null)
            {
                _context.Parqueos.Remove(parqueos);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ParqueosExists(int id)
        {
            return _context.Parqueos.Any(e => e.Id == id);
        }
    }
}
